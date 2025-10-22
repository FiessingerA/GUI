using HMIGuiLibrary.Elements;
using HMIGuiLibrary.Themes;
using HMIUtilLibrary.Application;
using HMIUtilLibrary.Datatypes.Cell;
using HMIUtilLibrary.Datatypes.Enums;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using System.Windows.Threading;

namespace HMIGuiLibrary.Usercontrols.Panels {

    public partial class StatusBarUC : UserControl {

        public StatusBarUC() {
            InitializeComponent();

            CellSetup.LicenceCheckLazy(false);

            SetNotificationLevel(CellSetup.GetNotificationsLevel());
            SetRunningTask(CellSetup.CurrentTask);
            lblCurrentUser.Content = CellSetup.CurrentUser?.Username.ToString()!;


            WindowStateWatcher window_watcher = new WindowStateWatcher(this);
            window_watcher.SubscribeToCellTaskStartingEvent(OnTaskStarting);
            window_watcher.SubscribeToCellTaskEndedEvent(OnTaskEnded);
            window_watcher.SubscribeToCellNotificationLevelChangedEvent(OnNotificationLevelChanged);
        }

        private void btnLogout_Click(object sender, RoutedEventArgs e) {
            CellSetup.LogoutUser();
        }

        private void OnTaskStarting(CellTaskStartingEventArgs e) {
            SetRunningTask(e.Task);
        }

        private void OnTaskEnded(CellTaskEndedEventArgs e) {
            SetRunningTask(null);
        }

        private void OnNotificationLevelChanged(NotificationLevelChangedEventArgs e) {
            SetNotificationLevel(e.NewLevel);
        }

        private void SetNotificationLevel(ENotificationSeverity? level) {
            this.Dispatcher.InvokeAsync(new Action(() => {
                lblNotificationLevel.TranslationKey = level != null ? ((ENotificationSeverity)level).GetTranslationKey() : "[$NO_NOTIFICATIONS]";
                lblNotificationLevel.FontWeight = (level >= ENotificationSeverity.Alert ? FontWeights.Bold : FontWeights.Normal);
                lblNotificationLevel.StaticBackground = (level >= ENotificationSeverity.Critical ? StylingHelper.GetBrush("Brushes.Bad") : (level >= ENotificationSeverity.Alert ? StylingHelper.GetBrush("Brushes.Warning") : Brushes.Transparent));
                lblNotificationLevel.StaticForeground = (level >= ENotificationSeverity.Critical ? StylingHelper.GetBrush("Brushes.Bad.Foreground") : (level >= ENotificationSeverity.Alert ? StylingHelper.GetBrush("Brushes.Warning.Foreground") : Brushes.White));
            }), DispatcherPriority.Normal);
        }

        private void SetRunningTask(CellTask? task) {
            this.Dispatcher.InvokeAsync(new Action(() => {
                if (CellSetup.CurrentTask != null) {
                    lblRunningTask.TranslationKey = CellSetup.CurrentTask.DisplayName.Key!;
                } else {
                    lblRunningTask.TranslationKey = "[$NO_TASK_RUNNING]";
                }
            }), DispatcherPriority.Normal);
        }
    }
}
