using HMIUtilLibrary.Application;
using HMIUtilLibrary.Robots;
using System.ComponentModel;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Threading;

namespace HMIGuiLibrary.Usercontrols.Subpanels {
    public partial class RobotJointsDetailsUC : UserControl {

        public IRobotController? Controller { get; private set; }

        public RobotJointsDetailsUC() {
            InitializeComponent();
            CellSetup.LicenceCheckLazy(false);
            ucJoints.SetEditable(false);

            Load();
        }

        private void Load() {
        }

        private void OnLoaded(object sender, RoutedEventArgs e) {
            if (Window.GetWindow(this) != null) Window.GetWindow(this).Closing += OnClosing;
        }

        public void SetRobotController(IRobotController controller) {
            if (CellSetup.LicenceCheckLazy(false)) {
                Controller = controller;
                if (Controller != null) {
                    Controller.RobotStateUpdatedEvent += Controller_RobotStateUpdatedEvent;
                }
            }
        }

        private void Controller_RobotStateUpdatedEvent(object? sender, EventArgs e) {
            if (Controller != null) {
                this.Dispatcher.InvokeAsync(new Action(() => {
                    ucJoints.SetFrom(Controller.Joints);
                }), DispatcherPriority.Normal);
            }
        }

        private void OnClosing(object? sender, CancelEventArgs e) {
            
        }

        private void btnCopyJoints_Click(object sender, RoutedEventArgs e) {
            if (Controller != null) {
                Clipboard.SetText("new Joints6R(" + Controller.Joints.ToCopyString() + ")");
            }
        }
    }
}
