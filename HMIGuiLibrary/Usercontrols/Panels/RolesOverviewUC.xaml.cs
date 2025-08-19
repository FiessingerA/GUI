using HMIGuiLibrary.Elements;
using HMIUtilLibrary.Application;
using HMIUtilLibrary.Datatypes.Basic;
using HMIUtilLibrary.Datatypes.Cell;
using HMIUtilLibrary.Datatypes.Enums;
using HMIUtilLibrary.Datatypes.Interfaces;
using System.ComponentModel;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using Translate = HMIUtilLibrary.Application.CellTranslation;

namespace HMIGuiLibrary.Usercontrols.Panels {

    public partial class RolesOverviewUC : UserControl, INotifyChildPropertyChanged {

        public event PropertyChangedEventHandler? PropertyChanged;

        public TranslateableProperty TranslatedTrue { get; private set; }
        public TranslateableProperty TranslatedFalse { get; private set; }
        public RolesOverviewUC() {
            InitializeComponent();

            CellSetup.LicenceCheckLazy(false);

            TranslatedTrue = new TranslateableProperty("[$YES]", this, nameof(TranslatedTrue));
            TranslatedFalse = new TranslateableProperty("[$NO]", this, nameof(TranslatedFalse));

            SetEditable(false);

            Load();
        }

        private void Load() {
            WindowStateWatcher window_watcher = new WindowStateWatcher(this);
            window_watcher.SubscribeToWindowClosedEvent(OnWindowClosed);
            window_watcher.SubscribeToCellUserRoleChangedEvent(OnUserRoleChanged);
            window_watcher.SubscribeToCellLanguageChangedEvent(OnLanguageChanged);
            window_watcher.LinkListToCollection(dgRoles, CellSetup.Roles, false);
        }

        private void OnLanguageChanged() {
            BoolToTranslatedStringConverter bool_str_converter = new BoolToTranslatedStringConverter(TranslatedFalse, TranslatedTrue);

            dgRoles.Columns.Clear();
            dgRoles.Columns.Add(new DataGridTextColumn() { Header = Translate.Instance.Apply("[$PERMISSION]"), Binding = new Binding(nameof(Role.DisplayName)) { Mode = BindingMode.OneWay } });
            dgRoles.Columns.Add(new DataGridTextColumn() { Header = Translate.Instance.Apply("[$ID]"), Binding = new Binding(nameof(Role.Id)) { Mode = BindingMode.OneWay } });

            foreach (EPermission p in PermissionExtensions.AllPermissions()) {
                dgRoles.Columns.Add(new DataGridCheckBoxColumn() { Header = Translate.Instance.Apply("[$" + p.GetTranslationKey() + "]"), Binding = new Binding($"" + nameof(Role.Permissions) + "[" + p.ToString() + "]") });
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

        /// <inheritdoc/>
        public void OnPropertyChanged(string property_name) {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(property_name));
        }

        private void OnWindowClosed() {
            TranslatedTrue.Dispose();
            TranslatedFalse.Dispose();
        }
    }
}
