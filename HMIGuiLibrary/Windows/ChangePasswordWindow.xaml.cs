using HMIUtilLibrary.Application;
using HMIUtilLibrary.Datatypes.Cell;
using System.Windows;
using System.Windows.Input;
using Translate = HMIUtilLibrary.Application.CellTranslation;

namespace HMIGuiLibrary.Windows {
    public partial class ChangePasswordWindow : Window {
        private User user;

        public ChangePasswordWindow(User user_) {
            user = user_;
            InitializeComponent();
            LoadTranslation();

            tbOldPassword.Focus();
        }

        private void LoadTranslation() {
            Title = Translate.ApplyCore("CHANGE_PASSWORD");
            lblOldPasswordHeader.Content = Translate.ApplyCore("PASSWORD_OLD") + ":";
            lblNewPasswordHeader.Content = Translate.ApplyCore("PASSWORD_NEW") + ":";
            lblNewPasswordRepeatHeader.Content = Translate.ApplyCore("PASSWORD_NEW_PEPEAT") + ":";
            btnConfirm.Content = Translate.ApplyCore("CONFIRM");
            btnCancel.Content = Translate.ApplyCore("CANCEL");
        }

        private void TextFields_KeyTyped(object sender, KeyEventArgs e) {
            lblMessage.Content = "";
        }

        private void btnCancel_Click(object sender, RoutedEventArgs e) {
            Close();
        }

        private void btnConfirm_Click(object sender, RoutedEventArgs e) {
            if (user.ChangePassword(tbOldPassword.Password, tbNewPassword.Password, tbNewConfirmedPassword.Password)) {
                CellSetup.SaveAccessData();
                MessageBox.Show(Translate.ApplyCore("PASSWORD_CHANGE_SUCCESS"), Translate.ApplyCore("PASSWORD_CHANGE_HEADER"), MessageBoxButton.OK, MessageBoxImage.Information);
                Close();
            } else {
                lblMessage.Content = Translate.ApplyCore("PASSWORD_CHANGE_FAILURE");
            }
        }
    }
}
