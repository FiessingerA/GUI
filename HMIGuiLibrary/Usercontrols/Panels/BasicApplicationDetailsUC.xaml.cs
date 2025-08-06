using HMIUtilLibrary.Application;
using HMIUtilLibrary.Datatypes.Enums;
using System.ComponentModel;
using System.Globalization;
using System.Timers;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Threading;
using Translate = HMIUtilLibrary.Application.CellTranslation;

namespace HMIGuiLibrary.Usercontrols.Panels {

    public partial class BasicApplicationDetailsUC : UserControl {

        private System.Timers.Timer running_timer;

        public bool PlayAllowed { get; private set; } = false;

        public static readonly DependencyProperty CycleStopRequestProperty = DependencyProperty.Register(nameof(CycleStopRequest), typeof(bool), typeof(BasicApplicationDetailsUC), new UIPropertyMetadata(false, PropertyChanged));
        public static readonly DependencyProperty RequestedPartsEnabledProperty = DependencyProperty.Register(nameof(RequestedPartsEnabled), typeof(bool), typeof(BasicApplicationDetailsUC), new UIPropertyMetadata(true, PropertyChanged));
        public static readonly DependencyProperty RequestedPartsProperty = DependencyProperty.Register(nameof(RequestedParts), typeof(int), typeof(BasicApplicationDetailsUC), new UIPropertyMetadata(0, PropertyChanged));
        public static readonly DependencyProperty ProcessedPartsProperty = DependencyProperty.Register(nameof(ProcessedParts), typeof(int), typeof(BasicApplicationDetailsUC), new UIPropertyMetadata(0, PropertyChanged));
        public static readonly DependencyProperty RemainingPartsProperty = DependencyProperty.Register(nameof(RemainingParts), typeof(int), typeof(BasicApplicationDetailsUC), new UIPropertyMetadata(0, PropertyChanged));
        public static readonly DependencyProperty MaximumPartsProperty = DependencyProperty.Register(nameof(MaximumParts), typeof(int), typeof(BasicApplicationDetailsUC), new UIPropertyMetadata(0, PropertyChanged));

        public bool CycleStopRequest {
            get { return (bool)GetValue(CycleStopRequestProperty); }

            set { SetValue(CycleStopRequestProperty, value); }
        }

        public bool RequestedPartsEnabled {
            get { return (bool)GetValue(RequestedPartsEnabledProperty); }

            set { SetValue(RequestedPartsEnabledProperty, value); }
        }

        public int RequestedParts {
            get { return (int)GetValue(RequestedPartsProperty); }

            set { SetValue(RequestedPartsProperty, value); }
        }

        public int ProcessedParts {
            get { return (int)GetValue(ProcessedPartsProperty); }

            set { SetValue(ProcessedPartsProperty, value); }
        }

        public int RemainingParts {
            get { return (int)GetValue(RemainingPartsProperty); }

            set { SetValue(RemainingPartsProperty, value); }
        }

        public int MaximumParts {
            get { return (int)GetValue(MaximumPartsProperty); }

            set { SetValue(MaximumPartsProperty, value); }
        }

        private string? application_task_id = null;
        public string? ApplicationTaskId {
            get { return application_task_id; }

            set {
                application_task_id = value;
                Update();
            }
        }

        public BasicApplicationDetailsUC() {
            InitializeComponent();

            CellSetup.LicenceCheckLazy(false);

            running_timer = new System.Timers.Timer(50);
            running_timer.Elapsed += Timer_Tick!;
            running_timer.AutoReset = true;

            CellSetup.LanguageChangedEvent += LoadTranslation;
            CellSetup.UserRoleChangedEvent += ConfigureUserRole;
            CellSetup.CellRunConditionChanged += RunConditionChanged;
            CellSetup.CellTaskStartingEvent += TaskStarting;
            CellSetup.CellTaskEndedEvent += TaskEnded;

            LoadTranslation(null, EventArgs.Empty);
            ConfigureUserRole(null, new UserRoleChangedEventArgs(CellSetup.CurrentUserRole));
            Load();
        }

        private void Load() {
            Update();
        }

        private void LoadTranslation(object? sender, EventArgs e) {
            chkRequestedPartsHeader.Content = Translate.ApplyCore("REQUESTED_PARTS") + ":";
            lblProcessedPartsHeader.Content = Translate.ApplyCore("PROCESSED_PARTS") + ":";
            lblRemainingPartsHeader.Content = Translate.ApplyCore("REMAINING_PARTS") + ":";
            lblRunningTimeHeader.Content = Translate.ApplyCore("RUNNING_TIME") + ":";
            btnPlay.Content = Translate.ApplyCore("TASK_PLAY");
            btnCycleStop.Content = Translate.ApplyCore("CYCLE_STOP") + (CycleStopRequest ? " ..." : "");
        }

