using HMIUtilLibrary.Application;
using HMIUtilLibrary.Datatypes.Cell;
using System.Windows;
using System.Windows.Controls;

namespace HMIGuiLibrary.Usercontrols.Subpanels {

    public partial class CuboidZoneDetailsUC : UserControl {
        public CuboidZoneDetailsUC() {
            InitializeComponent();

            CellSetup.LicenceCheckLazy(false);

            Load();
        }

        private void Load() {

        }

        public void SetFrom(CuboidZone? c) {
            if (c != null) {
                tbDisplayName.Text = c.DisplayName.Text;
                tbId.Text = c.Id;
                tbCuboidZoneFrame.Text = c.CuboidZoneFrame.ToString();
                ucCuboidZoneAxis.SetFrom(c);
                Visibility = Visibility.Visible;
            } else {
                tbDisplayName.Text = "";
                tbId.Text = "";
                ucCuboidZoneAxis.SetFrom(null);
                Visibility = Visibility.Visible;
            }
        }

        public void SetEditable(bool editable) {
            tbDisplayName.IsEnabled = false;
            tbId.IsEnabled = false;
            tbDisplayName.IsEnabled = false;
            tbCuboidZoneFrame.IsEnabled = false;

            ucCuboidZoneAxis.SetEditable(editable);
        }

        public void SetTo(CuboidZone? c) {
            ucCuboidZoneAxis.SetTo(c);
        }
    }
}
