using HMIGuiLibrary.Customcontrols;
using HMIGuiLibrary.Elements;
using HMIGuiLibrary.Themes;
using HMIUtilLibrary.Application;
using HMIUtilLibrary.Datatypes.Cell;
using HMIUtilLibrary.Datatypes.Enums;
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

                // destroy all old elements properly
                foreach (object? gc in gGrid.Children) {
                    if (gc != null && gc is TranslatedLabel lbl) {
                        lbl.Dispose();
                    }
                }

                gGrid.ColumnDefinitions.Clear();
                gGrid.RowDefinitions.Clear();
                gGrid.Children.Clear();

                // create the table
                // create the header column
                int columns = 1;
                gGrid.ColumnDefinitions.Add(new ColumnDefinition() { Width = new GridLength(1, GridUnitType.Auto) });

                // create the columns with role headers
                foreach (Role role in CellSetup.Roles) {
                    gGrid.ColumnDefinitions.Add(new ColumnDefinition() { Width = new GridLength(1, GridUnitType.Auto), MinWidth = 100 });
                    columns++;
                }
                gGrid.ColumnDefinitions.Add(new ColumnDefinition() { Width = new GridLength(1, GridUnitType.Star) });

                // create the rows with permission headers
                int rows = 1;
                gGrid.RowDefinitions.Add(new RowDefinition() { Height = new GridLength(1, GridUnitType.Auto) });
                foreach (EPermission permission in PermissionExtensions.AllPermissions()) {
                    gGrid.RowDefinitions.Add(new RowDefinition() { Height = new GridLength(1, GridUnitType.Auto) });
                    rows++;
                }

                // fill the permission header cell
                AddLabel("[$PERMISSIONS]", 0, 0, BrushHeading1, HorizontalAlignment.Left);

                // fill the permission headers
                for (int permission_index = 0; permission_index < PermissionExtensions.AllPermissions().Count; permission_index++) {
                    int row = permission_index + 1;
                    AddLabel(PermissionExtensions.AllPermissions()[permission_index].GetTranslationKey(), row, 0, BrushHeading2, HorizontalAlignment.Left);
                }

                // fill the role data
                for (int role_index = 0; role_index < CellSetup.Roles.Count; role_index++) {
                    int column = role_index + 1;
                    Role role = CellSetup.Roles[role_index];
                    // fill the role header
                    AddLabel(role.DisplayName.Key, 0, column, BrushHeading1, HorizontalAlignment.Center);

                    // fill the role permissions
                    for (int permission_index = 0; permission_index < PermissionExtensions.AllPermissions().Count; permission_index++) {
                        int row = permission_index + 1;
                        AddCheckBox(role, PermissionExtensions.AllPermissions()[permission_index], row, column);
                    }
                }
            }
        }

        private void AddLabel(string translation_key, int row, int column, Brush background, HorizontalAlignment horizontal_alignment) {
            System.Windows.Shapes.Rectangle rect = new System.Windows.Shapes.Rectangle();
            rect.Stroke = BrushLine;
            rect.Fill = background;
            AddToGrid(gGrid, rect, row, column);

            TranslatedLabel label = new TranslatedLabel();
            label.Style = StylingHelper.GetStyle("NormalLabel");
            label.TranslationKey = translation_key;
            label.Margin = new Thickness(2);
            label.HorizontalContentAlignment = horizontal_alignment!;
            AddToGrid(gGrid, label, row, column);
        }

        private void AddCheckBox(Role role, EPermission permission, int row, int column) {
            System.Windows.Shapes.Rectangle rect = new System.Windows.Shapes.Rectangle();
            rect.Stroke = BrushLine;
            AddToGrid(gGrid, rect, row, column);

            ThemedCheckBox checkbox = new ThemedCheckBox();
            checkbox.Style = StylingHelper.GetStyle("NormalCheckBoxTwoStatesVisual");
            checkbox.IsChecked = role.CheckGranted(permission);
            checkbox.Tag = role.Id + " " + permission.ToString();
            checkbox.Margin = new Thickness(2);
            checkbox.HorizontalAlignment = HorizontalAlignment.Center;
            checkbox.VerticalContentAlignment = VerticalAlignment.Center;
            checkbox.Checked += Permission_Changed;
            checkbox.Unchecked += Permission_Changed;
            AddToGrid(gGrid, checkbox, row, column);
        }

        private void AddToGrid(Grid grid, UIElement element, int row, int column) {
            gGrid.Children.Add(element);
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
