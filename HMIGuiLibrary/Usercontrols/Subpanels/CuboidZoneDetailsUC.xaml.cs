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
                tbDisplayName.TranslationKey = c.DisplayName.Key;
                tbId.Text = c.Id;
                tbCuboidZoneFrame.TranslationKey = c.CuboidZoneFrame.DisplayName.Key;
                ucCuboidZoneAxis.SetFrom(c);
                Visibility = Visibility.Visible;
                chkVisible.IsChecked = c.Visible;
            } else {
                tbDisplayName.TranslationKey = "";
                tbId.Text = "";
                tbCuboidZoneFrame.TranslationKey = "";
                ucCuboidZoneAxis.SetFrom(null);
                Visibility = Visibility.Visible;
                chkVisible.IsChecked = false;
            }
        }

        public void SetEditable(bool editable) {
            tbDisplayName.IsEnabled = false;
            tbId.IsEnabled = false;
            tbDisplayName.IsEnabled = false;
            tbCuboidZoneFrame.IsEnabled = false;

            chkVisible.IsEnabled = editable;
            ucCuboidZoneAxis.SetEditable(editable);
        }

        public void SetTo(CuboidZone? c) {
            ucCuboidZoneAxis.SetTo(c);
            if (c != null) c.Visible = chkVisible.IsChecked == true;
        }
    }
}
