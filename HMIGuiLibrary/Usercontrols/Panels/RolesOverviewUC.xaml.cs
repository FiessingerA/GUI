using HMIGuiLibrary.Customcontrols;
using HMIGuiLibrary.Elements;
using HMIGuiLibrary.Themes;
using HMIUtilLibrary.Application;
using HMIUtilLibrary.Datatypes.Cell;
using HMIUtilLibrary.Datatypes.Enums;
using System.Windows;
using System.Windows.Controls;
using Grid = System.Windows.Controls.Grid;

namespace HMIGuiLibrary.Usercontrols.Panels {

    public partial class RolesOverviewUC : UserControl {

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

                DeleteGrid(gHeaderGrid);
                DeleteGrid(gEntryGrid);

                // create columns for permission names with SharedSizeGroup A
                gHeaderGrid.ColumnDefinitions.Add(new ColumnDefinition { Width = GridLength.Auto, SharedSizeGroup = "A" });
                gEntryGrid.ColumnDefinitions.Add(new ColumnDefinition { Width = GridLength.Auto, SharedSizeGroup = "A" });

                // create columns for role permissions with SharedSizeGroup B
                for (int i = 0; i < CellSetup.Roles.Count; i++) {
                    gHeaderGrid.ColumnDefinitions.Add(new ColumnDefinition { Width = GridLength.Auto, MinWidth = 100, SharedSizeGroup = "B" });
                    gEntryGrid.ColumnDefinitions.Add(new ColumnDefinition { Width = GridLength.Auto, MinWidth = 100, SharedSizeGroup = "B" });
                }

                // create row for headers (permission name header and role names)
                gHeaderGrid.RowDefinitions.Add(new RowDefinition { Height = GridLength.Auto });

                // create rows for permissions
                foreach (EPermission permission in PermissionExtensions.AllPermissions()) {
                    gEntryGrid.RowDefinitions.Add(new RowDefinition { Height = GridLength.Auto });
                }

                // fill the role headers
                AddLabel(gHeaderGrid, "[$PERMISSIONS]", 0, 0, HorizontalAlignment.Left);
                for (int j = 0; j < CellSetup.Roles.Count; j++) {
                    AddLabel(gHeaderGrid, CellSetup.Roles[j].DisplayName.Key, 0, j + 1, HorizontalAlignment.Center);
                }

                // fill the permission headers
                for (int i = 0; i < PermissionExtensions.AllPermissions().Count; i++) {
                    AddLabel(gEntryGrid, PermissionExtensions.AllPermissions()[i].GetTranslationKey(), i, 0, HorizontalAlignment.Left);
                }

                // fill the role and permission data
                for (int j = 0; j < CellSetup.Roles.Count; j++) {
                    Role role = CellSetup.Roles[j];
                    for (int i = 0; i < PermissionExtensions.AllPermissions().Count; i++) {
                        AddCheckBox(gEntryGrid, role, PermissionExtensions.AllPermissions()[i], i, j + 1);
                    }
                }
            }
        }

        private void DeleteGrid(Grid grid) {
            foreach (UIElement child in grid.Children) {
                if (child is IDisposable disposable) {
                    disposable.Dispose();
                }
            }
            grid.ColumnDefinitions.Clear();
            grid.RowDefinitions.Clear();
            grid.Children.Clear();
        }

        private void AddLabel(Grid grid, string translation_key, int row, int column, HorizontalAlignment horizontal_alignment) {
            TranslatedLabel label = new TranslatedLabel();
            label.Style = StylingHelper.GetStyle("NormalLabel");
            label.TranslationKey = translation_key;
            label.HorizontalContentAlignment = horizontal_alignment;

            AddToGrid(grid, label, row, column);
        }

        private void AddCheckBox(Grid grid, Role role, EPermission permission, int row, int column) {
            PermissionCustomControl pcc = new PermissionCustomControl();
            pcc.OriginalValue = role.CheckGranted(permission);
            pcc.IsChecked = role.CheckGranted(permission);
            pcc.RoleId = role.Id;
            pcc.Permission = permission;
            pcc.Checked += Permission_Changed;
            pcc.Unchecked += Permission_Changed;
            AddToGrid(grid, pcc, row, column);
        }

        private void AddToGrid(Grid grid, UIElement element, int row, int column) {
            grid.Children.Add(element);
            Grid.SetRow(element, row);
            Grid.SetColumn(element, column);
        }

        private void Permission_Changed(object sender, RoutedEventArgs e) {
            bool unsaved = false;
            // Iterate through all UI elements in the grid
            foreach (UIElement child in gEntryGrid.Children) {
                // Just process permission controls, which are in unsaved state
                if (child is PermissionCustomControl pcc && pcc.IsChecked != pcc.OriginalValue) {
                    unsaved = true;
                    break;
                }
            }

            btnSave.IsEnabled = unsaved;
            btnCancel.IsEnabled = unsaved;
        }

        private void OnUserRoleChanged(UserRoleChangedEventArgs e) {
            Reset();
        }

        private void Save_Click(object sender, RoutedEventArgs e) {
            // Iterate through all UI elements in the grid
            foreach (UIElement child in gEntryGrid.Children) {
                // Just process permission controls, which are in unsaved state
                if (child is PermissionCustomControl pcc && pcc.UnsavedState) {
                    // Update the permission state
                    Role role = CellSetup.GetRole(pcc.RoleId);
                    role.SetPermission(pcc.Permission, pcc.IsChecked == true);
                }
            }

            CellSetup.SaveAccessData();
            Reset();
        }

        private void Cancel_Click(object sender, RoutedEventArgs e) {
            Reset();
        }

        private void Reset() {
            bool modify_roles_sllowed = CellSetup.CheckGranted(CellSetup.CurrentUserRole, EPermission.ModifyRoles);

            // Iterate through all UI elements in the grid
            foreach (UIElement child in gEntryGrid.Children) {
                // Just process permission controls, which are in unsaved state
                if (child is PermissionCustomControl pcc) {
                    Role role = CellSetup.GetRole(pcc.RoleId);
                    pcc.IsEnabled = modify_roles_sllowed;
                    pcc.OriginalValue = role.CheckGranted(pcc.Permission);
                    pcc.IsChecked = pcc.OriginalValue;
                }
            }

            btnSave.IsEnabled = false;
            btnCancel.IsEnabled = false;
        }
    }
}
