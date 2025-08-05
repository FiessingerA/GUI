using HMIUtilLibrary.Application;
using HMIUtilLibrary.Datatypes.Cell;
using System.ComponentModel;
using System.Windows;
using System.Windows.Controls;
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
            lblDisplayNameHeader.Content = Translate.ApplyCore("DISPLAY_NAME") + ":";
            lblIDHeader.Content = Translate.ApplyCore("ID") + ":";
            lblFrameHeader.Content = Translate.ApplyCore("Tool_FRAME") + ":";
        }

        private void OnLoaded(object sender, RoutedEventArgs e) {
            if (Window.GetWindow(this) != null) Window.GetWindow(this).Closing += OnClosing;
        }

        public void SetFrom(Tool? t) {
            if (t != null) {
                tbDisplayName.Text = t.DisplayName.Text;
                tbID.Text = t.Id;
                tbFrame.Text = t.FrameData.DisplayName.Text;
                ucPose.SetFrom(t.FrameData.Pose);
                Visibility = Visibility.Visible;
            } else {
                tbDisplayName.Text = "";
                tbID.Text = "";
                tbFrame.Text = "";
                ucPose.SetFrom(null);
                Visibility = Visibility.Hidden;
            }
        }

        public void SetEditable(bool editable) {
            tbDisplayName.IsEnabled = false;
            tbID.IsEnabled = false;
            tbFrame.IsEnabled = false;
            ucPose.SetEditable(editable);
        }

        private void OnClosing(object? sender, CancelEventArgs e) {
            CellSetup.LanguageChangedEvent -= LoadTranslation;
        }
    }
}
