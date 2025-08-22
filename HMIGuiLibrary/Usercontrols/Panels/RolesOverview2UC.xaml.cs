using HMIGuiLibrary.Customcontrols;
using HMIGuiLibrary.Elements;
using HMIUtilLibrary.Application;
using HMIUtilLibrary.Datatypes.Cell;
using HMIUtilLibrary.Datatypes.Enums;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;

namespace HMIGuiLibrary.Usercontrols.Panels {

    public partial class RolesOverview2UC : UserControl {
        static Brush BrushLine;
        static Brush BrushHeading1;
        static Brush BrushHeading2;

        static RolesOverview2UC() {
            BrushLine = new SolidColorBrush(Colors.Black);
            BrushHeading1 = new SolidColorBrush(Colors.DarkGray);
            BrushHeading2 = new SolidColorBrush(Colors.LightGray);
        }

        public RolesOverview2UC() {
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
                int columns = 1;
                gGrid.ColumnDefinitions.Add(new ColumnDefinition() { Width = new GridLength(1, GridUnitType.Auto) });
                foreach (Role role in CellSetup.Roles) {
                    gGrid.ColumnDefinitions.Add(new ColumnDefinition() { Width = new GridLength(150, GridUnitType.Pixel) });
                    columns++;
                }
                gGrid.ColumnDefinitions.Add(new ColumnDefinition() { Width = new GridLength(1, GridUnitType.Star) });

                int rows = 1;
                gGrid.RowDefinitions.Add(new RowDefinition() { Height = new GridLength(1, GridUnitType.Auto) });
                foreach (EPermission permission in PermissionExtensions.AllPermissions()) {
                    gGrid.RowDefinitions.Add(new RowDefinition() { Height = new GridLength(1, GridUnitType.Auto) });
                    rows++;
                }

                AddLabel("[$PERMISSIONS]", 0, 0, BrushHeading1, HorizontalAlignment.Left);

                for (int permission_index = 0; permission_index < PermissionExtensions.AllPermissions().Count; permission_index++) {
                    int row = permission_index + 1;
                    AddLabel(PermissionExtensions.AllPermissions()[permission_index].GetTranslationKey(), row, 0, BrushHeading2, HorizontalAlignment.Left);
                }

                for (int role_index = 0; role_index < CellSetup.Roles.Count; role_index++) {
                    int column = role_index + 1;
                    Role role = CellSetup.Roles[role_index];
                    AddLabel(role.DisplayName.Key, 0, column, BrushHeading1, HorizontalAlignment.Center);

                    for (int permission_index = 0; permission_index < PermissionExtensions.AllPermissions().Count; permission_index++) {
                        int row = permission_index + 1;
                        EPermission permission = PermissionExtensions.AllPermissions()[permission_index];
                        AddCheckBox(role.CheckGranted(permission), row, column);
                    }
                }
            }
        }

        private void AddLabel(string translation_key, int row, int column, Brush background, HorizontalAlignment horizontal_alignment) {
            System.Windows.Shapes.Rectangle rect = new System.Windows.Shapes.Rectangle();
            rect.Stroke = BrushLine;
            rect.Fill = background;
            gGrid.Children.Add(rect);
            System.Windows.Controls.Grid.SetRow(rect, row);
            System.Windows.Controls.Grid.SetColumn(rect, column);

            TranslatedLabel label = new TranslatedLabel();
            label.TranslationKey = translation_key;
            label.Margin = new Thickness(2);
            label.HorizontalContentAlignment = horizontal_alignment!;
            gGrid.Children.Add(label);
            System.Windows.Controls.Grid.SetRow(label, row);
            System.Windows.Controls.Grid.SetColumn(label, column);
        }

        private void AddCheckBox(bool is_checked, int row, int column) {
            System.Windows.Shapes.Rectangle rect = new System.Windows.Shapes.Rectangle();
            rect.Stroke = BrushLine;
            gGrid.Children.Add(rect);
            System.Windows.Controls.Grid.SetRow(rect, row);
            System.Windows.Controls.Grid.SetColumn(rect, column);

            CheckBox checkbox_permission = new CheckBox();
            checkbox_permission.IsChecked = is_checked;
            checkbox_permission.Margin = new Thickness(2);
            checkbox_permission.HorizontalAlignment = HorizontalAlignment.Center;
            checkbox_permission.VerticalContentAlignment = VerticalAlignment.Center;
            checkbox_permission.Checked += Permission_Changed;
            checkbox_permission.Unchecked += Permission_Changed;
            gGrid.Children.Add(checkbox_permission);
            System.Windows.Controls.Grid.SetRow(checkbox_permission, row);
            System.Windows.Controls.Grid.SetColumn(checkbox_permission, column);
        }

        private void Permission_Changed(object sender, RoutedEventArgs e) {
            CellSetup.SaveAccessData();
        }

        private void OnUserRoleChanged(UserRoleChangedEventArgs e) {
            bool modify_roles_sllowed = e.NewRole != null && e.NewRole.CheckGranted(EPermission.ModifyRoles);
            foreach (object? gc in gGrid.Children) {
                if (gc is CheckBox chk) {
                    chk.IsEnabled = modify_roles_sllowed;
                }
            }
        }
    }
}
