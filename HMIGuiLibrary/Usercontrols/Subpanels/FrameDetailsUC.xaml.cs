using HMIUtilLibrary.Application;
using HMIUtilLibrary.Datatypes.Basic;
using HMIUtilLibrary.Datatypes.Cell;
using HMIUtilLibrary.Datatypes.Interfaces;
using HMIUtilLibrary.Robots;
using System.ComponentModel;
using System.Windows;
using System.Windows.Controls;
using Frame = HMIUtilLibrary.Datatypes.Cell.Frame;

namespace HMIGuiLibrary.Usercontrols.Subpanels {

    public partial class FrameDetailsUC : UserControl {
        public FrameDetailsUC() {
            InitializeComponent();

            CellSetup.LicenceCheckLazy(false);

            ucRobotInteraction.CallbackTeachCurrentPosition = CallbackTeachCurrentPosition;
            ucRobotInteraction.CallbackGetMoveToPositionGoal = CallbackGetMoveToPositionGoal;

            Load();
        }

        private void Load() {
            cbParentFrame.ItemsSource = CellSetup.Frames;
        }

        private void OnLoaded(object sender, RoutedEventArgs e) {
            if (Window.GetWindow(this) != null) Window.GetWindow(this).Closing += OnClosing;
        }

        public void SetFrom(Frame? f) {
            if (f != null) {
                tbDisplayName.TranslationKey = f.DisplayName.Key;
                tbId.Text = f.Id;
                cbParentFrame.SelectedItem = f.ParentFrame;
                ucPose.SetFrom(f.Pose);
                Visibility = Visibility.Visible;
            } else {
                tbDisplayName.TranslationKey = "";
                tbId.Text = "";
                cbParentFrame.SelectedIndex = -1;
                ucPose.SetFrom(null);
                Visibility = Visibility.Hidden;
            }
        }

        public void SetEditable(bool editable) {
            tbDisplayName.IsEnabled = false;
            tbId.IsEnabled = false;
            cbParentFrame.IsEnabled = false;
            ucPose.SetEditable(editable);
            ucRobotInteraction.SetEditable(editable);
        }

        public void SetTo(Frame? f) {
            if (f != null) {
                f.ParentFrame = (Frame)cbParentFrame.SelectedItem;
                ucPose.SetTo(f.Pose);
            }
        }

        private void OnClosing(object? sender, CancelEventArgs e) {
            
        }

        private void CallbackTeachCurrentPosition(IRobotController controller) {
            if (cbParentFrame.SelectedItem is Frame frame) {
                ucPose.SetFrom(CellSetup.CalculateTotalTransform(frame, controller.TCP));
            }
        }

        private IGoal? CallbackGetMoveToPositionGoal(IRobotController controller) {
            if (cbParentFrame.SelectedItem is Frame frame) {
                Pose p = new Pose();
                ucPose.SetTo(p);
                return new CartesianSimpleGoal(frame, p);
            } else {
                return null;
            }
        }
    }
}
