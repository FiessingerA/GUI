using HMIGuiLibrary.Usercontrols.Subpanels;
using HMIGuiLibrary.Windows;
using HMIUtilLibrary.Application;
using HMIUtilLibrary.Datatypes.Cell;
using HMIUtilLibrary.Datatypes.Enums;
using System.ComponentModel;
using System.Windows;
using System.Windows.Controls;
using Translate = HMIUtilLibrary.Application.CellTranslation;

namespace HMIGuiLibrary.Usercontrols.Panels {

    public partial class GridLayerDetailsUC : UserControl {

        private GridLayer? GridLayer;

        public GridLayerDetailsUC() {
            InitializeComponent();

            CellSetup.LicenceCheckLazy(false);

            CellSetup.LanguageChangedEvent += LoadTranslation;
            CellSetup.UserRoleChangedEvent += ConfigureUserRole;
            CellSetup.CellGridStructureModified += CellGridStructureModified;

            LoadTranslation(null, EventArgs.Empty);
            ConfigureUserRole(null, new UserRoleChangedEventArgs(CellSetup.CurrentUserRole));
            Load();
        }

        private void Load() {

        }

        private void ConfigureUserRole(object? sender, UserRoleChangedEventArgs e) {
            btnSetAllGridCells.IsEnabled = e.NewRole != null && e.NewRole.CheckGranted(EPermission.ChangeGrids);
        }

        private void LoadTranslation(object? sender, EventArgs e) {
            btnSetAllGridCells.Content = Translate.ApplyCore("SET_ALL_GRID_LAYER_CELLS");
        }

        public void SetGridLayer(GridLayer? grid_layer) {
            if (CellSetup.LicenceCheckLazy(false)) {
                GridLayer = grid_layer;

                gGrid.ColumnDefinitions.Clear();
                gGrid.RowDefinitions.Clear();
                gGrid.Children.Clear();

                if (GridLayer != null) {
                    for (int y = 0; y < GridLayer.CellsY; y++) {
                        gGrid.ColumnDefinitions.Add(new ColumnDefinition() { Width = new GridLength(1, GridUnitType.Auto) });
                    }

                    for (int x = 0; x < GridLayer.CellsX; x++) {
                        gGrid.RowDefinitions.Add(new RowDefinition() { Height = new GridLength(1, GridUnitType.Auto) });
                    }

                    for (int y = 0; y < GridLayer.CellsY; y++) {
                        for (int x = 0; x < GridLayer.CellsX; x++) {
                            GridCellUC gcucCellState = new GridCellUC(GridLayer.Cells[GridCell.CreateId(GridLayer.Id, x, y)]);
                            gcucCellState.Margin = new Thickness(1);
                            gGrid.Children.Add(gcucCellState);
                            System.Windows.Controls.Grid.SetRow(gcucCellState, x);
                            System.Windows.Controls.Grid.SetColumn(gcucCellState, y);
                        }
                    }
                }
            }
        }

        private void CellGridStructureModified(object? sender, GridStructureModifiedEventArgs e) {
            if (GridLayer != null && e.ModifiedGrid.GridLayers.ContainsKey(GridLayer.Id)){
                SetGridLayer(e.ModifiedGrid.GridLayers[GridLayer.Id]);
            } else {
                SetGridLayer(null);
            }
        }

        private void OnLoaded(object sender, RoutedEventArgs e) {
            if (Window.GetWindow(this) != null) Window.GetWindow(this).Closing += OnClosing;
        }

        private void OnClosing(object? sender, CancelEventArgs e) {
            CellSetup.LanguageChangedEvent -= LoadTranslation;
            CellSetup.UserRoleChangedEvent -= ConfigureUserRole;
            CellSetup.CellGridStructureModified -= CellGridStructureModified;
        }

        private void btnSetAllGridCells_Click(object sender, RoutedEventArgs e) {
            if (GridLayer != null) {
                ChangeGridCellWindow cgc_w = new ChangeGridCellWindow(GridLayer);
                cgc_w.ShowDialog();
            }
        }
    }
}
