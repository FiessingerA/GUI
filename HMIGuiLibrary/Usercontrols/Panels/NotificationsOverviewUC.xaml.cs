using HMIGuiLibrary.Customcontrols;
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
            window_watcher.LinkListToCollection(lbList, CellSetup.Notifications, true);
        }

        private void OnUserRoleChanged(UserRoleChangedEventArgs e) {
            AcknowledgeAllowed = CellSetup.CheckGranted(e.NewRole, EPermission.AcknowledgeNotifications);
        }

        private void btnAcknowledge_Click(object sender, RoutedEventArgs e) {
            if (sender is NotificationCustomControl notification_control) {
                Notification? notification = CellSetup.GetNotification(notification_control.NotificationId);
                if (notification != null) {
                    CellSetup.AcknowledgeNotification(notification);
                }
            }
        }
    }
}