        private void ConfigureUserRole(object? sender, UserRoleChangedEventArgs e) {
            PlayAllowed = e.NewRole != null && e.NewRole.CheckGranted(EPermission.StartTasks);
            Update();
        }

        private void OnLoaded(object sender, RoutedEventArgs e) {
            if (Window.GetWindow(this) != null) Window.GetWindow(this).Closing += OnClosing;
        }

        private void OnClosing(object? sender, CancelEventArgs e) {
            CellSetup.LanguageChangedEvent -= LoadTranslation;
            CellSetup.UserRoleChangedEvent -= ConfigureUserRole;
            CellSetup.CellRunConditionChanged -= RunConditionChanged;
            CellSetup.CellTaskStartingEvent -= TaskStarting;
            CellSetup.CellTaskEndedEvent -= TaskEnded;
        }

        private void btnPlay_Click(object sender, RoutedEventArgs e) {
            if (!string.IsNullOrEmpty(ApplicationTaskId) && CellSetup.HasCellTask(ApplicationTaskId) && CellSetup.LicenceCheckLazy(true)) {
                CellSetup.GetCellTask(ApplicationTaskId).StartExecution();
                Update();
            }
        }

        private void btnCycleStop_Click(object sender, RoutedEventArgs e) {
            CycleStopRequest = !CycleStopRequest;
            Update();
        }

        private void Timer_Tick(Object source, ElapsedEventArgs e) {
            if (CellSetup.CurrentTask != null && CellSetup.CurrentTask != null) {
                this.Dispatcher.InvokeAsync(new Action(() => {
                    if (CellSetup.CurrentTask != null && CellSetup.CurrentTask.Id.Equals(ApplicationTaskId) && CellSetup.CurrentTask.StartTime != null) {
                        lblRunningTime.Content = ToString(DateTime.Now - (DateTime)CellSetup.CurrentTask.StartTime);
                    }
                }), DispatcherPriority.Normal);
            } else {
                running_timer.Stop();
            }
        }

        private void RunConditionChanged(object? sender, RunConditionsChangedEventArgs e) {
            Update();
        }

        private void TaskStarting(object? sender, CellTaskStartingEventArgs e) {
            Update();
        }

        private void TaskEnded(object? sender, CellTaskEndedEventArgs e) {
            Update();
        }

        private void RequestedParts_CheckedChanged(object sender, RoutedEventArgs e) {
            RequestedPartsEnabled = chkRequestedPartsHeader.IsChecked == true;
        }

        private void iudRequestedParts_ValueChanged(object sender, RoutedPropertyChangedEventArgs<object> e) {
            RequestedParts = (int)(iudRequestedParts.Value != null ? iudRequestedParts.Value : 0);
        }

        private void Update() {
            this.Dispatcher.InvokeAsync(new Action(() => {
                if (CellSetup.CurrentTask == null) {
                    running_timer.Stop();
                } else {
                    running_timer.Start();
                }

                btnPlay.IsEnabled = PlayAllowed && CellSetup.CurrentTask == null && CellSetup.CellRunCondition && !string.IsNullOrEmpty(ApplicationTaskId) && CellSetup.HasCellTask(ApplicationTaskId) && CellSetup.EvaluateNotificationsLimit(ENotificationSeverity.Alert);
                btnCycleStop.IsEnabled = PlayAllowed && CellSetup.CurrentTask != null && CellSetup.CurrentTask.Id.Equals(ApplicationTaskId);
                btnCycleStop.Content = Translate.ApplyCore("CYCLE_STOP") + (CycleStopRequest ? " ..." : "");
            }), DispatcherPriority.Normal);
        }

        private static string ToString(TimeSpan duration) {
            return duration.Hours + "h " + duration.Minutes + "m " + (duration.Seconds + duration.Milliseconds / 1000.0).ToString("0.0", CultureInfo.CreateSpecificCulture("en-US")) + "s";
        }

        protected static void PropertyChanged(DependencyObject obj, DependencyPropertyChangedEventArgs args) {
            if (args.Property == CycleStopRequestProperty) {
                ((BasicApplicationDetailsUC)obj).Update();
            } else if (args.Property == RequestedPartsProperty) {
                ((BasicApplicationDetailsUC)obj).iudRequestedParts.Value = (int?)args.NewValue;
            } else if (args.Property == ProcessedPartsProperty) {
                ((BasicApplicationDetailsUC)obj).lblProcessedParts.Content = args.NewValue;
            } else if (args.Property == RemainingPartsProperty) {
                ((BasicApplicationDetailsUC)obj).lblRemainingParts.Content = args.NewValue;
            } else if (args.Property == MaximumPartsProperty) {
                ((BasicApplicationDetailsUC)obj).iudRequestedParts.Maximum = (int?)args.NewValue;
            }
        }
    }
}
