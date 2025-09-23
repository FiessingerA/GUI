using HMIGuiLibrary.Elements;
using HMIUtilLibrary.Application;
using HMIUtilLibrary.Datatypes.Basic;
using HMIUtilLibrary.Datatypes.Cell;
using HMIUtilLibrary.Datatypes.Interfaces;
using HMIUtilLibrary.Robots;
using System.Windows;
using System.Windows.Controls;
using Frame = HMIUtilLibrary.Datatypes.Cell.Frame;

namespace HMIGuiLibrary.Usercontrols.Subpanels {

    public partial class GoalDetailsUC : UserControl {
        public GoalDetailsUC() {
            InitializeComponent();

            CellSetup.LicenceCheckLazy(false);

            ucRobotInteraction.CallbackTeachCurrentPosition = CallbackTeachCurrentPosition;
            ucRobotInteraction.CallbackGetMoveToPositionGoal = CallbackGetMoveToPositionGoal;

            Load();
        }

        private void Load() {
            WindowStateWatcher window_watcher = new WindowStateWatcher(this);
            window_watcher.LinkListToCollection(cbParentFrame, CellSetup.Frames, false);
        }

        public void SetFrom(CellGoal? g) {
            if (g != null) {
                tbDisplayName.TranslationKey = g.DisplayName.Key;
                tbId.Text = g.Id;
                chkVisible.IsChecked = g.Visible;

                if (g is CartesianCellGoal cg) {
                    rbPose.IsChecked = true;
                    cbParentFrame.SelectedItem = cg.ParentFrame;
                    ucPose.SetFrom(cg.Pose);
                    ucConfig.SetFrom(cg.Config);
                } else if (g is JointsCellGoal jg) {
                    rbJoints.IsChecked = true;
                    ucJoints.SetFrom(jg.Joints);
                }

                Visibility = Visibility.Visible;
            } else {
                tbDisplayName.TranslationKey = "";
                tbId.Text = "";
                rbPose.IsChecked = true;
                cbParentFrame.SelectedIndex = -1;
                ucPose.SetFrom(null);
                ucConfig.SetFrom(null);
                ucJoints.SetFrom(null);
                Visibility = Visibility.Hidden;
                chkVisible.IsChecked = false;
            }
        }

        public void SetEditable(bool editable) {
            tbDisplayName.IsEnabled = false;
            tbId.IsEnabled = false;
            rbPose.IsEnabled = false;
            rbJoints.IsEnabled = false;
            cbParentFrame.IsEnabled = editable;
            ucPose.SetEditable(editable);
            ucConfig.SetEditable(editable);
            ucJoints.SetEditable(editable);
            ucRobotInteraction.SetEditable(editable);
            chkVisible.IsEnabled = editable;
        }

        public void SetTo(CellGoal? g) {
            if (g is CartesianCellGoal cg) {
                cg.ParentFrame = (Frame)cbParentFrame.SelectedItem;
                ucPose.SetTo(cg.Pose);
                if (cg.Config == null) cg.Config = new Config();
                ucConfig.SetTo(cg.Config);
                cg.Visible = chkVisible.IsChecked == true;
            } else if (g is JointsCellGoal jg) {
                ucJoints.SetTo(jg.Joints);
                jg.Visible = chkVisible.IsChecked == true;
            }
        }

        private void GoalTypeChanged(object sender, RoutedEventArgs e) {
            if (ucPose != null && ucJoints != null) {
                lblParentFrameHeader.Visibility = rbPose.IsChecked == true ? Visibility.Visible : Visibility.Hidden;
                lblCartesianCoordinatesHeader.Visibility = rbPose.IsChecked == true ? Visibility.Visible : Visibility.Hidden;
                lblArmConfigHeader.Visibility = rbPose.IsChecked == true ? Visibility.Visible : Visibility.Hidden;
                lblJointCoordinatesHeader.Visibility = rbJoints.IsChecked == true ? Visibility.Visible : Visibility.Hidden;
                cbParentFrame.Visibility = rbPose.IsChecked == true ? Visibility.Visible : Visibility.Hidden;
                ucPose.Visibility = rbPose.IsChecked == true ? Visibility.Visible : Visibility.Hidden;
                ucJoints.Visibility = rbJoints.IsChecked == true ? Visibility.Visible : Visibility.Hidden;
                ucConfig.Visibility = rbPose.IsChecked == true ? Visibility.Visible : Visibility.Hidden;
            }
        }

        private void CallbackTeachCurrentPosition(IRobotController controller) {
            if (rbPose.IsChecked == true && cbParentFrame.SelectedItem is Frame frame) {
                ucPose.SetFrom(CellSetup.CalculateTotalTransform(frame, controller.TCP));
            } else if (rbJoints.IsChecked == true) {
                ucJoints.SetFrom(controller.Joints);
            }
        }

        private IGoal? CallbackGetMoveToPositionGoal(IRobotController controller) {
            if (rbPose.IsChecked == true && cbParentFrame.SelectedItem is Frame frame) {
                Pose p = new Pose();
                ucPose.SetTo(p);
                return new CartesianSimpleGoal(frame, p);
            } else if (rbJoints.IsChecked == true) {
                Joints6R j = new Joints6R();
                ucJoints.SetTo(j);
                return new JointsSimpleGoal(j);
            } else {
                return null;
            }
        }
    }
}
