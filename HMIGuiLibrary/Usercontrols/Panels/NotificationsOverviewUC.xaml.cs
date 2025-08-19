using HMIGuiLibrary.Elements;
using HMIUtilLibrary.Application;
using HMIUtilLibrary.Datatypes.Cell;
using HMIUtilLibrary.Datatypes.Enums;
using System.Windows;
using System.Windows.Controls;

namespace HMIGuiLibrary.Usercontrols.Panels {
    public partial class NotificationsOverviewUC : UserControl {

        public bool AcknowledgeAllowed { get; private set; } = false;

        public NotificationsOverviewUC() {
            InitializeComponent();
            Load();
        }

        private void Load() {
            WindowStateWatcher window_watcher = new WindowStateWatcher(this);
            window_watcher.SubscribeToCellUserRoleChangedEvent(OnUserRoleChanged);
            window_watcher.LinkListToCollection(dgList, CellSetup.Notifications, true);
        }

        private void OnUserRoleChanged(UserRoleChangedEventArgs e) {
            AcknowledgeAllowed = e.NewRole != null && e.NewRole.CheckGranted(EPermission.AcknowledgeNotifications);
        }

        private void btnAcknowledge_Click(object? sender, RoutedEventArgs e) {
            if (sender is Button button) {
                if (button.DataContext is Notification notification) {
                    CellSetup.AcknowledgeNotification(notification);
                }
            }
        }
    }
}
