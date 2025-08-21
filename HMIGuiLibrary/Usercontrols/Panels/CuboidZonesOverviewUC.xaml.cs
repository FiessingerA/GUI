using HMIGuiLibrary.Elements;
using HMIUtilLibrary.Application;
using HMIUtilLibrary.Datatypes.Enums;
using System.Windows;
using System.Windows.Controls;
using CuboidZone = HMIUtilLibrary.Datatypes.Cell.CuboidZone;

namespace HMIGuiLibrary.Usercontrols.Panels {
    public partial class CuboidZonesOverviewUC : UserControl {

        public bool EditAllowed { get; private set; } = false;

        public CuboidZonesOverviewUC() {
            InitializeComponent();
            Load();
        }

        private void Load() {
            WindowStateWatcher window_watcher = new WindowStateWatcher(this);
            window_watcher.SubscribeToCellUserRoleChangedEvent(OnUserRoleChanged);
            window_watcher.LinkListToCollection(cbList, CellSetup.CuboidZones, true);

            ucDetails.SetEditable(false);
            ucDetails.SetFrom(null);
            btnEdit.IsEnabled = false;
            btnApply.IsEnabled = false;
            btnCancel.IsEnabled = false;
            chkVisible.IsEnabled = false;
            cbList.SelectedIndex = -1;
        }

        private void OnUserRoleChanged(UserRoleChangedEventArgs e) {
            EditAllowed = e.NewRole != null && e.NewRole.CheckGranted(EPermission.ModifyCuboidZones);
            cbList.IsEnabled = true;
            ucDetails.SetEditable(false);
            btnApply.IsEnabled = false;
            cbList.SelectedIndex = 0;
        }

        private void Edit_Click(object sender, RoutedEventArgs e) {
            if (cbList.SelectedItem != null) {
                cbList.IsEnabled = false;
                ucDetails.SetEditable(true);
                if (cbList.SelectedItem is CuboidZone cuboidzone) {
                    ucDetails.SetFrom(cuboidzone);
                }
                btnEdit.IsEnabled = false;
                btnApply.IsEnabled = true;
                btnCancel.IsEnabled = true;
            }
        }

        private void Apply_Click(object sender, RoutedEventArgs e) {
            cbList.IsEnabled = true;
            ucDetails.SetEditable(false);
            if (cbList.SelectedItem is CuboidZone cuboidzone) {
                ucDetails.SetTo(cuboidzone);
                ucDetails.SetFrom(cuboidzone);
                CellSetup.SaveCuboidZones();
            }
            btnEdit.IsEnabled = true;
            btnApply.IsEnabled = false;
            btnCancel.IsEnabled = false;
        }

        private void Cancel_Click(object sender, RoutedEventArgs e) {
            cbList.IsEnabled = true;
            ucDetails.SetEditable(false);
            if (cbList.SelectedItem is CuboidZone cuboidzone) {
                ucDetails.SetFrom(cuboidzone);
            }
            btnEdit.IsEnabled = true;
            btnApply.IsEnabled = false;
            btnCancel.IsEnabled = false;
        }

        private void List_SelectionChanged(object sender, SelectionChangedEventArgs e) {
            if (cbList.SelectedItem is CuboidZone cuboidzone) {
                ucDetails.SetFrom(cuboidzone);
                chkVisible.IsChecked = cuboidzone.Visible;
                btnEdit.IsEnabled = EditAllowed;
                chkVisible.IsEnabled = true;
            } else {
                ucDetails.SetFrom(null);
                btnEdit.IsEnabled = false;
                btnApply.IsEnabled = false;
                btnCancel.IsEnabled = false;
                chkVisible.IsEnabled = false;
            }
        }

        private void Visible_Changed(object sender, RoutedEventArgs e) {
            if (cbList.SelectedItem is CuboidZone cuboidzone) {
                cuboidzone.Visible = chkVisible.IsChecked == true;
            }
        }
    }
}
