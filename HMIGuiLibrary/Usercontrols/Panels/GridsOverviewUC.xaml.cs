using HMIGuiLibrary.Elements;
using HMIGuiLibrary.Windows;
using HMIUtilLibrary.Application;
using HMIUtilLibrary.Datatypes.Enums;
using System.Windows;
using System.Windows.Controls;

namespace HMIGuiLibrary.Usercontrols.Panels {
    public partial class GridsOverviewUC : UserControl {

        public GridsOverviewUC() {
            InitializeComponent();
            Load();
        }

        private void Load() {
            WindowStateWatcher window_watcher = new WindowStateWatcher(this);
            window_watcher.SubscribeToCellUserRoleChangedEvent(OnUserRoleChanged);
            window_watcher.SubscribeToCellGridStructureModifiedEvent(OnGridStructureModified);
            window_watcher.LinkListToCollection(cmbGrids, CellSetup.Grids, true);
            cmbGrids.SelectedIndex = 0;
        }

        private void OnUserRoleChanged(UserRoleChangedEventArgs e) {
            btnSetAllGridCells.IsEnabled = e.NewRole != null && e.NewRole.CheckGranted(EPermission.ChangeGrids);
        }

        private void OnGridStructureModified(GridStructureModifiedEventArgs e) {
            if (cmbGrids.SelectedItem is HMIUtilLibrary.Datatypes.Cell.Grid grid) {
                ucGrid.SetGrid(grid);
            } else {
                ucGrid.SetGrid(null);
            }
        }

        private void btnSetAllGridCells_Click(object sender, RoutedEventArgs e) {
            ChangeGridCellWindow cgc_w = new ChangeGridCellWindow(CellSetup.Grids);
            cgc_w.ShowDialog();
        }

        private void cmbGrid_SelectionChanged(object sender, SelectionChangedEventArgs e) {
            if (cmbGrids.SelectedItem != null && cmbGrids.SelectedItem is HMIUtilLibrary.Datatypes.Cell.Grid) {
                ucGrid.SetGrid((HMIUtilLibrary.Datatypes.Cell.Grid)cmbGrids.SelectedItem);
            } else {
                ucGrid.SetGrid(null);
            }
        }
    }
}
