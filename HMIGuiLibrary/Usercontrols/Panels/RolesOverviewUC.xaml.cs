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

    public partial class RolesOverviewUC : UserControl, INotifyParentPropertyChanged {

        public event PropertyChangedEventHandler? PropertyChanged;

        public TranslateableProperty TranslatedTrue { get; private set; }
        public TranslateableProperty TranslatedFalse { get; private set; }
        public RolesOverviewUC() {
            InitializeComponent();

            CellSetup.LicenceCheckLazy(false);

            TranslatedTrue = new TranslateableProperty("YES", this, nameof(TranslatedTrue), false);
            TranslatedFalse = new TranslateableProperty("NO", this, nameof(TranslatedFalse), false);

            SetEditable(false);

            CellSetup.LanguageChangedEvent += LoadTranslation;
            CellSetup.UserRoleChangedEvent += ConfigureUserRole;

            LoadTranslation(null, EventArgs.Empty);
            ConfigureUserRole(null, new UserRoleChangedEventArgs(CellSetup.CurrentUserRole));

            Load();
        }

        private void Load() {
            dgRoles.ItemsSource = CellSetup.Roles;
        }

        private void LoadTranslation(object? sender, EventArgs e) {
            btnSaveChanges.Content = Translate.ApplyCore("SAVE_CHANGES");

            BoolToTranslatedStringConverter bool_str_converter = new BoolToTranslatedStringConverter(TranslatedFalse, TranslatedTrue);

            dgRoles.Columns.Clear();
            dgRoles.Columns.Add(new DataGridTextColumn() { Header = Translate.ApplyCore("PERMISSION"), Binding = new Binding(nameof(Role.DisplayName)) { Mode = BindingMode.OneWay } });
            dgRoles.Columns.Add(new DataGridTextColumn() { Header = Translate.ApplyCore("ID"), Binding = new Binding(nameof(Role.Id)) { Mode = BindingMode.OneWay } });
            dgRoles.Columns.Add(new DataGridTextColumn() { Header = Translate.ApplyCore("FIXED_ROLE"), Binding = new Binding(nameof(Role.FixedRole)) { Mode = BindingMode.OneWay, Converter = bool_str_converter } });

            foreach (EPermission p in EPermission.GetValues<EPermission>()) {
                dgRoles.Columns.Add(new DataGridCheckBoxColumn() { Header = Translate.ApplyCore(p.GetTranslationKey()), Binding = new Binding($"" + nameof(Role.Permissions) + "[" + p.ToString() + "]") });
            }
        }

        private void ConfigureUserRole(object? sender, UserRoleChangedEventArgs e) {
            if (e.NewRole != null) {
                SetEditable(e.NewRole.CheckGranted(EPermission.ModifyRoles));
                Visibility = e.NewRole.CheckGranted(EPermission.SeeRoles) ? Visibility.Visible : Visibility.Hidden;
            } else {
                SetEditable(false);
                Visibility = Visibility.Hidden;
            }
        }

        private void OnLoaded(object sender, RoutedEventArgs e) {
            if (Window.GetWindow(this) != null) Window.GetWindow(this).Closing += OnClosing;
        }

        public void SetEditable(bool editable) {
            dgRoles.IsReadOnly = !editable;
            btnSaveChanges.IsEnabled = editable;
        }

        private void dgRoles_BeginningEdit(object sender, DataGridBeginningEditEventArgs e) {
            if (((Role)e.Row.Item).FixedRole) {
                e.Cancel = true;
            }
        }

        private void btnSaveChanges_Click(object sender, RoutedEventArgs e) {
            CellSetup.SaveLogin();
        }

        /// <inheritdoc/>
        public void OnPropertyChanged(string property_name) {
            PropertyChangedEventHandler? handler = PropertyChanged;
            if (handler != null) {
                handler(this, new PropertyChangedEventArgs(property_name));
            }
        }

        private void OnClosing(object? sender, CancelEventArgs e) {
            CellSetup.LanguageChangedEvent -= LoadTranslation;
            CellSetup.UserRoleChangedEvent -= ConfigureUserRole;
        }
    }
}
