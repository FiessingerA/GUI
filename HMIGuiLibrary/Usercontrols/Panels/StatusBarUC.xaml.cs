using HMIUtilLibrary.Application;
using HMIUtilLibrary.Datatypes.Cell;
using System.ComponentModel;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using System.Windows.Threading;
using Translate = HMIUtilLibrary.Application.CellTranslation;

namespace HMIGuiLibrary.Usercontrols.Panels {

    public partial class StatusBarUC : UserControl {

        public StatusBarUC() {
            InitializeComponent();

            CellSetup.LicenceCheckLazy(false);

            SetNotificationLevel(CellSetup.GetNotificationsLevel());
            SetRunningTask(CellSetup.CurrentTask);
            lblCurrentUser.Content = CellSetup.CurrentUser?.Username;

            CellSetup.CellTaskStartingEvent += CellTaskStartingEvent;
            CellSetup.CellTaskEndedEvent += CellTaskEndedEvent;
            CellSetup.NotificationLevelChangedEvent += NotificationLevelChangedEvent;
            CellSetup.LanguageChangedEvent += LoadTranslation;

            LoadTranslation(null, EventArgs.Empty);
        }

        private void LoadTranslation(object? sender, EventArgs e) {
            lblNotificationLevelHeader.Content = Translate.ApplyCore("NOTIFICATION_LEVEL") + ":";
            lblRunningTaskHeader.Content = Translate.ApplyCore("RUNNING_TASK") + ":";
            lblRunningTask.Content = CellSetup.CurrentTask != null ? CellSetup.CurrentTask.ToString() : Translate.ApplyCore("NO_TASK_RUNNING");
            lblCurrentUserHeader.Content = Translate.ApplyCore("CURRENT_USER") + ":";
            btnLogout.Content = Translate.ApplyCore("LOGOUT");
            SetNotificationLevel(CellSetup.GetNotificationsLevel());
        }

        private void OnLoaded(object sender, RoutedEventArgs e) {
            if (Window.GetWindow(this) != null) Window.GetWindow(this).Closing += OnClosing;
        }

        private void btnLogout_Click(object sender, RoutedEventArgs e) {
            CellSetup.LogoutUser();
        }

        private void CellTaskStartingEvent(object? sender, CellTaskStartingEventArgs e) {
            SetRunningTask(e.Task);
        }

        private void CellTaskEndedEvent(object? sender, CellTaskEndedEventArgs e) {
            SetRunningTask(null);
        }

        private void NotificationLevelChangedEvent(object? sender, NotificationLevelChangedEventArgs e) {
            SetNotificationLevel(e.NewLevel);
        }

        private void SetNotificationLevel(NotificationSeverity? level) {
            this.Dispatcher.Invoke(new Action(() => {
                lblNotificationLevel.Content = (level != null ? Translate.ApplyCore(((NotificationSeverity)level).GetTranslationKey()) : Translate.ApplyCore("NO_NOTIFICATIONS"));
                lblNotificationLevel.FontWeight = (level >= NotificationSeverity.Alert ? FontWeights.Bold : FontWeights.Normal);
                lblNotificationLevel.Foreground = (level >= NotificationSeverity.Critical ? Brushes.Red : (level >= NotificationSeverity.Alert ? Brushes.OrangeRed : Brushes.Black));
            }), DispatcherPriority.Normal);
        }

        private void SetRunningTask(CellTask? task) {
            this.Dispatcher.Invoke(new Action(() => {
                lblRunningTask.Content = task != null ? task.ToString() : Translate.ApplyCore("NO_TASK_RUNNING");
            }), DispatcherPriority.Normal);
        }

        private void OnClosing(object? sender, CancelEventArgs e) {
            CellSetup.CellTaskStartingEvent -= CellTaskStartingEvent;
            CellSetup.CellTaskEndedEvent -= CellTaskEndedEvent;
            CellSetup.NotificationLevelChangedEvent -= NotificationLevelChangedEvent;
            CellSetup.LanguageChangedEvent -= LoadTranslation;
        }
    }
}
