using HMIUtilLibrary.Application;
using HMIUtilLibrary.Datatypes.Basic;
using HMIUtilLibrary.Datatypes.Cell;
using HMIUtilLibrary.Robots;
using System.ComponentModel;
using System.Windows;
using System.Windows.Controls;
using Frame = HMIUtilLibrary.Datatypes.Cell.Frame;
using Translate = HMIUtilLibrary.Application.CellTranslation;

namespace HMIGuiLibrary.Usercontrols.Subelements {

    public partial class FrameDetailsUC : UserControl {
        public FrameDetailsUC() {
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
            lblParentFrameHeader.Content = Translate.ApplyCore("PARENT_FRAME") + ":";
            tbkRobotInteraction.Text = Translate.ApplyCore("ROBOT_INTERACTION");
        }

        private void OnLoaded(object sender, RoutedEventArgs e) {
            if (Window.GetWindow(this) != null) Window.GetWindow(this).Closing += OnClosing;
        }

        public void SetFrom(Frame? f) {
            if (f != null) {
                tbDisplayName.Text = f.DisplayName.Text;
                tbId.Text = f.Id;
                cbParentFrame.SelectedItem = f.ParentFrame;
                ucPose.SetFrom(f.Pose);
                Visibility = Visibility.Visible;
            } else {
                tbDisplayName.Text = "";
                tbId.Text = "";
                cbParentFrame.SelectedIndex = -1;
                ucPose.SetFrom(null);
                Visibility = Visibility.Hidden;
            }
        }

        public void SetEditable(bool editable) {
            tbDisplayName.IsEnabled = false;
            tbId.IsEnabled = false;
            cbParentFrame.IsEnabled = editable;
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
            CellSetup.LanguageChangedEvent -= LoadTranslation;
        }

        private void CallbackTeachCurrentPosition(IRobotController controller) {
            if (cbParentFrame.SelectedItem != null && cbParentFrame.SelectedItem is Frame) {
                ucPose.SetFrom(CellSetup.CalculateTotalTransform((Frame)cbParentFrame.SelectedItem, controller.TCP));
            }
        }

        private Goal? CallbackGetMoveToPositionGoal(IRobotController controller) {
            if (cbParentFrame.SelectedItem != null && cbParentFrame.SelectedItem is Frame) {
                Pose p = new Pose();
                ucPose.SetTo(p);
                return new Goal("Tmp", "tmp", (Frame)cbParentFrame.SelectedItem, p);
            } else {
                return null;
            }
        }
    }
}
