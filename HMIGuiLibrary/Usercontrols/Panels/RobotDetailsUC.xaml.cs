using HMIUtilLibrary.Application;
using HMIUtilLibrary.Datatypes.Enums;
using HMIUtilLibrary.Robots;
using System.ComponentModel;
using System.Windows;
using System.Windows.Controls;

namespace HMIGuiLibrary.Usercontrols.Panels {

    public partial class RobotDetailsUC : UserControl {

        public IRobotController? Controller { get; private set; }

        public RobotDetailsUC() {
            InitializeComponent();
            CellSetup.LicenceCheckLazy(false);

            tbDisplayName.IsEnabled = false;
            tbId.IsEnabled = false;

            ConfigureUserRole(null, new UserRoleChangedEventArgs(CellSetup.CurrentUserRole));

            LoadTranslation(null, EventArgs.Empty);

            CellSetup.LanguageChangedEvent += LoadTranslation;
            CellSetup.UserRoleChangedEvent += ConfigureUserRole;
            Load();
        }

        private void Load() {
        }

        private void ConfigureUserRole(object? sender, UserRoleChangedEventArgs e) {
            tiTCP.Visibility = e.NewRole != null && e.NewRole.CheckGranted(EPermission.SeeTCPSelection) ? Visibility.Visible : Visibility.Collapsed;
        }

        private void LoadTranslation(object? sender, EventArgs e) {
            if (Controller != null) tbDisplayName.Text = Controller.DisplayName.Text;
        }

        private void OnLoaded(object sender, RoutedEventArgs e) {
            if (Window.GetWindow(this) != null) Window.GetWindow(this).Closing += OnClosing;
        }

        public void SetRobotController(IRobotController controller) {
            if (CellSetup.LicenceCheckLazy(false)) {
                Controller = controller;
                ucStatusDetails.SetRobotController(controller);
                ucPoseDetails.SetRobotController(controller);
                ucToolDetails.SetRobotController(controller);
                if (Controller != null) {
                    tbDisplayName.Text = Controller.DisplayName.Text;
                    tbId.Text = Controller.Id;
                }
            }
        }

        private void OnClosing(object? sender, CancelEventArgs e) {
            CellSetup.LanguageChangedEvent -= LoadTranslation;
            CellSetup.UserRoleChangedEvent -= ConfigureUserRole;
        }

        private void ClearError_Click(object sender, RoutedEventArgs e) {
            if (Controller != null) {
                Controller.ClearError();
            }
        }
    }
}
