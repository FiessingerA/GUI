using HMIUtilLibrary.Application;
using HMIUtilLibrary.Datatypes.Basic;
using HMIUtilLibrary.Datatypes.Cell;
using HMIUtilLibrary.Datatypes.Interfaces;
using HMIUtilLibrary.Robots;
using System.ComponentModel;
using System.Windows;
using System.Windows.Controls;
using Frame = HMIUtilLibrary.Datatypes.Cell.Frame;
using Translate = HMIUtilLibrary.Application.CellTranslation;

namespace HMIGuiLibrary.Usercontrols.Subpanels {

    public partial class GoalDetailsUC : UserControl {
        public GoalDetailsUC() {
            InitializeComponent();

            CellSetup.LicenceCheckLazy(false);

            ucRobotInteraction.CallbackTeachCurrentPosition = CallbackTeachCurrentPosition;
            ucRobotInteraction.CallbackGetMoveToPositionGoal = CallbackGetMoveToPositionGoal;

            CellSetup.LanguageChangedEvent += LoadTranslation;

            LoadTranslation(null, EventArgs.Empty);
            Load();
        }

        private void Load() {
            cbParentFrame.ItemsSource = CellSetup.Frames;
        }

        private void LoadTranslation(object? sender, EventArgs e) {
            lblDisplayNameHeader.Content = Translate.ApplyCore("DISPLAY_NAME") + ":";
            lblIDHeader.Content = Translate.ApplyCore("ID") + ":";
            lblGoalTypeHeader.Content = Translate.ApplyCore("GOAL_TYPE") + ":";
            lblParentFrameHeader.Content = Translate.ApplyCore("PARENT_FRAME") + ":";
            tbkRobotInteraction.Text = Translate.ApplyCore("ROBOT_INTERACTION");
            rbPose.Content = Translate.ApplyCore("POSE");
            rbJoints.Content = Translate.ApplyCore("JOINTS");
        }

        private void OnLoaded(object sender, RoutedEventArgs e) {
            if (Window.GetWindow(this) != null) Window.GetWindow(this).Closing += OnClosing;
        }

        public void SetFrom(CellGoal? g) {
            if (g != null) {
                tbDisplayName.Text = g.DisplayName.Text;
                tbId.Text = g.Id;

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
                tbDisplayName.Text = "";
                tbId.Text = "";
                rbPose.IsChecked = true;
                cbParentFrame.SelectedIndex = -1;
                ucPose.SetFrom(null);
                ucConfig.SetFrom(null);
                ucJoints.SetFrom(null);
                Visibility = Visibility.Hidden;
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
        }

        public void SetTo(CellGoal? g) {
            if (g is CartesianCellGoal cg) {
                cg.ParentFrame = (Frame)cbParentFrame.SelectedItem;
                ucPose.SetTo(cg.Pose);
                if (cg.Config == null) cg.Config = new Config();
                ucConfig.SetTo(cg.Config);
            } else if (g is JointsCellGoal jg) {
                ucJoints.SetTo(jg.Joints);
            }
        }

        private void GoalTypeChanged(object sender, RoutedEventArgs e) {
            if (ucPose != null && ucJoints != null) {
                lblParentFrameHeader.Visibility = rbPose.IsChecked == true ? Visibility.Visible : Visibility.Collapsed;
                cbParentFrame.Visibility = rbPose.IsChecked == true ? Visibility.Visible : Visibility.Collapsed;
                ucPose.Visibility = rbPose.IsChecked == true ? Visibility.Visible : Visibility.Collapsed;
                ucJoints.Visibility = rbJoints.IsChecked == true ? Visibility.Visible : Visibility.Collapsed;
                ucConfig.Visibility = rbPose.IsChecked == true ? Visibility.Visible : Visibility.Collapsed;
            }
        }

        private void OnClosing(object? sender, CancelEventArgs e) {
            CellSetup.LanguageChangedEvent -= LoadTranslation;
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
