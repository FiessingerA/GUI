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
    }
}
