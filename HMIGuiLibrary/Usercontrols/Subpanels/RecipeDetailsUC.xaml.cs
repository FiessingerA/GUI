using HMIGuiLibrary.Elements;
using HMIUtilLibrary.Application;
using HMIUtilLibrary.Datatypes.Cell;
using System.Text.Json.Nodes;
using System.Windows;
using System.Windows.Controls;
using Translate = HMIUtilLibrary.Application.CellTranslation;

namespace HMIGuiLibrary.Usercontrols.Subpanels {

    public partial class RecipeDetailsUC : UserControl {

        public RecipeDetailsUC() {
            InitializeComponent();

            CellSetup.LicenceCheckLazy(false);

            Load();
        }

        private void Load() {
            WindowStateWatcher window_watcher = new WindowStateWatcher(this);
            window_watcher.LinkListToCollection(cbSchema, CellSetup.RecipeSchemas, false);
        }

        public void SetFrom(Recipe? r) {
            if (r != null) {
                tbName.Text = r.Name.Text;
                cbSchema.SelectedItem = r.Schema;
                tbParameters.Text = r.Parameters.ToString();
                Visibility = Visibility.Visible;
            } else {
                tbName.Text = "";
                cbSchema.SelectedIndex = -1;
                tbParameters.Text = "";
                Visibility = Visibility.Hidden;
            }
        }

        public void SetEditable(bool editable) {
            tbName.IsEnabled = editable;
            cbSchema.IsEnabled = false;
            tbParameters.IsReadOnly = !editable;
            btnParametersReset.IsEnabled = editable;
        }

        public bool SetTo(Recipe? r) {
            if (r != null) {
                r.Name.Text = tbName.Text;
                try {
                    r.Parameters = JsonNode.Parse(tbParameters.Text)?.Root!;
                    return true;
                } catch (System.Text.Json.JsonException e) {
                    MessageBox.Show(Translate.Instance.Apply("[$RECIPE_PARAMETER_ERROR]") + ":\n" + e.Message, Translate.Instance.Apply("[$RECIPE_PARAMETER_ERROR_HEADER]"), MessageBoxButton.OK, MessageBoxImage.Error);
                    return false;
                }
            } else {
                return true;
            }
        }

        private void btnParametersReset_Click(object sender, RoutedEventArgs e) {
            if (cbSchema.SelectedItem is RecipeSchema schema) {
                tbParameters.Text = schema.CreateParametersFromSchema()?.ToString();
            }
        }

        private void cbSchema_SelectionChanged(object sender, SelectionChangedEventArgs e) {
            if (cbSchema.SelectedItem is RecipeSchema schema) {
                tbParameters.Text = schema.CreateParametersFromSchema()?.ToString();
            }
        }
    }
}
