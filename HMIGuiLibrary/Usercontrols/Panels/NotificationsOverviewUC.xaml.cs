using HMIUtilLibrary.Application;
using HMIUtilLibrary.Datatypes.Cell;
using HMIUtilLibrary.Datatypes.Enums;
using HMIUtilLibrary.Datatypes.Interfaces;
using System.ComponentModel;
using System.Windows;
using System.Windows.Controls;

namespace HMIGuiLibrary.Usercontrols.Panels {
    public partial class NotificationsOverviewUC : UserControl, INotifyChildPropertyChanged {

        public bool AcknowledgeAllowed { get; private set; } = false;

        public event PropertyChangedEventHandler? PropertyChanged;

        public NotificationsOverviewUC() {
            InitializeComponent();

            CellSetup.LicenceCheckLazy(false);

            CellSetup.UserRoleChangedEvent += ConfigureUserRole;

            Load();
        }

        private void Load() {
            if (CellSetup.LicenceCheckLazy(false)) dgList.ItemsSource = CellSetup.Notifications;
        }

        private void ConfigureUserRole(object? sender, UserRoleChangedEventArgs e) {
            AcknowledgeAllowed = e.NewRole != null && e.NewRole.CheckGranted(EPermission.AcknowledgeNotifications);
        }

        private void OnLoaded(object sender, RoutedEventArgs e) {
            if (Window.GetWindow(this) != null) Window.GetWindow(this).Closing += OnClosing;
        }

        private void btnAcknowledge_Click(object? sender, RoutedEventArgs e) {
            if (sender is Button button) {
                if (button.DataContext is Notification notification) {
                    CellSetup.AcknowledgeNotification(notification);
                }
            }
        }

        /// <inheritdoc/>
        public void OnPropertyChanged(string property_name) {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(property_name));
        }

        private void OnClosing(object? sender, CancelEventArgs e) {
            CellSetup.UserRoleChangedEvent -= ConfigureUserRole;
        }
    }
}
