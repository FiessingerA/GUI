using HMIGuiLibrary.Customcontrols;
using HMIGuiLibrary.Elements;
using HMIUtilLibrary.Datatypes.Cell;
using System.Windows;

namespace HMIGuiLibrary.Windows {
    public partial class ChangeGridCellWindow : TranslatedWindow {
        private IList<GridCell> cells = new List<GridCell>();

        private ChangeGridCellWindow() {
            InitializeComponent();

            WindowStateWatcher window_watcher = new WindowStateWatcher(this);
            window_watcher.LinkListToCollection(cmbNewCellState, GridCellState.GridCellStates.Values, false);
        }

        public ChangeGridCellWindow(GridCell cell_) : this() {
            lblGridName.TranslationKey = cell_.ParentGridLayer.ParentGrid.DisplayName.Key;
            lblGridLayer.TranslationKey = "[$LAYER] " + cell_.ParentGridLayer.Id;
            cells.Add(cell_);
            lblCellId.TranslationKey = "~" + cell_.Id;
            cmbNewCellState.SelectedItem = GridCellState.GridCellStates[cell_.CellState];
            tbNewCellContent.Text = cell_.CellContent;
            tbNewCellContent.IsEnabled = true;
        }

        public ChangeGridCellWindow(GridLayer grid_layer) : this() {
            lblGridName.TranslationKey = grid_layer.ParentGrid.DisplayName.Key;
            lblGridLayer.TranslationKey = "[$LAYER] " + grid_layer.Id;

            foreach (GridCell cell in grid_layer.Cells) {
                cells.Add(cell);
            }

            lblCellId.TranslationKey = "[$GRID_CELLS_MULTIPLE]";
            cmbNewCellState.SelectedIndex = -1;
            tbNewCellContent.Text = "";
            tbNewCellContent.IsEnabled = false;
        }

        public ChangeGridCellWindow(Grid grid) : this() {
            lblGridName.TranslationKey = grid.DisplayName.Key;
            lblGridLayer.TranslationKey = "[$GRID_LAYERS_MULTIPLE]";

            foreach (GridLayer layer in grid.GridLayers) {
                foreach (GridCell cell in layer.Cells) {
                    cells.Add(cell);
                }
            }
            lblCellId.TranslationKey = "[$GRID_CELLS_MULTIPLE]";
            cmbNewCellState.SelectedIndex = -1;
            tbNewCellContent.Text = "";
            tbNewCellContent.IsEnabled = false;
        }

        public ChangeGridCellWindow(IList<Grid> grids) : this() {
            lblGridName.TranslationKey = "[$GRIDS_MULTIPLE]";
            lblGridLayer.TranslationKey = "[$GRID_LAYERS_MULTIPLE]";

            foreach (Grid grid in grids) {
                foreach (GridLayer layer in grid.GridLayers) {
                    foreach (GridCell cell in layer.Cells) {
                        cells.Add(cell);
                    }
                }
            }
            lblCellId.TranslationKey = "[$GRID_CELLS_MULTIPLE]";
            cmbNewCellState.SelectedIndex = -1;
            tbNewCellContent.Text = "";
            tbNewCellContent.IsEnabled = false;
        }

        private void btnCancel_Click(object sender, RoutedEventArgs e) {
            Close();
        }

        private void btnApply_Click(object sender, RoutedEventArgs e) {
            foreach (GridCell gc in cells) {
                if (cmbNewCellState.SelectedItem is GridCellState cell_state) {
                    gc.CellState = cell_state.CellState;
                }

                if (chkClearContent.IsChecked == true) {
                    gc.CellContent = "";
                } else if (tbNewCellContent.IsEnabled) {
                    gc.CellContent = tbNewCellContent.Text;
                }
            }

            Close();
        }
    }
}
