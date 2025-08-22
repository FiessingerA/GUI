using HMIGuiLibrary.Elements;
using HMIUtilLibrary.Application;
using HMIUtilLibrary.Datatypes.Cell;
using HMIUtilLibrary.Datatypes.Enums;
using System.ComponentModel;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using Translate = HMIUtilLibrary.Application.CellTranslation;

namespace HMIGuiLibrary.Usercontrols.Panels {

    public partial class RolesOverviewUC : UserControl {

        public event PropertyChangedEventHandler? PropertyChanged;

        public RolesOverviewUC() {
            InitializeComponent();

            CellSetup.LicenceCheckLazy(false);

            SetEditable(false);

            Load();
        }

        private void Load() {
            WindowStateWatcher window_watcher = new WindowStateWatcher(this);
            window_watcher.SubscribeToCellUserRoleChangedEvent(OnUserRoleChanged);
            window_watcher.SubscribeToCellLanguageChangedEvent(OnLanguageChanged);
            window_watcher.LinkListToCollection(dgRoles, CellSetup.Roles, false);
        }

        private void OnLanguageChanged() {
            dgRoles.Columns.Clear();
            dgRoles.Columns.Add(new DataGridTextColumn() { Header = Translate.Instance.Apply("[$PERMISSION]"), Binding = new Binding(nameof(Role.DisplayName)) { Mode = BindingMode.OneWay } });
            dgRoles.Columns.Add(new DataGridTextColumn() { Header = Translate.Instance.Apply("[$ID]"), Binding = new Binding(nameof(Role.Id)) { Mode = BindingMode.OneWay } });

            foreach (EPermission p in PermissionExtensions.AllPermissions()) {
                dgRoles.Columns.Add(new DataGridCheckBoxColumn() { Header = Translate.Instance.Apply(p.GetTranslationKey()), Binding = new Binding($"" + nameof(Role.Permissions) + "[" + p.ToString() + "]") });
            }
        }

        private void OnUserRoleChanged(UserRoleChangedEventArgs e) {
            if (e.NewRole != null) {
                SetEditable(e.NewRole.CheckGranted(EPermission.ModifyRoles));
                Visibility = e.NewRole.CheckGranted(EPermission.SeeRoles) ? Visibility.Visible : Visibility.Hidden;
            } else {
                SetEditable(false);
                Visibility = Visibility.Hidden;
            }
        }

        public void SetEditable(bool editable) {
            dgRoles.IsReadOnly = !editable;
            btnSaveChanges.IsEnabled = editable;
        }

        private void btnSaveChanges_Click(object sender, RoutedEventArgs e) {
            CellSetup.SaveAccessData();
        }
    }
}
