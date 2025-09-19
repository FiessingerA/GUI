using HMIGuiLibrary.Elements;
using HMIGuiLibrary.Usercontrols.Subpanels;
using HMIGuiLibrary.Windows;
using HMIUtilLibrary.Application;
using HMIUtilLibrary.Datatypes.Cell;
using HMIUtilLibrary.Datatypes.Enums;
using System.Windows;
using System.Windows.Controls;
using Translate = HMIUtilLibrary.Application.CellTranslation;

namespace HMIGuiLibrary.Usercontrols.Panels {

    public partial class RecipesOverviewUC : UserControl {

        public RecipesOverviewUC() {
            InitializeComponent();
            Load();
        }

        private void Load() {
            WindowStateWatcher window_watcher = new WindowStateWatcher(this);
            window_watcher.SubscribeToCellUserRoleChangedEvent(OnUserRoleChanged);
            window_watcher.LinkListToCollection(cbListRecipeSchemas, CellSetup.RecipeSchemas, true);

            ucListRecipes.CallbackIsElementOfType = OnElementTypeCheck;
            ucListRecipes.CallbackSetDetailsEditable = OnSetDetailsEditable;
            ucListRecipes.CallbackSetElementFrom = OnSetElementFrom;
            ucListRecipes.CallbackSetElementTo = OnSetElementTo;
            ucListRecipes.CallbackRequestDeleteElement = OnRequestDeleteElement;
            ucListRecipes.CallbackRequestNewElement = OnRequestNewElement;

            ucDetails.SetEditable(false);
            cbListRecipeSchemas.SelectedIndex = -1;
            ucListRecipes.SelectedIndex = -1;
        }

        private void OnUserRoleChanged(UserRoleChangedEventArgs e) {
            ucListRecipes.CreateAllowed = CellSetup.CheckGranted(e.NewRole, EPermission.AddRecipes);
            ucListRecipes.EditAllowed = CellSetup.CheckGranted(e.NewRole, EPermission.ModifyRecipes);
            ucListRecipes.DeleteAllowed = CellSetup.CheckGranted(e.NewRole, EPermission.DeleteRecipes);
            ucListRecipes.UserRoleChanged();
            cbListRecipeSchemas.IsEnabled = true;
            cbListRecipeSchemas.SelectedIndex = 0;
            ucListRecipes.SelectedIndex = 0;
        }

        private bool OnElementTypeCheck(object? element) {
            return element is Recipe;
        }

        private void OnSetDetailsEditable(bool editable) {
            cbListRecipeSchemas.IsEnabled = !editable;
            ucDetails.SetEditable(editable);
        }

        private void OnSetElementFrom(object? element) {
            if (element is Recipe r) ucDetails.SetFrom(r);
        }

        private void OnSetElementTo(object? element) {
            if (element is Recipe r) {
                ucDetails.SetTo(r);
                CellSetup.SaveRecipes();
            }
        }
        private void OnRequestNewElement() {
            if (CellSetup.LicenceCheckLazy(true)) {
                CreateRecipeWindow cu_w = new CreateRecipeWindow();
                cu_w.ShowDialog();
                if (cu_w.CreatedRecipe != null) {
                    cbListRecipeSchemas.SelectedItem = cu_w.CreatedRecipe.Schema;
                    ucListRecipes.SelectedItem = cu_w.CreatedRecipe;
                }
            }
        }

        private bool OnRequestDeleteElement(object element) {
            if (element is Recipe recipe && CellSetup.LicenceCheckLazy(true)) {
                MessageBoxResult result = MessageBox.Show(Translate.Instance.Apply("[$DELETE_RECIPE_CONFIRM_{recipe}]", "{recipe}", recipe.Name.Text), Translate.Instance.Apply("[$DELETE_RECIPE_HEADER]"), MessageBoxButton.YesNo, MessageBoxImage.Question);
                if (result == MessageBoxResult.Yes) {
                    CellSetup.Recipes[recipe.Schema.Id].Remove(recipe);
                    CellSetup.SaveRecipes();
                    return true;
                } else {
                    return false;
                }
            } else {
                return false;
            }
        }

        private void ListRecipeSchemas_SelectionChanged(object sender, SelectionChangedEventArgs e) {
            if (cbListRecipeSchemas.SelectedItem is RecipeSchema schema) {
                ucListRecipes.ConfigureList<Recipe>(CellSetup.Recipes[schema.Id], false);
            } else {
                ucListRecipes.ConfigureList<Recipe>(null, false);
            }
        }
    }
}
