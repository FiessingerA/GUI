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

    public partial class BasicApplicationDetailsUC : UserControl {

        private System.Timers.Timer running_timer;

        public bool PlayAllowed { get; private set; } = false;

        public static readonly DependencyProperty CycleStopRequestProperty = DependencyProperty.Register(nameof(CycleStopRequest), typeof(bool), typeof(BasicApplicationDetailsUC), new UIPropertyMetadata(false, PropertyChanged));
        public static readonly DependencyProperty RequestedPartsEnabledProperty = DependencyProperty.Register(nameof(RequestedPartsEnabled), typeof(bool), typeof(BasicApplicationDetailsUC), new UIPropertyMetadata(true, PropertyChanged));
        public static readonly DependencyProperty RequestedPartsProperty = DependencyProperty.Register(nameof(RequestedParts), typeof(int), typeof(BasicApplicationDetailsUC), new UIPropertyMetadata(0, PropertyChanged));
        public static readonly DependencyProperty ProcessedPartsProperty = DependencyProperty.Register(nameof(ProcessedParts), typeof(int), typeof(BasicApplicationDetailsUC), new UIPropertyMetadata(0, PropertyChanged));
        public static readonly DependencyProperty RemainingPartsProperty = DependencyProperty.Register(nameof(RemainingParts), typeof(int), typeof(BasicApplicationDetailsUC), new UIPropertyMetadata(0, PropertyChanged));
        public static readonly DependencyProperty MaximumPartsProperty = DependencyProperty.Register(nameof(MaximumParts), typeof(int), typeof(BasicApplicationDetailsUC), new UIPropertyMetadata(0, PropertyChanged));

        private WindowStateWatcher? window_watcher;

        private CellTask? application_task = null;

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
                SetTask(application_task_id);
                Update();
            }
        }

        public BasicApplicationDetailsUC() {
            InitializeComponent();

            CellSetup.LicenceCheckLazy(false);

            running_timer = new System.Timers.Timer(50);
            running_timer.Elapsed += Timer_Tick!;
            running_timer.AutoReset = true;

            Load();
        }

        private void Load() {
            window_watcher = new WindowStateWatcher(this);
            window_watcher.SubscribeToCellUserRoleChangedEvent(OnUserRoleChanged);
            window_watcher.SubscribeToCellTaskStartingEvent(Update);
            window_watcher.SubscribeToCellTaskEndedEvent(Update);

            Update();
        }

        private void SetTask(string? application_task_id) {
            if (application_task != null) {
                window_watcher?.UnsubscribeFromRunConditionObserverStateChangedEvent(application_task.RunConditionObserverStartTask);
                application_task = null;
            }

            if (application_task_id != null) {
                if (!string.IsNullOrEmpty(ApplicationTaskId) && CellSetup.HasCellTask(ApplicationTaskId)) {
                    application_task = CellSetup.GetCellTask(ApplicationTaskId);
                    window_watcher?.SubscribeToRunConditionObserverStateChangedEvent(application_task.RunConditionObserverStartTask, Update);
                }
            }
        }

        private void OnUserRoleChanged(UserRoleChangedEventArgs e) {
            PlayAllowed = CellSetup.CheckGranted(e.NewRole, EPermission.StartTasks);
            Update();
        }

        private void btnPlay_Click(object sender, RoutedEventArgs e) {
            if (CellSetup.CurrentTask == null && application_task != null && application_task.StartRequirementsFulfilled() && CellSetup.LicenceCheckLazy(true)) {
                application_task.StartExecution();
                Update();
            }
        }

        private void btnCycleStop_Click(object sender, RoutedEventArgs e) {
            CycleStopRequest = !CycleStopRequest;
            Update();
        }

        private void Timer_Tick(Object source, ElapsedEventArgs e) {
            if (CellSetup.CurrentTask != null) {
                this.Dispatcher.InvokeAsync(new Action(() => {
                    if (CellSetup.CurrentTask != null && CellSetup.CurrentTask == application_task && CellSetup.CurrentTask.StartTime != null) {
                        lblRunningTime.Content = ToString(DateTime.Now - (DateTime)CellSetup.CurrentTask.StartTime);
                    }
                }), DispatcherPriority.Normal);
            } else {
                running_timer.Stop();
            }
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

                btnPlay.IsEnabled = PlayAllowed && CellSetup.CurrentTask == null && application_task != null && application_task.StartRequirementsFulfilled();
                btnPlay.TranslationKeyToolTip = (application_task != null && application_task.RunConditionObserverStartTask != null) ? application_task.RunConditionObserverStartTask.GetTranslationKeyPathsState() : "";
                btnCycleStop.IsEnabled = PlayAllowed && CellSetup.CurrentTask != null && CellSetup.CurrentTask == application_task;
                btnCycleStop.TranslationKey = "[$CYCLE_STOP]" + (CycleStopRequest ? " ..." : "");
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
