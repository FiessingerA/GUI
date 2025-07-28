using HMIUtilLibrary.Application;
using HMIUtilLibrary.Datatypes.Cell;
using System.ComponentModel;
using System.Text.Json.Nodes;
using System.Windows;
using System.Windows.Controls;
using Translate = HMIUtilLibrary.Application.CellTranslation;

namespace HMIGuiLibrary.Usercontrols.Subpanels {

    public partial class RecipeDetailsUC : UserControl {

        public RecipeDetailsUC() {
            InitializeComponent();

            CellSetup.LicenceCheckLazy(false);

            CellSetup.LanguageChangedEvent += LoadTranslation;

            LoadTranslation(null, EventArgs.Empty);
            Load();
        }

        private void Load() {
            cbSchema.ItemsSource = CellSetup.RecipeSchemas;
        }

        private void LoadTranslation(object? sender, EventArgs e) {
            lblNameHeader.Content = Translate.ApplyCore("NAME") + ":";
            lblSchemaHeader.Content = Translate.ApplyCore("SCHEMA") + ":";
            lblParametersHeader.Content = Translate.ApplyCore("PARAMETERS") + ":";
            btnParametersReset.Content = Translate.ApplyCore("RESET");
        }

        private void OnLoaded(object sender, RoutedEventArgs e) {
            if (Window.GetWindow(this) != null) Window.GetWindow(this).Closing += OnClosing;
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
                    MessageBox.Show(Translate.ApplyCore("RECIPE_PARAMETER_ERROR") + ":\n" + e.Message, Translate.ApplyCore("RECIPE_PARAMETER_ERROR_HEADER"), MessageBoxButton.OK, MessageBoxImage.Error);
                    return false;
                }
            } else {
                return true;
            }
        }

        private void OnClosing(object? sender, CancelEventArgs e) {
            CellSetup.LanguageChangedEvent -= LoadTranslation;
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
