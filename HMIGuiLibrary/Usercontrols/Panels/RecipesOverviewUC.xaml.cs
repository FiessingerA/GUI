using HMIGuiLibrary.Windows;
using HMIUtilLibrary.Application;
using HMIUtilLibrary.Datatypes.Cell;
using HMIUtilLibrary.Datatypes.Enums;
using System.ComponentModel;
using System.Diagnostics;
using System.Windows;
using System.Windows.Controls;
using Translate = HMIUtilLibrary.Application.CellTranslation;

namespace HMIGuiLibrary.Usercontrols.Panels {

    public partial class RecipesOverviewUC : UserControl {
        public bool CreateAllowed { get; private set; } = false;
        public bool EditAllowed { get; private set; } = false;
        public bool DeleteAllowed { get; private set; } = false;

        public RecipesOverviewUC() {
            InitializeComponent();

            CellSetup.LicenceCheckLazy(false);

            ucDetails.SetEditable(false);
            btnCreate.IsEnabled = false;
            btnEdit.IsEnabled = false;
            btnDelete.IsEnabled = false;
            btnApply.IsEnabled = false;
            btnCancel.IsEnabled = false;

            CellSetup.LanguageChangedEvent += LoadTranslation;
            CellSetup.UserRoleChangedEvent += ConfigureUserRole;

            LoadTranslation(null, EventArgs.Empty);
            ConfigureUserRole(null, new UserRoleChangedEventArgs(CellSetup.CurrentUserRole));
            Load();
        }

        private void Load() {
            cbListRecipeSchemas.ItemsSource = CellSetup.RecipeSchemas;
            btnCreate.IsEnabled = CreateAllowed;
            btnEdit.IsEnabled = false;
            btnDelete.IsEnabled = false;
            btnApply.IsEnabled = false;
            btnCancel.IsEnabled = false;
            cbListRecipeSchemas.SelectedIndex = 0;
        }

        private void LoadTranslation(object? sender, EventArgs e) {
            btnCreate.Content = Translate.ApplyCore("CREATE");
            btnEdit.Content = Translate.ApplyCore("EDIT");
            btnDelete.Content = Translate.ApplyCore("DELETE");
            btnApply.Content = Translate.ApplyCore("APPLY");
            btnCancel.Content = Translate.ApplyCore("CANCEL");
        }

        private void ConfigureUserRole(object? sender, UserRoleChangedEventArgs e) {
            CreateAllowed = e.NewRole != null && e.NewRole.CheckGranted(EPermission.AddRecipes);
            EditAllowed = e.NewRole != null && e.NewRole.CheckGranted(EPermission.ModifyRecipes);
            DeleteAllowed = e.NewRole != null && e.NewRole.CheckGranted(EPermission.DeleteRecipes);
            btnCreate.IsEnabled = CreateAllowed;
            cbListRecipeSchemas.IsEnabled = true;
            cbListRecipes.IsEnabled = true;
            ucDetails.SetEditable(false);
            btnApply.IsEnabled = false;
            cbListRecipeSchemas.SelectedIndex = 0;
            cbListRecipes.SelectedIndex = 0;
        }

        private void OnLoaded(object sender, RoutedEventArgs e) {
            if (Window.GetWindow(this) != null) Window.GetWindow(this).Closing += OnClosing;
        }

        private void Create_Click(object sender, RoutedEventArgs e) {
            if (CellSetup.LicenceCheckLazy(true)) {
                CreateRecipeWindow cu_w = new CreateRecipeWindow();
                cu_w.ShowDialog();
                if (cu_w.CreatedRecipe != null){
                    cbListRecipeSchemas.SelectedItem = cu_w.CreatedRecipe.Schema;
                    cbListRecipes.SelectedItem = cu_w.CreatedRecipe;
                }
            }
        }

