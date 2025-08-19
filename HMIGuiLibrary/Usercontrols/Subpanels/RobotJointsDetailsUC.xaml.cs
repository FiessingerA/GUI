using HMIGuiLibrary.Elements;
using HMIUtilLibrary.Application;
using HMIUtilLibrary.Robots;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Threading;

namespace HMIGuiLibrary.Usercontrols.Subpanels {
    public partial class RobotJointsDetailsUC : UserControl {

        public IRobotController? Controller { get; private set; }

        public RobotJointsDetailsUC() {
            InitializeComponent();
            CellSetup.LicenceCheckLazy(false);
            Load();
        }

        private void Load() {
            WindowStateWatcher window_watcher = new WindowStateWatcher(this);
            window_watcher.SubscribeToWindowClosedEvent(OnWindowClosed);

            ucJoints.SetEditable(false);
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

        private void OnWindowClosed() {
            if (Controller != null) Controller.RobotStateUpdatedEvent -= Controller_RobotStateUpdatedEvent;
        }

        private void btnCopyJoints_Click(object sender, RoutedEventArgs e) {
            if (Controller != null) {
                Clipboard.SetText("new Joints6R(" + Controller.Joints.ToCopyString() + ")");
            }
        }
    }
}
