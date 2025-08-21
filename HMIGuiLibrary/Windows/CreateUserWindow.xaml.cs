using HMIGuiLibrary.Customcontrols;
using HMIGuiLibrary.Elements;
using HMIUtilLibrary.Application;
using HMIUtilLibrary.Datatypes.Cell;
using HMIUtilLibrary.Exceptions;
using System.Windows;
using Translate = HMIUtilLibrary.Application.CellTranslation;

namespace HMIGuiLibrary.Windows {
    public partial class CreateUserWindow : TranslatedWindow {
        public CreateUserWindow() {
            InitializeComponent();
            WindowStateWatcher window_watcher = new WindowStateWatcher(this);
            window_watcher.LinkListToCollection(cbRole, CellSetup.Roles, false);
            cbRole.SelectedIndex = 0;
        }

        private void btnCancel_Click(object sender, RoutedEventArgs e) {
            Close();
        }

        private void btnConfirm_Click(object sender, RoutedEventArgs e) {
            string role_id = "";
            if (cbRole.SelectedItem is Role role) {
                role_id = role.Id;
            }

            if (string.IsNullOrWhiteSpace(tbPassword.Password) || string.IsNullOrWhiteSpace(tbPasswordConfirmed.Password)) {
                lblMessage.TranslationKey = "[$PASSWORD_INVALID]";
                return;
            }

            if (!tbPassword.Password.Equals(tbPasswordConfirmed.Password)) {
                lblMessage.TranslationKey = "[$PASSWORD_MISMATCH]";
                return;
            }

            User user = new User(tbUsername.Text, tbPassword.Password, role_id);
            try {
                CellSetup.AddUser(user);
                MessageBox.Show(Translate.Instance.Apply("[$USER_ADDED_SUCCESS]"), Translate.Instance.Apply("[$USER_ADDED_HEADER]"), MessageBoxButton.OK, MessageBoxImage.Information);
                Close();
            } catch (UserDoesAlreadyExist udae_ex) {
                lblMessage.Content = udae_ex.Message;
            }
        }
    }
}
