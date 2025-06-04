using HMIUtilLibrary.Application;
using HMIUtilLibrary.Datatypes.Basic;
using HMIUtilLibrary.Datatypes.Cell;
using HMIUtilLibrary.Datatypes.Enums;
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

        public void SetFrom(Goal? g) {
            if (g != null) {
                tbDisplayName.Text = g.DisplayName.Text;
                tbId.Text = g.Id;

                if (g.GoalType == EGoalType.Cartesian) {
                    rbPose.IsChecked = true;
                } else if (g.GoalType == EGoalType.Joints) {
                    rbJoints.IsChecked = true;
                }

                cbParentFrame.SelectedItem = g.ParentFrame;
                ucPose.SetFrom(g.Pose);
                ucConfig.SetFrom(g.Config);
                ucJoints.SetFrom(g.Joints);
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
            rbPose.IsEnabled = editable;
            rbJoints.IsEnabled = editable;
            cbParentFrame.IsEnabled = editable;
            ucPose.SetEditable(editable);
            ucConfig.SetEditable(editable);
            ucJoints.SetEditable(editable);
            ucRobotInteraction.SetEditable(editable);
        }

        public void SetTo(Goal? g) {
            if (g != null) {
                g.GoalType = rbPose.IsChecked == true ? EGoalType.Cartesian : (rbJoints.IsChecked == true ? EGoalType.Joints : EGoalType.Undefined);
                g.ParentFrame = (Frame)cbParentFrame.SelectedItem;

                if (g.GoalType == EGoalType.Cartesian) {
                    if (g.Pose == null) g.Pose = new Pose();
                    if (g.Config == null) g.Config = new Config();
                    ucPose.SetTo(g.Pose);
                    ucConfig.SetTo(g.Config);
                    g.Joints = null;
                } else if (g.GoalType == EGoalType.Joints) {
                    if (g.Joints == null) g.Joints = new Joints6R();
                    ucJoints.SetTo(g.Joints);
                    g.Pose = null;
                    g.Config = null;
                }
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
            if (rbPose.IsChecked == true && cbParentFrame.SelectedItem != null && cbParentFrame.SelectedItem is Frame) {
                ucPose.SetFrom(CellSetup.CalculateTotalTransform((Frame)cbParentFrame.SelectedItem, controller.TCP));
            } else if (rbJoints.IsChecked == true) {
                ucJoints.SetFrom(controller.Joints);
            }
        }

        private Goal? CallbackGetMoveToPositionGoal(IRobotController controller) {
            if (rbPose.IsChecked == true && cbParentFrame.SelectedItem != null && cbParentFrame.SelectedItem is Frame) {
                Pose p = new Pose();
                ucPose.SetTo(p);
                return new Goal("Tmp", "tmp", (Frame)cbParentFrame.SelectedItem, p);
            } else if (rbJoints.IsChecked == true) {
                Joints6R j = new Joints6R();
                ucJoints.SetTo(j);
                return new Goal("Tmp", "tmp", j);
            } else {
                return null;
            }
        }
    }
}
