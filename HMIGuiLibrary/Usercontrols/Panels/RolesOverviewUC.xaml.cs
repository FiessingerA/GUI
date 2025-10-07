using HMIGuiLibrary.Customcontrols;
using HMIGuiLibrary.Elements;
using HMIGuiLibrary.Themes;
using HMIUtilLibrary.Application;
using HMIUtilLibrary.Datatypes.Cell;
using HMIUtilLibrary.Datatypes.Enums;
using System.Data;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Documents;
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

                DeleteGrid(HeaderGrid);
                DeleteGrid(gGrid);

                //Create Shared Size Groupe
                HeaderGrid.ColumnDefinitions.Add(new ColumnDefinition { Width = GridLength.Auto });
                gGrid.ColumnDefinitions.Add(new ColumnDefinition { Width = GridLength.Auto });

                for (int i = 0; i < CellSetup.Roles.Count; i++) {
                    // Spalte ohne SharedSizeGroup anlegen
                    HeaderGrid.ColumnDefinitions.Add(new ColumnDefinition { Width = GridLength.Auto, MinWidth = 100 });
                    gGrid.ColumnDefinitions.Add(new ColumnDefinition { Width = GridLength.Auto, MinWidth = 100 });
                }

                //fill empty Column at the end
                HeaderGrid.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(1, GridUnitType.Star) });
                gGrid.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(1, GridUnitType.Star) });

                //HeaderGrid Row for Role Headers
                HeaderGrid.RowDefinitions.Add(new RowDefinition { Height = GridLength.Auto });

                //Content Grid Rows for Permissions
                gGrid.RowDefinitions.Add(new RowDefinition { Height = GridLength.Auto }); // Platzhalter Header
                foreach (var permission in PermissionExtensions.AllPermissions()) {
                    gGrid.RowDefinitions.Add(new RowDefinition { Height = GridLength.Auto });
                }

                // fill the Role headers
                AddLabel(HeaderGrid, "[$PERMISSIONS]", 0, 0, BrushHeading1, HorizontalAlignment.Left);
                for (int role_index = 0; role_index < CellSetup.Roles.Count; role_index++) {
                    AddLabel(HeaderGrid, CellSetup.Roles[role_index].DisplayName.Key, 0, role_index + 1, BrushHeading1, HorizontalAlignment.Center);
                }
                
                // fill the permission headers
                for (int i = 0; i < PermissionExtensions.AllPermissions().Count; i++) {
                    AddLabel(gGrid, PermissionExtensions.AllPermissions()[i].GetTranslationKey(), i + 1, 0, BrushHeading2, HorizontalAlignment.Left);
                }

                //fill the role and permission data
                for (int role_index = 0; role_index < CellSetup.Roles.Count; role_index++) {
                    Role role = CellSetup.Roles[role_index];
                    for (int permission_index = 0; permission_index < PermissionExtensions.AllPermissions().Count; permission_index++) {
                        AddCheckBox(gGrid, role, PermissionExtensions.AllPermissions()[permission_index], permission_index + 1, role_index + 1);
                    }
                }

                Dispatcher.InvokeAsync(delegate
                {
                    int totalColumns = 1 + CellSetup.Roles.Count; // 1 für Permissions + Rollen
                    for (int col = 0; col < totalColumns; col++) {
                        double maxWidth = 0;

                        // HeaderGrid prüfen
                        foreach (UIElement child in HeaderGrid.Children) {
                            if (Grid.GetColumn(child) == col && child is FrameworkElement fe) {
                                fe.Measure(new Size(double.PositiveInfinity, double.PositiveInfinity));
                                maxWidth = Math.Max(maxWidth, fe.DesiredSize.Width);
                            }
                        }

                        // gGrid prüfen
                        foreach (UIElement child in gGrid.Children) {
                            if (Grid.GetColumn(child) == col && child is FrameworkElement fe) {
                                fe.Measure(new Size(double.PositiveInfinity, double.PositiveInfinity));
                                maxWidth = Math.Max(maxWidth, fe.DesiredSize.Width);
                            }
                        }

                        // Spaltenbreite setzen
                        HeaderGrid.ColumnDefinitions[col].Width = new GridLength(maxWidth);
                        gGrid.ColumnDefinitions[col].Width = new GridLength(maxWidth);
                    }
                }, System.Windows.Threading.DispatcherPriority.Loaded);
            }
        }

        private void DeleteGrid(Grid grid_to_delet) {
            foreach (UIElement child in grid_to_delet.Children) {
                if (child is IDisposable disposable) {
                    disposable.Dispose();
                }
            }
            grid_to_delet.ColumnDefinitions.Clear();
            grid_to_delet.RowDefinitions.Clear();
            grid_to_delet.Children.Clear();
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
            //checkbox.Checked += Permission_Changed;
            //checkbox.Unchecked += Permission_Changed;
            AddToGrid(grid, checkbox, row, column);
        }

        private void AddToGrid(Grid grid, UIElement element, int row, int column) {
            grid.Children.Add(element);
            Grid.SetRow(element, row);
            Grid.SetColumn(element, column);
        }

        /*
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
        }*/

        private void OnUserRoleChanged(UserRoleChangedEventArgs e) {
            bool modify_roles_sllowed = CellSetup.CheckGranted(e.NewRole, EPermission.ModifyRoles);
            foreach (object? gc in gGrid.Children) {
                if (gc is CheckBox chk) {
                    chk.IsEnabled = modify_roles_sllowed;
                }
            }
        }

        private void Save_Click(object sender, RoutedEventArgs e) {
            // Alle UI-Elemente im Grid durchgehen
            foreach (UIElement child in gGrid.Children) {
                // Nur CheckBoxen verarbeiten
                if (child is CheckBox checkbox && checkbox.Tag is string s) {
                    string[] parts = s.Split(' ');
                    if (parts.Length == 2) {
                        Role role = CellSetup.GetRole(parts[0]);
                        EPermission permission;
                        if (Enum.TryParse(parts[1], out permission)) {
                            // Permission entsprechend dem aktuellen CheckBox-Zustand setzen
                            role.SetPermission(permission, checkbox.IsChecked == true);
                        }
                    }
                }
            }
            // Änderungen speichern
            CellSetup.SaveAccessData();
        }

        private void Cancel_Click(object sender, RoutedEventArgs e) {
            Load();
        }
    }
}