        private void Edit_Click(object sender, RoutedEventArgs e) {
            if (CellSetup.LicenceCheckLazy(true)) {
                if (cbListRecipes.SelectedItem != null) {
                    cbListRecipeSchemas.IsEnabled = false;
                    cbListRecipes.IsEnabled = false;
                    ucDetails.SetEditable(true);
                    btnCreate.IsEnabled = false;
                    btnEdit.IsEnabled = false;
                    btnDelete.IsEnabled = false;
                    btnApply.IsEnabled = true;
                    btnCancel.IsEnabled = true;
                }
            }
        }

        private void Apply_Click(object sender, RoutedEventArgs e) {
            if (cbListRecipes.SelectedItem is Recipe recipe) {
                if (!ucDetails.SetTo(recipe)) {
                    return;
                }
                ucDetails.SetFrom(recipe);
                CellSetup.SaveRecipes();

            }
            ucDetails.SetEditable(false);
            cbListRecipeSchemas.IsEnabled = true;
            cbListRecipes.IsEnabled = true;
            btnCreate.IsEnabled = CreateAllowed;
            btnEdit.IsEnabled = EditAllowed;
            btnDelete.IsEnabled = DeleteAllowed;
            btnApply.IsEnabled = false;
            btnCancel.IsEnabled = false;
        }

        private void Cancel_Click(object sender, RoutedEventArgs e) {
            cbListRecipeSchemas.IsEnabled = true;
            cbListRecipes.IsEnabled = true;
            ucDetails.SetEditable(false);
            if (cbListRecipes.SelectedItem is Recipe recipe) {
                ucDetails.SetFrom(recipe);
            }
            btnCreate.IsEnabled = CreateAllowed;
            btnEdit.IsEnabled = EditAllowed;
            btnDelete.IsEnabled = DeleteAllowed;
            btnApply.IsEnabled = false;
            btnCancel.IsEnabled = false;
        }

        private void ListRecipeSchemas_SelectionChanged(object sender, SelectionChangedEventArgs e) {
            if (cbListRecipeSchemas.SelectedItem is RecipeSchema schema) {
                cbListRecipes.ItemsSource = CellSetup.Recipes[schema.Id];
                cbListRecipes.SelectedIndex = 0;
            } else {
                cbListRecipes.ItemsSource = null;
            }
        }

        private void ListRecipes_SelectionChanged(object sender, SelectionChangedEventArgs e) {
            if (cbListRecipes.SelectedItem is Recipe recipe) {
                ucDetails.SetFrom(recipe);
                btnEdit.IsEnabled = EditAllowed;
                btnDelete.IsEnabled = DeleteAllowed;
            } else {
                ucDetails.SetFrom(null);
                btnCreate.IsEnabled = CreateAllowed;
                btnEdit.IsEnabled = false;
                btnDelete.IsEnabled = false;
                btnApply.IsEnabled = false;
                btnCancel.IsEnabled = false;
            }
        }

        private void Delete_Click(object sender, RoutedEventArgs e) {
            if (cbListRecipes.SelectedItem is Recipe recipe && CellSetup.LicenceCheckLazy(true)) {
                MessageBoxResult result = MessageBox.Show(Translate.ApplyCore("DELETE_RECIPE_CONFIRM_{recipe}", "{recipe}", recipe.Name.Text), Translate.ApplyCore("DELETE_RECIPE_HEADER"), MessageBoxButton.YesNo, MessageBoxImage.Question);
                if (result == MessageBoxResult.Yes) {
                    CellSetup.Recipes[recipe.Schema.Id].Remove(recipe);
                    CellSetup.SaveRecipes();
                    btnEdit.IsEnabled = false;
                    btnDelete.IsEnabled = false;
                    cbListRecipes.SelectedIndex = 0;
                }
            }
        }

        private void OnClosing(object? sender, CancelEventArgs e) {
            CellSetup.LanguageChangedEvent -= LoadTranslation;
            CellSetup.UserRoleChangedEvent -= ConfigureUserRole;
        }
    }
}
