using HMIUtilLibrary.Application;
using HMIUtilLibrary.Datatypes.Cell;
using HMIUtilLibrary.Exceptions;
using System.Windows;
using Translate = HMIUtilLibrary.Application.CellTranslation;

namespace HMIGuiLibrary.Windows {
    public partial class CreateUserWindow : Window {
        public CreateUserWindow() {
            InitializeComponent();
            cbRole.ItemsSource = CellSetup.Roles;
            cbRole.SelectedIndex = 0;

            LoadTranslation();
        }

        private void LoadTranslation() {
            Title = Translate.ApplyCore("CREATE_USER");
            lblUsernameHeader.Content = Translate.ApplyCore("USERNAME") + ":";
            lblPasswordHeader.Content = Translate.ApplyCore("PASSWORD") + ":";
            lblPasswordRepeatHeader.Content = Translate.ApplyCore("PASSWORD_REPEAT") + ":";
            lblRoleHeader.Content = Translate.ApplyCore("ROLE") + ":";
            cbFixedUser.Content = Translate.ApplyCore("FIXED_USER");
            btnConfirm.Content = Translate.ApplyCore("CONFIRM");
            btnCancel.Content = Translate.ApplyCore("CANCEL");
        }

        private void btnCancel_Click(object sender, RoutedEventArgs e) {
            Close();
        }

        private void btnConfirm_Click(object sender, RoutedEventArgs e) {
            string role_id = "";
            if (cbRole.SelectedItem != null && cbRole.SelectedItem is Role) {
                role_id = (cbRole.SelectedItem as Role)!.Id;
            }

            if (string.IsNullOrWhiteSpace(tbPassword.Password) || string.IsNullOrWhiteSpace(tbPasswordConfirmed.Password)) {
                lblMessage.Content = Translate.ApplyCore("PASSWORD_INVALID");
                return;
            }

            if (!tbPassword.Password.Equals(tbPasswordConfirmed.Password)) {
                lblMessage.Content = Translate.ApplyCore("PASSWORD_MISMATCH");
                return;
            }

            User user = new User(tbUsername.Text, tbPassword.Password, role_id, cbFixedUser.IsChecked == true);
            try {
                CellSetup.AddUser(user);
                MessageBox.Show(Translate.ApplyCore("USER_ADDED_SUCCESS"), Translate.ApplyCore("USER_ADDED_HEADER"), MessageBoxButton.OK, MessageBoxImage.Information);
                Close();
            } catch (UserDoesAlreadyExist udae_ex) {
                lblMessage.Content = udae_ex.Message;
            }
        }
    }
}
