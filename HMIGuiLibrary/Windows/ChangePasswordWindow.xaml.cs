using HMIGuiLibrary.Customcontrols;
using HMIUtilLibrary.Application;
using HMIUtilLibrary.Datatypes.Cell;
using System.Windows;
using System.Windows.Input;
using Translate = HMIUtilLibrary.Application.CellTranslation;

namespace HMIGuiLibrary.Windows {
    public partial class ChangePasswordWindow : TranslatedWindow {
        private User user;

        public ChangePasswordWindow(User user_) {
            user = user_;
            InitializeComponent();

            tbOldPassword.Focus();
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
                MessageBox.Show(Translate.Instance.Apply("[$PASSWORD_CHANGE_SUCCESS]"), Translate.Instance.Apply("[$PASSWORD_CHANGE_HEADER]"), MessageBoxButton.OK, MessageBoxImage.Information);
                Close();
            } else {
                lblMessage.TranslationKey = "[$PASSWORD_CHANGE_FAILURE]";
            }
        }
    }
}
