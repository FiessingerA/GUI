using HMIGuiLibrary.Windows;
using HMIUtilLibrary.Application;
using HMIUtilLibrary.Datatypes.Enums;
using System.ComponentModel;
using System.Windows;
using System.Windows.Controls;
using Translate = HMIUtilLibrary.Application.CellTranslation;

namespace HMIGuiLibrary.Usercontrols.Panels {
    public partial class GridsOverviewUC : UserControl {

        public GridsOverviewUC() {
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
            if (CellSetup.LicenceCheckLazy(false)) {
                cmbGrids.ItemsSource = CellSetup.Grids;
                cmbGrids.SelectedIndex = 0;
            }
        }

        private void ConfigureUserRole(object? sender, UserRoleChangedEventArgs e) {
            btnSetAllGridCells.IsEnabled = e.NewRole != null && e.NewRole.CheckGranted(EPermission.ChangeGrids);
        }

        private void LoadTranslation(object? sender, EventArgs e) {
            btnSetAllGridCells.Content = Translate.ApplyCore("SET_ALL_GRIDS_CELLS");
        }

        private void CellGridStructureModified(object? sender, GridStructureModifiedEventArgs e) {
            if (cmbGrids.SelectedItem != null && cmbGrids.SelectedItem is HMIUtilLibrary.Datatypes.Cell.Grid) {
                ucGrid.SetGrid((HMIUtilLibrary.Datatypes.Cell.Grid)cmbGrids.SelectedItem);
            } else {
                ucGrid.SetGrid(null);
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
