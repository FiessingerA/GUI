using HMIGuiLibrary.Windows;
using HMIUtilLibrary.Application;
using HMIUtilLibrary.Datatypes.Cell;
using HMIUtilLibrary.Datatypes.Enums;
using System.ComponentModel;
using System.Windows;
using System.Windows.Controls;
using Translate = HMIUtilLibrary.Application.CellTranslation;

namespace HMIGuiLibrary.Usercontrols.Panels {
    public partial class GridDetailsUC : UserControl {

        private HMIUtilLibrary.Datatypes.Cell.Grid? Grid;

        public GridDetailsUC() {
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
            btnSetAllGridCells.Content = Translate.ApplyCore("SET_ALL_GRID_CELLS");

            if (Grid != null) {
                int selected = cmbGridLayer.SelectedIndex;
                cmbGridLayer.Items.Clear();
                for (int i = 0; i < Grid.GridLayers.Count; i++) {
                    cmbGridLayer.Items.Add(Grid.GridLayers[i]);
                }
                cmbGridLayer.SelectedIndex = selected;
            }
        }

        public void SetGrid(HMIUtilLibrary.Datatypes.Cell.Grid? grid_) {
            if (CellSetup.LicenceCheckLazy(false)) {
                Grid = grid_;

                cmbGridLayer.Items.Clear();
                if (Grid != null) {
                    for (int i = 0; i < Grid.GridLayers.Count; i++) {
                        cmbGridLayer.Items.Add(Grid.GridLayers[i]);
                    }
                    cmbGridLayer.SelectedIndex = 0;
                } else {
                    cmbGridLayer.SelectedIndex = -1;
                }
            }
        }

        private void CellGridStructureModified(object? sender, GridStructureModifiedEventArgs e) {
            SetGrid(e.ModifiedGrid);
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
            if (Grid != null) {
                ChangeGridCellWindow cgc_w = new ChangeGridCellWindow(Grid);
                cgc_w.ShowDialog();
            }
        }

        private void cmbGridLayer_SelectionChanged(object sender, SelectionChangedEventArgs e) {
            if (cmbGridLayer.SelectedItem != null && cmbGridLayer.SelectedItem is GridLayer) {
                ucGridLayer.SetGridLayer((GridLayer)cmbGridLayer.SelectedItem);
            } else {
                ucGridLayer.SetGridLayer(null);
            }
        }
    }
}
