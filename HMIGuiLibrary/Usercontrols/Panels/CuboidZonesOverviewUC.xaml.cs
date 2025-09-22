using HMIGuiLibrary.Elements;
using HMIUtilLibrary.Application;
using HMIUtilLibrary.Datatypes.Enums;
using System.Windows;
using System.Windows.Controls;
using CuboidZone = HMIUtilLibrary.Datatypes.Cell.CuboidZone;

namespace HMIGuiLibrary.Usercontrols.Panels {
    public partial class CuboidZonesOverviewUC : UserControl {

        public CuboidZonesOverviewUC() {
            InitializeComponent();
            Load();
        }


        private void Load() {
            WindowStateWatcher window_watcher = new WindowStateWatcher(this);
            window_watcher.SubscribeToCellUserRoleChangedEvent(OnUserRoleChanged);

            ucList.CallbackIsElementOfType = OnElementTypeCheck;
            ucList.CallbackSetDetailsEditable = OnSetDetailsEditable;
            ucList.CallbackSetElementFrom = OnSetElementFrom;
            ucList.CallbackSetElementTo = OnSetElementTo;


            ucList.ConfigureList<CuboidZone>(CellSetup.CuboidZones, true);
        }

        private void OnUserRoleChanged(UserRoleChangedEventArgs e) {
            ucList.EditAllowed = CellSetup.CheckGranted(e.NewRole, EPermission.ModifyCuboidZones);
            ucList.UserRoleChanged();
        }

        private bool OnElementTypeCheck(object? element) {
            return element is CuboidZone;
        }

        private void OnSetDetailsEditable(bool editable) {
            ucDetails.SetEditable(editable);
        }

        private void OnSetElementFrom(object? element) {
            if (element is CuboidZone cz) ucDetails.SetFrom(cz);
        }

        private void OnSetElementTo(object? element) {
            if (element is CuboidZone cz) {
                ucDetails.SetTo(cz);
                CellSetup.SaveCuboidZones();
            }
        }


        /*
        
       

        private void Visible_Changed(object sender, RoutedEventArgs e) {
            if (cbList.SelectedItem is CuboidZone cuboidzone) {
                cuboidzone.Visible = chkVisible.IsChecked == true;
            }
        }*/
    }
}
