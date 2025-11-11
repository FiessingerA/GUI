using HMIGuiLibrary.Elements;
using HMIUtilLibrary.Application;
using HMIUtilLibrary.Datatypes.Cell;
using HMIUtilLibrary.Datatypes.Enums;
using System.Globalization;
using System.Timers;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Threading;

namespace HMIGuiLibrary.Usercontrols.Panels {
    public partial class CellTasksOverviewUC : UserControl {

        public bool PlayAllowed { get; private set; } = false;

        private System.Timers.Timer running_timer;

        private WindowStateWatcher? window_watcher;

        public CellTasksOverviewUC() {
            InitializeComponent();

            running_timer = new System.Timers.Timer(50);
            running_timer.Elapsed += Timer_Tick!;
            running_timer.AutoReset = true;

            Load();
        }

        private void Load() {
            window_watcher = new WindowStateWatcher(this);
            window_watcher.SubscribeToCellUserRoleChangedEvent(OnUserRoleChanged);
            window_watcher.SubscribeToCellTaskEndedEvent(OnTaskEnded);
            window_watcher.LinkListToCollection(lbList, CellSetup.CellTasks, true);

            Update();
        }

        private void OnUserRoleChanged(UserRoleChangedEventArgs e) {
            PlayAllowed = CellSetup.CheckGranted(e.NewRole, EPermission.StartTasks);
            Update();
        }

        private void List_SelectionChanged(object sender, SelectionChangedEventArgs e) {
            lblSelectedTask.TranslationKey = "[$NO_TASK_SELECTED]";
            if (lbList.SelectedItem is CellTask task) {
                foreach (object? unselected in e.RemovedItems) {
                    if (unselected is CellTask unselected_task) {
                        window_watcher?.UnsubscribeFromRunConditionObserverStateChangedEvent(unselected_task.RunConditionObserverStartTask);
                    }
                }

                window_watcher?.SubscribeToRunConditionObserverStateChangedEvent(task.RunConditionObserverStartTask, Update);
                lblSelectedTask.TranslationKey = task.DisplayName.Key;
            }

            Update();
        }

        private void btnPlay_Click(object sender, RoutedEventArgs e) {
            if (lbList.SelectedItem is CellTask task && CellSetup.LicenceCheckLazy(true) && task.StartRequirementsFulfilled()) {
                lblResultInformation.Content = "";
                task.StartExecution();
                Update();
            }
        }

        private void btnStop_Click(object sender, RoutedEventArgs e) {
            if (CellSetup.CurrentTask != null) {
                CellSetup.CurrentTask.AbortExecution();
            }
        }

        private void OnTaskEnded(CellTaskEndedEventArgs args) {
            this.Dispatcher.InvokeAsync(new Action(() => {
                Update();
                lblRunningTime.TranslationKey = "[$LAST_TASK] (" + args.Result.GetTranslationKey() + "): " + ToString(args.Duration);
                lblResultInformation.Content = args.AdditionalInformation;
            }), DispatcherPriority.Normal);
        }

        private void Timer_Tick(Object source, ElapsedEventArgs e) {
            if (CellSetup.CurrentTask != null) {
                this.Dispatcher.InvokeAsync(new Action(() => {
                    if (CellSetup.CurrentTask != null && CellSetup.CurrentTask.StartTime != null) {
                        lblRunningTime.TranslationKey = "~" + ToString(DateTime.Now - (DateTime)CellSetup.CurrentTask.StartTime);
                    }
                }), DispatcherPriority.Normal);
            } else {
                running_timer.Stop();
            }
        }

        private void Update() {
            if (CellSetup.CurrentTask == null) {
                lblCurrentlyExecuted.TranslationKey = "[$NO_TASK_RUNNING]";
                running_timer.Stop();
            } else {
                lbList.SelectedItem = CellSetup.CurrentTask;
                lblCurrentlyExecuted.TranslationKey = CellSetup.CurrentTask.DisplayName.Key;
                running_timer.Start();
            }

            lbList.IsEnabled = CellSetup.CurrentTask == null;
            CellTask? task = lbList.SelectedItem as CellTask;
            btnPlay.IsEnabled = PlayAllowed && task != null && task.StartRequirementsFulfilled() && CellSetup.CurrentTask == null;
            btnPlay.TranslationKeyToolTip = (task != null && task.RunConditionObserverStartTask != null) ? task.RunConditionObserverStartTask.GetTranslationKeyPathsState() : "";
            btnStop.IsEnabled = PlayAllowed && CellSetup.CurrentTask != null;

            tbStartConditions.TranslationKey = (task != null && task.RunConditionObserverStartTask != null) ? task.RunConditionObserverStartTask.GetTranslationKeyPathsState() : "";
            tbContinueConditions.TranslationKey = (task != null && task.RunConditionObserverContinueTask != null) ? task.RunConditionObserverContinueTask.GetTranslationKeyPathsState() : "";
        }

        private static string ToString(TimeSpan duration) {
            return duration.Hours + "h " + duration.Minutes + "m " + (duration.Seconds + duration.Milliseconds / 1000.0).ToString("0.0", CultureInfo.CreateSpecificCulture("en-US")) + "s";
        }

        private void Infos_SelectionChanged(object sender, SelectionChangedEventArgs e) {

        }
    }
}
