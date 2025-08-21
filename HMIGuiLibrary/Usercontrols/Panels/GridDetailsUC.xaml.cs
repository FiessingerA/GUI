using HMIGuiLibrary.Elements;
using HMIGuiLibrary.Windows;
using HMIUtilLibrary.Application;
using HMIUtilLibrary.Datatypes.Cell;
using HMIUtilLibrary.Datatypes.Enums;
using System.Windows;
using System.Windows.Controls;

namespace HMIGuiLibrary.Usercontrols.Panels {
    public partial class GridDetailsUC : UserControl {

        private HMIUtilLibrary.Datatypes.Cell.Grid? Grid;

        public GridDetailsUC() {
            InitializeComponent();
            Load();
        }

        private void Load() {
            WindowStateWatcher window_watcher = new WindowStateWatcher(this);
            window_watcher.SubscribeToCellUserRoleChangedEvent(OnUserRoleChanged);
            window_watcher.SubscribeToCellGridStructureModifiedEvent(OnGridStructureModified);
            window_watcher.RegisterListForShutdownClearing(cmbGridLayer);
        }

        private void OnUserRoleChanged(UserRoleChangedEventArgs e) {
            btnSetAllGridCells.IsEnabled = e.NewRole != null && e.NewRole.CheckGranted(EPermission.ChangeGrids);
        }

        public void SetGrid(HMIUtilLibrary.Datatypes.Cell.Grid? grid_) {
            if (CellSetup.LicenceCheckLazy(false)) {
                Grid = grid_;
                if (Grid != null) {
                    cmbGridLayer.ItemsSource = Grid.GridLayers;
                    cmbGridLayer.SelectedIndex = 0;
                } else {
                    cmbGridLayer.ItemsSource = null;
                    cmbGridLayer.SelectedIndex = -1;
                }
            }
        }

        private void OnGridStructureModified(GridStructureModifiedEventArgs e) {
            SetGrid(e.ModifiedGrid);
        }

        private void btnSetAllGridCells_Click(object sender, RoutedEventArgs e) {
            if (Grid != null) {
                ChangeGridCellWindow cgc_w = new ChangeGridCellWindow(Grid);
                cgc_w.ShowDialog();
            }
        }

        private void cmbGridLayer_SelectionChanged(object sender, SelectionChangedEventArgs e) {
            if (cmbGridLayer.SelectedItem is GridLayer grid_layer) {
                ucGridLayer.SetGridLayer(grid_layer);
            } else {
                ucGridLayer.SetGridLayer(null);
            }
        }
    }
}
