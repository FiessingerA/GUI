using HMIUtilLibrary.Application;
using HMIUtilLibrary.Datatypes.Basic;
using HMIUtilLibrary.Robots;
using System.ComponentModel;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Threading;
using Frame = HMIUtilLibrary.Datatypes.Cell.Frame;

namespace HMIGuiLibrary.Usercontrols.Subpanels {

    public partial class RobotPoseDetailsUC : UserControl {

        public IRobotController? Controller { get; private set; }

        public RobotPoseDetailsUC() {
            InitializeComponent();

            CellSetup.LicenceCheckLazy(false);

            ucPose.SetEditable(false);
            ucConfig.SetEditable(false);
            Load();
        }

        private void Load() {
            cbReferenceFrame.ItemsSource = CellSetup.Frames;
            cbReferenceFrame.SelectedIndex = 0;
        }

        private void OnLoaded(object sender, RoutedEventArgs e) {
            if (Window.GetWindow(this) != null) Window.GetWindow(this).Closing += OnClosing;
        }

        public void SetRobotController(IRobotController controller) {
            if (CellSetup.LicenceCheckLazy(false)) {
                Controller = controller;
                if (Controller != null) {
                    lblConfigHeader.Visibility = Controller.ProvidesConfig ? Visibility.Visible : Visibility.Collapsed;
                    ucConfig.Visibility = Controller.ProvidesConfig ? Visibility.Visible : Visibility.Collapsed;
                    Controller.RobotStateUpdatedEvent += Controller_RobotStateUpdatedEvent;
                }
            }
        }

        private void Controller_RobotStateUpdatedEvent(object? sender, EventArgs e) {
            if (Controller != null) {
                this.Dispatcher.InvokeAsync(new Action(() => {

                    if (Controller.World != null && Controller.TCP != null) {
                        if (cbReferenceFrame.SelectedItem is Frame frame) {
                            ucPose.SetFrom(CellSetup.CalculateTotalTransform(frame, Controller.TCP));
                        }
                    }
                    ucConfig.SetFrom(Controller.CurrentConfig);
                }), DispatcherPriority.Normal);
            }
        }

        private void OnClosing(object? sender, CancelEventArgs e) {
            if (Controller != null) Controller.RobotStateUpdatedEvent -= Controller_RobotStateUpdatedEvent;
            cbReferenceFrame.ItemsSource = null;
        }

        private void btnCopyPose_Click(object sender, RoutedEventArgs e) {
            if (Controller != null) {
                Pose pose = CellSetup.CalculateTotalTransform((Frame)cbReferenceFrame.SelectedItem, Controller.TCP);
                string str = "new Pose(" + pose.ToCopyString() + ")";
                Clipboard.SetText(str);
            }
        }
    }
}
