using HMIUtilLibrary.Application;
using HMIUtilLibrary.Datatypes.Basic;
using HMIUtilLibrary.Datatypes.Enums;
using HMIUtilLibrary.Datatypes.Interfaces;
using System.ComponentModel;
using System.Windows;
using System.Windows.Controls;

namespace HMIExampleProject1.Windows {
    public partial class MainWindow : Window, INotifyChildPropertyChanged {

        public TranslateableProperty TitleLicence { get; private set; }
        public TranslateableProperty TitleGeneralInfo { get; private set; }
        public TranslateableProperty TitleLogs { get; private set; }
        // ToDo: Add more translateable properties for the tab headers

        public event PropertyChangedEventHandler? PropertyChanged;

        public MainWindow() {
            TitleLicence = new TranslateableProperty("TAB_LICENCE", this, nameof(TitleLicence), false);
            TitleGeneralInfo = new TranslateableProperty("TAB_GENERAL_INFO", this, nameof(TitleGeneralInfo), false);
            TitleLogs = new TranslateableProperty("TAB_LOGS", this, nameof(TitleLogs), false);
            // ToDo: Configure more translateable properties for the tab headers

            InitializeComponent();

            WindowState = CellSetup.GeneralMainWindowState;
            WindowStyle = CellSetup.GeneralMainWindowStyle;
            ResizeMode = CellSetup.GeneralMainWindowResizeMode;

            CellSetup.OnLogout += OnLogout;
            CellSetup.UserRoleChangedEvent += ConfigureUserRole;

            ConfigureUserRole(null, new UserRoleChangedEventArgs(CellSetup.CurrentUserRole));

            // ToDo: Bind application properties to UI properties, e.g.:
            // ApplicationProperties properties = ApplicationProgram.Instance.Properties;
            // properties.AddBinding("CycleStopRequest", ucApplication, BasicApplicationDetailsUC.CycleStopRequestProperty);
        }

        private void ConfigureUserRole(object? sender, UserRoleChangedEventArgs e) {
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
            Close();
        }

        /// <inheritdoc/>
        public void OnPropertyChanged(string property_name) {
            PropertyChangedEventHandler? handler = PropertyChanged;
            if (handler != null) handler(this, new PropertyChangedEventArgs(property_name));
        }

        private void OnClosing(object sender, CancelEventArgs e) {
            CellSetup.OnLogout -= OnLogout;
            CellSetup.UserRoleChangedEvent -= ConfigureUserRole;
        }
    }
}