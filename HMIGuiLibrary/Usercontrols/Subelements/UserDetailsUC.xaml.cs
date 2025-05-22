using HMIGuiLibrary.Windows;
using HMIUtilLibrary.Application;
using HMIUtilLibrary.Datatypes.Cell;
using System.ComponentModel;
using System.Windows;
using System.Windows.Controls;
using Translate = HMIUtilLibrary.Application.CellTranslation;

namespace HMIGuiLibrary.Usercontrols.Subelements {

    public partial class UserDetailsUC : UserControl {

        private User? user = null;

        public UserDetailsUC() {
            InitializeComponent();

            CellSetup.LicenceCheckLazy(false);

            CellSetup.LanguageChangedEvent += LoadTranslation;

            LoadTranslation(null, EventArgs.Empty);
            Load();
        }

        private void Load() {
            cbRole.ItemsSource = CellSetup.Roles;
        }

        private void LoadTranslation(object? sender, EventArgs e) {
            lblUsernameHeader.Content = Translate.ApplyCore("USERNAME") + ":";
            lblRoleHeader.Content = Translate.ApplyCore("ROLE") + ":";
            btnChangePassword.Content = Translate.ApplyCore("CHANGE_PASSWORD");
            cbFixedUser.Content = Translate.ApplyCore("FIXED_USER");
        }

        private void OnLoaded(object sender, RoutedEventArgs e) {
            if (Window.GetWindow(this) != null) Window.GetWindow(this).Closing += OnClosing;
        }

        public void SetFrom(User? u) {
            if (u != null) {
                tbUsername.Text = u.Username.Text;

                foreach (Role role in CellSetup.Roles) {
                    if (role.Id.Equals(u.RoleId)) {
                        cbRole.SelectedItem = role;
                    }
                }

                cbFixedUser.IsChecked = u.FixedUser;

                user = u;
                Visibility = Visibility.Visible;
            } else {
                tbUsername.Text = "";
                cbRole.SelectedItem = null;
                user = null;
                Visibility = Visibility.Hidden;
            }
        }

        public void SetEditable(bool editable) {
            tbUsername.IsEnabled = editable;
            cbRole.IsEnabled = editable && (user != null && !user.FixedUser);
            btnChangePassword.IsEnabled = editable;
        }

        public void SetTo(User? u) {
            if (u != null) {
                u.Username.Text = tbUsername.Text;
                u.RoleId = ((Role)cbRole.SelectedItem).Id;
            }
        }

        private void btnChangePassword_Click(object sender, RoutedEventArgs e) {
            if (user != null) {
                ChangePasswordWindow cp_w = new ChangePasswordWindow(user);
                cp_w.ShowDialog();
            }
        }

        private void OnClosing(object? sender, CancelEventArgs e) {
            CellSetup.LanguageChangedEvent -= LoadTranslation;
        }
    }
}
