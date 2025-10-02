using HMIGuiLibrary.Customcontrols;
using HMIGuiLibrary.Elements;
using HMIGuiLibrary.Themes;
using HMIUtilLibrary.Application;
using HMIUtilLibrary.Datatypes.Cell;
using HMIUtilLibrary.Datatypes.Enums;
using System.Data;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using Grid = System.Windows.Controls.Grid;

namespace HMIGuiLibrary.Usercontrols.Panels {

    public partial class RolesOverviewUC : UserControl {
        static Brush BrushLine;
        static Brush BrushHeading1;
        static Brush BrushHeading2;

        static RolesOverviewUC() {
            BrushLine = new SolidColorBrush(Colors.Black);
            BrushHeading1 = new SolidColorBrush(Colors.DarkGray);
            BrushHeading2 = new SolidColorBrush(Colors.LightGray);
        }

        public RolesOverviewUC() {
            InitializeComponent();
            Load();
        }

        private void Load() {
            WindowStateWatcher window_watcher = new WindowStateWatcher(this);
            window_watcher.SubscribeToCellUserRoleChangedEvent(OnUserRoleChanged);

            SetRoles();
        }

        public void SetRoles() {
            if (CellSetup.LicenceCheckLazy(false)) {




                //Header Grid
                //Delete Grid Cells
                DeleteGrid(HeaderGrid);

                //Create Colums
                CreateColumns(HeaderGrid);

                // create the rows with permission headers
                int rows_header = 1;
                HeaderGrid.RowDefinitions.Add(new RowDefinition() { Height = new GridLength(1, GridUnitType.Auto) });
                foreach (EPermission permission in PermissionExtensions.AllPermissions()) {
                    HeaderGrid.RowDefinitions.Add(new RowDefinition() { Height = new GridLength(1, GridUnitType.Auto) });
                    rows_header++;
                }

                // fill the permission header cell
                AddLabel(HeaderGrid, "[$PERMISSIONS]", 0, 0, BrushHeading1, HorizontalAlignment.Left);

                //Fill Header with Rolls:
                for (int role_index = 0; role_index < CellSetup.Roles.Count; role_index++) {
                    int column = role_index + 1;
                    Role role = CellSetup.Roles[role_index];
                    // fill the role header
                    AddLabel(HeaderGrid, role.DisplayName.Key, 0, column, BrushHeading1, HorizontalAlignment.Center);
                }


                //Data Grid
                // destroy all old elements properly
                DeleteGrid(gGrid);

                //Create Colums
                CreateColumns(HeaderGrid);

                // create the rows with permission headers
                int rows = 1;
                gGrid.RowDefinitions.Add(new RowDefinition() { Height = new GridLength(1, GridUnitType.Auto) });
                foreach (EPermission permission in PermissionExtensions.AllPermissions()) {
                    gGrid.RowDefinitions.Add(new RowDefinition() { Height = new GridLength(1, GridUnitType.Auto) });
                    rows++;
                }

                // fill the permission header cell
                AddLabel(gGrid, "[$PERMISSIONS]", 0, 0, BrushHeading1, HorizontalAlignment.Left);

                // fill the permission headers
                for (int permission_index = 0; permission_index < PermissionExtensions.AllPermissions().Count; permission_index++) {
                    int row = permission_index + 1;
                    AddLabel(gGrid, PermissionExtensions.AllPermissions()[permission_index].GetTranslationKey(), row, 0, BrushHeading2, HorizontalAlignment.Left);
                }

                // fill the role data
                for (int role_index = 0; role_index < CellSetup.Roles.Count; role_index++) {
                    int column = role_index + 1;
                    Role role = CellSetup.Roles[role_index];
                    // fill the role header
                    AddLabel(gGrid,role.DisplayName.Key, 0, column, BrushHeading1, HorizontalAlignment.Center);

                    // fill the role permissions
                    for (int permission_index = 0; permission_index < PermissionExtensions.AllPermissions().Count; permission_index++) {
                        int row = permission_index + 1;
                        AddCheckBox(gGrid,role, PermissionExtensions.AllPermissions()[permission_index], row, column);
                    }
                }
            }
        }

