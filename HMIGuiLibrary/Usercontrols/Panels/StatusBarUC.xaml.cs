using HMIUtilLibrary.Application;
using HMIUtilLibrary.Datatypes.Cell;
using HMIUtilLibrary.Datatypes.Enums;
using System.ComponentModel;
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
            lblCurrentUser.TranslationSource = ETranslationSource.DoNotTranslate;
            lblCurrentUser.TranslationKey = CellSetup.CurrentUser?.Username.ToString()!;            

            CellSetup.CellTaskStartingEvent += CellTaskStartingEvent;
            CellSetup.CellTaskEndedEvent += CellTaskEndedEvent;
            CellSetup.NotificationLevelChangedEvent += NotificationLevelChangedEvent;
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

        private void SetNotificationLevel(ENotificationSeverity? level) {
            this.Dispatcher.InvokeAsync(new Action(() => {
                lblNotificationLevel.TranslationKey = level != null ? ((ENotificationSeverity)level).GetTranslationKey() : "NO_NOTIFICATIONS";
                lblNotificationLevel.FontWeight = (level >= ENotificationSeverity.Alert ? FontWeights.Bold : FontWeights.Normal);
                lblNotificationLevel.Foreground = (level >= ENotificationSeverity.Critical ? Brushes.Red : (level >= ENotificationSeverity.Alert ? Brushes.OrangeRed : Brushes.Black));
            }), DispatcherPriority.Normal);
        }

        private void SetRunningTask(CellTask? task) {
            this.Dispatcher.InvokeAsync(new Action(() => {
                if (CellSetup.CurrentTask != null) {
                    lblRunningTask.TranslationSource = ETranslationSource.DoNotTranslate;
                    lblRunningTask.TranslationKey = CellSetup.CurrentTask.ToString()!;
                } else {
                    lblRunningTask.TranslationSource = ETranslationSource.Core;
                    lblRunningTask.TranslationKey = "NO_TASK_RUNNING";
                }
            }), DispatcherPriority.Normal);
        }

        private void OnClosing(object? sender, CancelEventArgs e) {
            CellSetup.CellTaskStartingEvent -= CellTaskStartingEvent;
            CellSetup.CellTaskEndedEvent -= CellTaskEndedEvent;
            CellSetup.NotificationLevelChangedEvent -= NotificationLevelChangedEvent;
        }
    }
}
