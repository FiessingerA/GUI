using HMIUtilLibrary.Application;
using HMIUtilLibrary.Datatypes.Cell;
using HMIUtilLibrary.Datatypes.Enums;
using System.ComponentModel;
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

            CellSetup.LicenceCheckLazy(false);

            running_timer = new System.Timers.Timer(50);
            running_timer.Elapsed += Timer_Tick!;
            running_timer.AutoReset = true;

            CellSetup.CellTaskEndedEvent += ExecuteFinally;
            CellSetup.LanguageChangedEvent += LoadTranslation;
            CellSetup.UserRoleChangedEvent += ConfigureUserRole;
            CellSetup.CellRunConditionChanged += RunConditionChanged;

            LoadTranslation(null, EventArgs.Empty);
            ConfigureUserRole(null, new UserRoleChangedEventArgs(CellSetup.CurrentUserRole));
            Load();
        }

        private void Load() {
            lbList.ItemsSource = CellSetup.CellTasks;
            Update();
        }

        private void LoadTranslation(object? sender, EventArgs e) {
            lblCurrentlyExecutedHeader.Content = Translate.ApplyCore("CURRENTLY_EXECUTED_TASK") + ":";
            btnPlay.Content = Translate.ApplyCore("TASK_PLAY");
            btnStop.Content = Translate.ApplyCore("TASK_STOP");
        }

        private void ConfigureUserRole(object? sender, UserRoleChangedEventArgs e) {
            PlayAllowed = e.NewRole != null && e.NewRole.CheckGranted(EPermission.StartTasks);
            Update();
        }

        private void OnLoaded(object sender, RoutedEventArgs e) {
            if (Window.GetWindow(this) != null) Window.GetWindow(this).Closing += OnClosing;
            Update();
        }

        private void List_SelectionChanged(object sender, SelectionChangedEventArgs e) {
            Update();
        }

        private void btnPlay_Click(object sender, RoutedEventArgs e) {
            if (lbList.SelectedItem != null && lbList.SelectedItem is CellTask && CellSetup.LicenceCheckLazy(true)) {
                lblResultInformation.Content = "";
                ((CellTask)lbList.SelectedItem).StartExecution();
                Update();
            }
        }

        private void btnStop_Click(object sender, RoutedEventArgs e) {
            if (CellSetup.CurrentTask != null) {
                CellSetup.CurrentTask.AbortExecution();
            }
        }

        private void ExecuteFinally(object? sender, CellTaskEndedEventArgs args) {
            this.Dispatcher.InvokeAsync(new Action(() => {
                Update();
                lblRunningTime.Content = Translate.ApplyCore("LAST_TASK") + " (" + args.Result.ToString().ToLower() + "): " + ToString(args.Duration);
                lblResultInformation.Content = args.AdditionalInformation;
            }), DispatcherPriority.Normal);
        }

        private void Timer_Tick(Object source, ElapsedEventArgs e) {
            if (CellSetup.CurrentTask != null && CellSetup.CurrentTask != null) {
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
                lblCurrentlyExecuted.Content = Translate.ApplyCore("NO_TASK_RUNNING");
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

        private void RunConditionChanged(object? sender, RunConditionsChangedEventArgs e) {
            Update();
        }

        private void OnClosing(object? sender, CancelEventArgs e) {
            CellSetup.CellTaskEndedEvent -= ExecuteFinally;
            CellSetup.LanguageChangedEvent -= LoadTranslation;
            CellSetup.UserRoleChangedEvent -= ConfigureUserRole;
            CellSetup.CellRunConditionChanged -= RunConditionChanged;
        }
    }
}
