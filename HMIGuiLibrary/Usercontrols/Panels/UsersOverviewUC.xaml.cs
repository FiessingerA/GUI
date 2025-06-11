using HMIGuiLibrary.Windows;
using HMIUtilLibrary.Application;
using HMIUtilLibrary.Datatypes.Cell;
using HMIUtilLibrary.Datatypes.Enums;
using System.ComponentModel;
using System.Windows;
using System.Windows.Controls;
using Translate = HMIUtilLibrary.Application.CellTranslation;

namespace HMIGuiLibrary.Usercontrols.Panels {

    public partial class UsersOverviewUC : UserControl {
        public bool CreateAllowed { get; private set; } = false;
        public bool EditAllowed { get; private set; } = false;
        public bool DeleteAllowed { get; private set; } = false;

        public UsersOverviewUC() {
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
            cbList.ItemsSource = CellSetup.Users;
            ucDetails.SetFrom(null);
            btnCreate.IsEnabled = CreateAllowed;
            btnEdit.IsEnabled = false;
            btnDelete.IsEnabled = false;
            btnApply.IsEnabled = false;
            btnCancel.IsEnabled = false;
            cbList.SelectedIndex = -1;
        }

        private void LoadTranslation(object? sender, EventArgs e) {
            btnCreate.Content = Translate.ApplyCore("CREATE");
            btnEdit.Content = Translate.ApplyCore("EDIT");
            btnDelete.Content = Translate.ApplyCore("DELETE");
            btnApply.Content = Translate.ApplyCore("APPLY");
            btnCancel.Content = Translate.ApplyCore("CANCEL");
        }

        private void ConfigureUserRole(object? sender, UserRoleChangedEventArgs e) {
            CreateAllowed = e.NewRole != null && e.NewRole.CheckGranted(EPermission.AddUsers);
            EditAllowed = e.NewRole != null && e.NewRole.CheckGranted(EPermission.EditUsers);
            DeleteAllowed = e.NewRole != null && e.NewRole.CheckGranted(EPermission.DeleteUsers);
            btnCreate.IsEnabled = CreateAllowed;
            cbList.IsEnabled = true;
            ucDetails.SetEditable(false);
            btnApply.IsEnabled = false;
            cbList.SelectedItem = CellSetup.CurrentUser;
        }

        private void OnLoaded(object sender, RoutedEventArgs e) {
            if (Window.GetWindow(this) != null) Window.GetWindow(this).Closing += OnClosing;
        }

        private void Create_Click(object sender, RoutedEventArgs e) {
            if (CellSetup.LicenceCheckLazy(true)) {
                CreateUserWindow cu_w = new CreateUserWindow();
                cu_w.ShowDialog();
            }
        }

        private void Edit_Click(object sender, RoutedEventArgs e) {
            if (CellSetup.LicenceCheckLazy(true)) {
                if (cbList.SelectedItem != null) {
                    cbList.IsEnabled = false;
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
            cbList.IsEnabled = true;
            ucDetails.SetEditable(false);
            if (cbList.SelectedItem != null && cbList.SelectedItem is User) {
                ucDetails.SetTo(cbList.SelectedItem as User);
                ucDetails.SetFrom(cbList.SelectedItem as User);
                CellSetup.SaveAccessData();
                btnDelete.IsEnabled = DeleteAllowed && CellSetup.CanDeleteUser((cbList.SelectedItem as User)!);
            }
            btnCreate.IsEnabled = CreateAllowed;
            btnEdit.IsEnabled = EditAllowed;
            btnApply.IsEnabled = false;
            btnCancel.IsEnabled = false;
        }

        private void Cancel_Click(object sender, RoutedEventArgs e) {
            cbList.IsEnabled = true;
            ucDetails.SetEditable(false);
            if (cbList.SelectedItem != null && cbList.SelectedItem is User) {
                User user = (User)cbList.SelectedItem;
                ucDetails.SetFrom(user);
                btnDelete.IsEnabled = DeleteAllowed && CellSetup.CanDeleteUser(user);
            }
            btnCreate.IsEnabled = CreateAllowed;
            btnEdit.IsEnabled = EditAllowed;
            btnApply.IsEnabled = false;
            btnCancel.IsEnabled = false;
        }

        private void List_SelectionChanged(object sender, SelectionChangedEventArgs e) {
            if (cbList.SelectedItem != null && cbList.SelectedItem is User) {
                User user = (User)cbList.SelectedItem;
                ucDetails.SetFrom(user);
                btnEdit.IsEnabled = EditAllowed;
                btnDelete.IsEnabled = DeleteAllowed && CellSetup.CanDeleteUser(user);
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
            if (cbList.SelectedItem != null && cbList.SelectedItem is User && CellSetup.LicenceCheckLazy(true)) {
                MessageBoxResult result = MessageBox.Show(Translate.ApplyCore("DELETE_USER_CONFIRM_{user}", "{user}", (cbList.SelectedItem as User)!.Username.Text), "Delete User", MessageBoxButton.YesNo, MessageBoxImage.Question);
                if (result == MessageBoxResult.Yes) {
                    CellSetup.DeleteUser((cbList.SelectedItem as User)!);
                    btnEdit.IsEnabled = false;
                    btnDelete.IsEnabled = false;
                }
            }
        }

        private void OnClosing(object? sender, CancelEventArgs e) {
            CellSetup.LanguageChangedEvent -= LoadTranslation;
            CellSetup.UserRoleChangedEvent -= ConfigureUserRole;
        }
    }
}
