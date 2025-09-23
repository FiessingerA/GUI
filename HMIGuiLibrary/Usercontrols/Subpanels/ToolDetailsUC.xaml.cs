using HMIUtilLibrary.Application;
using HMIUtilLibrary.Datatypes.Cell;
using System.Windows;
using System.Windows.Controls;

namespace HMIGuiLibrary.Usercontrols.Subpanels {

    public partial class ToolDetailsUC : UserControl {
        public ToolDetailsUC() {
            InitializeComponent();

            CellSetup.LicenceCheckLazy(false);

            Load();
        }

        private void Load() {
            ucPose.SetEditable(false);
        }

        public void SetFrom(Tool? t) {
            if (t != null) {
                tbDisplayName.TranslationKey = t.DisplayName.Key;
                tbID.Text = t.Id;
                tbFrame.TranslationKey = t.FrameData.DisplayName.Key;
                ucPose.SetFrom(t.FrameData.Pose);
                Visibility = Visibility.Visible;
            } else {
                tbDisplayName.TranslationKey = "";
                tbID.Text = "";
                tbFrame.TranslationKey = "";
                ucPose.SetFrom(null);
                Visibility = Visibility.Hidden;
            }
        }

        public void SetTo(Tool? t) {
            if (t != null) {
                ucPose.SetTo(t.FrameData.Pose);
            }
        }

        public void SetEditable(bool editable) {
            tbDisplayName.IsEnabled = false;
            tbID.IsEnabled = false;
            tbFrame.IsEnabled = false;
            ucPose.SetEditable(editable);
        }
    }
}
