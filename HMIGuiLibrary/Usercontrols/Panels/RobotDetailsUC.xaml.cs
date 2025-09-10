using HMIGuiLibrary.Elements;
using HMIUtilLibrary.Application;
using HMIUtilLibrary.Datatypes.Enums;
using HMIUtilLibrary.Robots;
using System.Windows;
using System.Windows.Controls;

namespace HMIGuiLibrary.Usercontrols.Panels {

    public partial class RobotDetailsUC : UserControl {

        public IRobotController? Controller { get; private set; }

        public RobotDetailsUC() {
            InitializeComponent();
            CellSetup.LicenceCheckLazy(false);
            Load();
        }

        private void Load() {
            WindowStateWatcher window_watcher = new WindowStateWatcher(this);
            window_watcher.SubscribeToCellUserRoleChangedEvent(OnUserRoleChanged);

            tbDisplayName.IsEnabled = false;
            tbId.IsEnabled = false;
        }

        private void OnUserRoleChanged(UserRoleChangedEventArgs e) {
            tiTCP.Visibility = CellSetup.CheckGranted(e.NewRole, EPermission.SeeTCPSelection) ? Visibility.Visible : Visibility.Collapsed;
        }

        public void SetRobotController(IRobotController controller) {
            if (CellSetup.LicenceCheckLazy(false)) {
                Controller = controller;
                ucStatusDetails.SetRobotController(controller);
                ucJointsDetails.SetRobotController(controller);
                ucPoseDetails.SetRobotController(controller);
                ucToolDetails.SetRobotController(controller);
                if (Controller != null) {
                    tbDisplayName.TranslationKey = Controller.DisplayName.Key;
                    tbId.Text = Controller.Id;
                } else {
                    tbDisplayName.TranslationKey = "";
                    tbId.Text = "";
                }
            }
        }

        private void ClearError_Click(object sender, RoutedEventArgs e) {
            if (Controller != null) {
                Controller.ClearError();
            }
        }
    }
}
