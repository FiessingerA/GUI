using HMIGuiLibrary.Customcontrols;
using HMIGuiLibrary.Elements;
using HMIUtilLibrary.Datatypes.Cell;
using HMIUtilLibrary.Datatypes.Enums;
using System.Windows;
using System.Windows.Controls;
using Translate = HMIUtilLibrary.Application.CellTranslation;

namespace HMIGuiLibrary.Windows {
    public partial class ChangeGridCellWindow : TranslatedWindow {
        private IList<GridCell> cells = new List<GridCell>();
        private IDictionary<string, EGridCellState> str_to_enum = new Dictionary<string, EGridCellState>();
        private IDictionary<EGridCellState, string> enum_to_str = new Dictionary<EGridCellState, string>();

        private ChangeGridCellWindow() {
            InitializeComponent();

            WindowStateWatcher window_watcher = new WindowStateWatcher(this);
            window_watcher.SubscribeToCellLanguageChangedEvent(OnLanguageChanged);
        }

        public ChangeGridCellWindow(GridCell cell_) : this() {
            lblGridName.Content = cell_.ParentGridLayer.ParentGrid.DisplayName.Text;
            lblGridLayer.Content = Translate.Instance.Apply("[$LAYER]") + " " + cell_.ParentGridLayer.Id;
            cells.Add(cell_);
            lblCellId.Content = cell_.Id;
            cmbNewCellState.SelectedItem = Translate.Instance.Apply("[$" + cell_.CellState.GetTranslationKey() + "]");
            tbNewCellContent.Text = cell_.CellContent;
            tbNewCellContent.IsEnabled = true;
        }

        public ChangeGridCellWindow(GridLayer grid_layer) : this() {
            lblGridName.Content = grid_layer.ParentGrid.DisplayName.Text;
            lblGridLayer.Content = Translate.Instance.Apply("[$LAYER]") + " " + grid_layer.Id;

            foreach (GridCell cell in grid_layer.Cells) {
                cells.Add(cell);
            }

            lblCellId.Content = Translate.Instance.Apply("[$GRID_CELLS_MULTIPLE]");
            cmbNewCellState.SelectedIndex = -1;
            tbNewCellContent.Text = "";
            tbNewCellContent.IsEnabled = false;
        }

        public ChangeGridCellWindow(HMIUtilLibrary.Datatypes.Cell.Grid grid) : this() {
            lblGridName.Content = grid.DisplayName.Text;
            lblGridLayer.Content = Translate.Instance.Apply("[$GRID_LAYERS_MULTIPLE]");

            foreach (GridLayer layer in grid.GridLayers) {
                foreach (GridCell cell in layer.Cells) {
                    cells.Add(cell);
                }
            }
            lblCellId.Content = Translate.Instance.Apply("[$GRID_CELLS_MULTIPLE]");
            cmbNewCellState.SelectedIndex = -1;
            tbNewCellContent.Text = "";
            tbNewCellContent.IsEnabled = false;
        }

        public ChangeGridCellWindow(IList<HMIUtilLibrary.Datatypes.Cell.Grid> grids) : this() {
            lblGridName.Content = Translate.Instance.Apply("[$GRIDS_MULTIPLE]");
            lblGridLayer.Content = Translate.Instance.Apply("[$GRID_LAYERS_MULTIPLE]");

            foreach (HMIUtilLibrary.Datatypes.Cell.Grid grid in grids) {
                foreach (GridLayer layer in grid.GridLayers) {
                    foreach (GridCell cell in layer.Cells) {
                        cells.Add(cell);
                    }
                }
            }
            lblCellId.Content = Translate.Instance.Apply("[$GRID_CELLS_MULTIPLE]");
            cmbNewCellState.SelectedIndex = -1;
            tbNewCellContent.Text = "";
            tbNewCellContent.IsEnabled = false;
        }

        private void AddKey(ComboBox combo, EGridCellState key, string value) {
            combo.Items.Add(value);
            enum_to_str.Add(key, value);
            str_to_enum.Add(value, key);
        }

        private void OnLanguageChanged() {
            cmbNewCellState.Items.Clear();
            str_to_enum.Clear();
            enum_to_str.Clear();
            AddKey(cmbNewCellState, EGridCellState.Empty, Translate.Instance.Apply("[$" + EGridCellState.Empty.GetTranslationKey() + "]"));
            AddKey(cmbNewCellState, EGridCellState.Raw, Translate.Instance.Apply("[$" + EGridCellState.Raw.GetTranslationKey() + "]"));
            AddKey(cmbNewCellState, EGridCellState.Processed, Translate.Instance.Apply("[$" + EGridCellState.Processed.GetTranslationKey() + "]"));
            AddKey(cmbNewCellState, EGridCellState.Good, Translate.Instance.Apply("[$" + EGridCellState.Good.GetTranslationKey() + "]"));
            AddKey(cmbNewCellState, EGridCellState.Bad, Translate.Instance.Apply("[$" + EGridCellState.Bad.GetTranslationKey() + "]"));
            AddKey(cmbNewCellState, EGridCellState.Deactivated, Translate.Instance.Apply("[$" + EGridCellState.Deactivated.GetTranslationKey() + "]"));
            AddKey(cmbNewCellState, EGridCellState.Custom, Translate.Instance.Apply("[$" + EGridCellState.Custom.GetTranslationKey() + "]"));
        }

        private void btnCancel_Click(object sender, RoutedEventArgs e) {
            Close();
        }

        private void btnApply_Click(object sender, RoutedEventArgs e) {
            foreach (GridCell gc in cells) {
                if (cmbNewCellState.SelectedItem is string str) {
                    gc.CellState = str_to_enum[str];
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
