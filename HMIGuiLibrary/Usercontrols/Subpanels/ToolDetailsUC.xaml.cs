using HMIUtilLibrary.Application;
using HMIUtilLibrary.Datatypes.Basic;
using HMIUtilLibrary.Datatypes.Cell;
using HMIUtilLibrary.Datatypes.Interfaces;
using HMIUtilLibrary.Robots;
using System.ComponentModel;
using System.Windows;
using System.Windows.Controls;
using Tool = HMIUtilLibrary.Datatypes.Cell.Tool;
using Translate = HMIUtilLibrary.Application.CellTranslation;

namespace HMIGuiLibrary.Usercontrols.Subpanels {

    public partial class ToolDetailsUC : UserControl {
        public ToolDetailsUC() {
            InitializeComponent();

            CellSetup.LicenceCheckLazy(false);
            CellSetup.LanguageChangedEvent += LoadTranslation;

            LoadTranslation(null, EventArgs.Empty);
            Load();
        }

        private void Load() {
            ucPose.SetEditable(false);
        }

        private void LoadTranslation(object? sender, EventArgs e) {
            lblToolDisplayNameHeader.Content = Translate.ApplyCore("DISPLAY_NAME") + ":";
            lblToolIDHeader.Content = Translate.ApplyCore("ID") + ":";
            lblToolFrameDisplayNameHeader.Content = Translate.ApplyCore("Tool_FRAME") + ":";
        }

        private void OnLoaded(object sender, RoutedEventArgs e) {
            if (Window.GetWindow(this) != null) Window.GetWindow(this).Closing += OnClosing;
        }

        public void SetFrom(Tool? t) {
            if (t != null) {
                tbToolDisplayName.Text = t.DisplayName;
                tbToolID.Text = t.Id;
                tbToolFrameDisplayName.Text = t.FrameData.DisplayName.Text;
                ucPose.SetFrom(t.FrameData.Pose);
                Visibility = Visibility.Visible;
            } else {
                tbToolDisplayName.Text = "";
                tbToolID.Text = "";
                tbToolFrameDisplayName.Text = "";
                ucPose.SetFrom(null);
                Visibility = Visibility.Hidden;
            }
        }

        public void SetEditable(bool editable) {
            tbToolDisplayName.IsEnabled = false;
            tbToolID.IsEnabled = false;
            tbToolFrameDisplayName.IsEnabled = false;
            ucPose.SetEditable(editable);
        }

        private void OnClosing(object? sender, CancelEventArgs e) {
            CellSetup.LanguageChangedEvent -= LoadTranslation;
        }
    }
}