        private void DeleteGrid(Grid grid_to_delet) {
            foreach (object? gc in grid_to_delet.Children) {
                if (gc != null && gc is TranslatedLabel lbl) {
                    lbl.Dispose();
                }
            }
            grid_to_delet.ColumnDefinitions.Clear();
            grid_to_delet.RowDefinitions.Clear();
            grid_to_delet.Children.Clear();

        }

        private void CreateColumns(Grid grid_column_creation) {
            int number_of_columns = 1;
            grid_column_creation.ColumnDefinitions.Add(new ColumnDefinition() { Width = new GridLength(1, GridUnitType.Auto) });
            foreach (Role role in CellSetup.Roles) {
                grid_column_creation.ColumnDefinitions.Add(new ColumnDefinition() { Width = new GridLength(1, GridUnitType.Auto), MinWidth = 100 });
                number_of_columns++;
            }
            grid_column_creation.ColumnDefinitions.Add(new ColumnDefinition() { Width = new GridLength(1, GridUnitType.Star) });
        }



        private void AddLabel(Grid grid,string translation_key, int row, int column, Brush background, HorizontalAlignment horizontal_alignment) {
            System.Windows.Shapes.Rectangle rect = new System.Windows.Shapes.Rectangle();
            rect.Stroke = BrushLine;
            rect.Fill = background;
            AddToGrid(grid, rect, row, column);

            TranslatedLabel label = new TranslatedLabel();
            label.Style = StylingHelper.GetStyle("NormalLabel");
            label.TranslationKey = translation_key;
            label.Margin = new Thickness(2);
            label.HorizontalContentAlignment = horizontal_alignment!;
            AddToGrid(grid, label, row, column);
        }

        private void AddCheckBox(Grid grid,Role role, EPermission permission, int row, int column) {
            System.Windows.Shapes.Rectangle rect = new System.Windows.Shapes.Rectangle();
            rect.Stroke = BrushLine;
            AddToGrid(grid, rect, row, column);

            ThemedCheckBox checkbox = new ThemedCheckBox();
            checkbox.Style = StylingHelper.GetStyle("NormalCheckBoxTwoStatesVisual");
            checkbox.IsChecked = role.CheckGranted(permission);
            checkbox.Tag = role.Id + " " + permission.ToString();
            checkbox.Margin = new Thickness(2);
            checkbox.HorizontalAlignment = HorizontalAlignment.Center;
            checkbox.VerticalContentAlignment = VerticalAlignment.Center;
            checkbox.Checked += Permission_Changed;
            checkbox.Unchecked += Permission_Changed;
            AddToGrid(grid, checkbox, row, column);
        }

        private void AddToGrid(Grid grid, UIElement element, int row, int column) {
            grid.Children.Add(element);
            Grid.SetRow(element, row);
            Grid.SetColumn(element, column);
        }

        private void Permission_Changed(object sender, RoutedEventArgs e) {
            if (sender is CheckBox checkbox) {
                if (checkbox.Tag is string s) {
                    string[] parts = s.Split(' ');
                    if (parts.Length == 2) {
                        Role role = CellSetup.GetRole(parts[0]);
                        if (Enum.TryParse(parts[1], out EPermission permission)) {
                            role.SetPermission(permission, checkbox.IsChecked == true);
                            CellSetup.SaveAccessData();
                        }
                    }
                }
            }
        }

        private void OnUserRoleChanged(UserRoleChangedEventArgs e) {
            bool modify_roles_sllowed = CellSetup.CheckGranted(e.NewRole, EPermission.ModifyRoles);
            foreach (object? gc in gGrid.Children) {
                if (gc is CheckBox chk) {
                    chk.IsEnabled = modify_roles_sllowed;
                }
            }
        }
    }
}
