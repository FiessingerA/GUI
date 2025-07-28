using HMIUtilLibrary.Application;
using HMIUtilLibrary.Datatypes.Cell;
using System.Text.Json.Nodes;
using System.Windows;
using Translate = HMIUtilLibrary.Application.CellTranslation;

namespace HMIGuiLibrary.Windows {
    public partial class CreateRecipeWindow : Window {

        public Recipe? CreatedRecipe { get; private set; } = null;

        public CreateRecipeWindow() {
            InitializeComponent();
            cbSchema.ItemsSource = CellSetup.RecipeSchemas;
            cbSchema.SelectedIndex = 0;

            if (cbSchema.SelectedItem is RecipeSchema schema) {
                tbParameters.Text = schema.CreateParametersFromSchema()?.ToString();
            }

            LoadTranslation();
        }

        private void LoadTranslation() {
            Title = Translate.ApplyCore("CREATE_RECIPE");
            lblNameHeader.Content = Translate.ApplyCore("NAME") + ":";
            lblSchemaHeader.Content = Translate.ApplyCore("SCHEMA") + ":";
            lblParametersHeader.Content = Translate.ApplyCore("PARAMETERS") + ":";
            btnParametersReset.Content = Translate.ApplyCore("RESET");
            btnConfirm.Content = Translate.ApplyCore("CONFIRM");
            btnCancel.Content = Translate.ApplyCore("CANCEL");
        }

        private void btnCancel_Click(object sender, RoutedEventArgs e) {
            Close();
        }

        private void btnConfirm_Click(object sender, RoutedEventArgs e) {
            if (cbSchema.SelectedItem is RecipeSchema schema) {
                CreatedRecipe = new Recipe(tbName.Text, schema);

                try {
                    CreatedRecipe.Parameters = JsonNode.Parse(tbParameters.Text)?.Root!;
                } catch (System.Text.Json.JsonException ex) {
                    MessageBox.Show(Translate.ApplyCore("RECIPE_PARAMETER_ERROR") + ":\n" + ex.Message, Translate.ApplyCore("RECIPE_PARAMETER_ERROR_HEADER"), MessageBoxButton.OK, MessageBoxImage.Error);
                    return;
                }

                CellSetup.Recipes[schema.Id].Add(CreatedRecipe);
                CellSetup.SaveRecipes();
                MessageBox.Show(Translate.ApplyCore("RECIPE_ADDED_SUCCESS"), Translate.ApplyCore("RECIPE_ADDED_HEADER"), MessageBoxButton.OK, MessageBoxImage.Information);
                Close();
            }
        }

        private void btnParametersReset_Click(object sender, RoutedEventArgs e) {
            if (cbSchema.SelectedItem is RecipeSchema schema) {
                tbParameters.Text = schema.CreateParametersFromSchema()?.ToString();
            }
        }

        private void cbSchema_SelectionChanged(object sender, System.Windows.Controls.SelectionChangedEventArgs e) {
            if (cbSchema.SelectedItem is RecipeSchema schema) {
                tbParameters.Text = schema.CreateParametersFromSchema()?.ToString();
            }
        }
    }
}
