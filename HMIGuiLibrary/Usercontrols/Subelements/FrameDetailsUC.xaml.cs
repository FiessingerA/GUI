using HMIUtilLibrary.Application;
using HMIUtilLibrary.Robots;
using System.ComponentModel;
using System.Windows;
using System.Windows.Controls;
using Frame = HMIUtilLibrary.Datatypes.Cell.Frame;
using Translate = HMIUtilLibrary.Application.CellTranslation;

namespace HMIGuiLibrary.Usercontrols.Panels {

    public partial class FrameDetailsUC : UserControl {
        public FrameDetailsUC() {
            InitializeComponent();
            CellSetup.LanguageChangedEvent += LoadTranslation;

            LoadTranslation(null, EventArgs.Empty);
            Load();
        }

        private void Load() {
            cbParentFrame.ItemsSource = CellSetup.Frames;
            cbTakeFromSource.ItemsSource = CellSetup.RobotControllers;
            if (cbTakeFromSource.Items.Count > 0) cbTakeFromSource.SelectedIndex = 0;
        }

        private void LoadTranslation(object? sender, EventArgs e) {
            lblDisplayNameHeader.Content = Translate.ApplyCore("DISPLAY_NAME") + ":";
            lblIDHeader.Content = Translate.ApplyCore("ID") + ":";
            lblParentFrameHeader.Content = Translate.ApplyCore("PARENT_FRAME") + ":";
            btnTakeCurrentPosition.Content = Translate.ApplyCore("TEACH_CURRENT_TCP");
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
            btnTakeCurrentPosition.IsEnabled = editable;
            cbTakeFromSource.IsEnabled = editable;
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

        private void btnTeachCurrentTCP_Click(object sender, RoutedEventArgs e) {
            if (cbTakeFromSource.SelectedItem != null && cbTakeFromSource.SelectedItem is IRobotController) {
                IRobotController controller = (IRobotController)cbTakeFromSource.SelectedItem;
                if (cbParentFrame.SelectedItem != null && cbParentFrame.SelectedItem is Frame) {
                    ucPose.SetFrom(CellSetup.CalculateTotalTransform((Frame)cbParentFrame.SelectedItem, controller.TCP));
                }
            }
        }
    }
}
