using HMIGuiLibrary.Elements;
using HMIUtilLibrary.Application;
using HMIUtilLibrary.Datatypes.Enums;
using System.Windows;
using System.Windows.Controls;

namespace HMIExampleProject1.Windows {
    public partial class MainWindow : Window {

        private bool is_close_button_not_clicked = false;

        public MainWindow() {
            InitializeComponent();

            WindowState = CellSetup.GeneralMainWindowState;
            WindowStyle = CellSetup.GeneralMainWindowStyle;
            ResizeMode = CellSetup.GeneralMainWindowResizeMode;

            CellSetup.OnLogoutRequest += OnLogout;

            WindowStateWatcher window_watcher = new WindowStateWatcher(this);
            window_watcher.SubscribeToCellUserRoleChangedEvent(OnUserRoleChanged);
            window_watcher.SubscribeToWindowClosingEvent(OnWindowClosing);

            // ToDo: Bind application properties to UI properties, e.g.:
            // ApplicationProperties properties = ApplicationProgram.Instance.Properties;
            // properties.AddBinding("CycleStopRequest", ucApplication, BasicApplicationDetailsUC.CycleStopRequestProperty);
        }

        private void OnUserRoleChanged(UserRoleChangedEventArgs e) {
            // ToDo: Configure TabItem visibilites respective to the configured user role
            tiLicence.Visibility = e.NewRole != null && e.NewRole.CheckGranted(EPermission.ManageLicence) ? Visibility.Visible : Visibility.Collapsed;
            tiLogs.Visibility = e.NewRole != null && e.NewRole.CheckGranted(EPermission.SeeLogs) ? Visibility.Visible : Visibility.Collapsed;

            // select the first visible tab
            for (int i = 0; i < tcTabs.Items.Count; i++) {
                if (tcTabs.Items[i] is TabItem ti) {
                    if (ti.Visibility == Visibility.Visible) {
                        tcTabs.SelectedIndex = i;
                        break;
                    }
                }
            }
        }

        private void OnLogout(object? sender, EventArgs e) {
            CellSetup.OnLogoutRequest -= OnLogout;
            is_close_button_not_clicked = true;
            Close();
        }

        private void OnWindowClosing() {
            if (!is_close_button_not_clicked) Application.Current.Shutdown();
        }
    }
}