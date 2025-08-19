using HMIGuiLibrary.Elements;
using HMIUtilLibrary.Application;
using HMIUtilLibrary.Datatypes.Cell;
using HMIUtilLibrary.Datatypes.Enums;
using System.Globalization;
using System.Timers;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Threading;
using Translate = HMIUtilLibrary.Application.CellTranslation;

namespace HMIGuiLibrary.Usercontrols.Panels {
    public partial class CellTasksOverviewUC : UserControl {

        public bool PlayAllowed { get; private set; } = false;

        private System.Timers.Timer running_timer;

        public CellTasksOverviewUC() {
            InitializeComponent();

            running_timer = new System.Timers.Timer(50);
            running_timer.Elapsed += Timer_Tick!;
            running_timer.AutoReset = true;

            Load();
        }

        private void Load() {
            WindowStateWatcher window_watcher = new WindowStateWatcher(this);
            window_watcher.SubscribeToCellUserRoleChangedEvent(OnUserRoleChanged);
            window_watcher.SubscribeToCellRunConditionChangedEvent(Update);
            window_watcher.SubscribeToCellTaskEndedEvent(OnTaskEnded);
            window_watcher.LinkListToCollection(lbList, CellSetup.CellTasks, true);

            Update();
        }

        private void OnUserRoleChanged(UserRoleChangedEventArgs e) {
            PlayAllowed = e.NewRole != null && e.NewRole.CheckGranted(EPermission.StartTasks);
            Update();
        }

        private void List_SelectionChanged(object sender, SelectionChangedEventArgs e) {
            Update();
        }

        private void btnPlay_Click(object sender, RoutedEventArgs e) {
            if (lbList.SelectedItem is CellTask task && CellSetup.LicenceCheckLazy(true)) {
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
                lblRunningTime.Content = Translate.Instance.Apply("[$LAST_TASK]") + " (" + args.Result.ToString().ToLower() + "): " + ToString(args.Duration);
                lblResultInformation.Content = args.AdditionalInformation;
            }), DispatcherPriority.Normal);
        }

        private void Timer_Tick(Object source, ElapsedEventArgs e) {
            if (CellSetup.CurrentTask != null) {
                this.Dispatcher.InvokeAsync(new Action(() => {
                    if (CellSetup.CurrentTask != null && CellSetup.CurrentTask.StartTime != null) {
                        lblRunningTime.Content = ToString(DateTime.Now - (DateTime)CellSetup.CurrentTask.StartTime);
                    }
                }), DispatcherPriority.Normal);
            } else {
                running_timer.Stop();
            }
        }

        private void Update() {
            if (CellSetup.CurrentTask == null) {
                lblCurrentlyExecuted.Content = Translate.Instance.Apply("[$NO_TASK_RUNNING]");
                running_timer.Stop();
            } else {
                lbList.SelectedItem = CellSetup.CurrentTask;
                lblCurrentlyExecuted.Content = CellSetup.CurrentTask.ToString();
                running_timer.Start();
            }

            lbList.IsEnabled = CellSetup.CurrentTask == null;
            btnPlay.IsEnabled = PlayAllowed && CellSetup.CellRunCondition && lbList.SelectedItem != null && CellSetup.CurrentTask == null && CellSetup.EvaluateNotificationsLimit(ENotificationSeverity.Alert);
            btnStop.IsEnabled = PlayAllowed && CellSetup.CurrentTask != null;
        }

        private static string ToString(TimeSpan duration) {
            return duration.Hours + "h " + duration.Minutes + "m " + (duration.Seconds + duration.Milliseconds / 1000.0).ToString("0.0", CultureInfo.CreateSpecificCulture("en-US")) + "s";
        }
    }
}
