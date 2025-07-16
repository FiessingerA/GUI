using HMIUtilLibrary.Application;
using HMIUtilLibrary.Exceptions;
using System.Windows;
using System.Windows.Input;
using Translate = HMIUtilLibrary.Application.CellTranslation;

namespace HMIGuiLibrary.Windows {
    public partial class LoginWindow : Window {

        public LoginWindow() {
            InitializeComponent();

            WindowState = CellSetup.GeneralMainWindowState;
            WindowStyle = CellSetup.GeneralMainWindowStyle;
            ResizeMode = CellSetup.GeneralMainWindowResizeMode;

            LoadTranslation();

            SetDefault("", "");
        }

        private void LoadTranslation() {
            Title = Translate.ApplyCore("LOGIN");
            lblUsernameHeader.Content = Translate.ApplyCore("USERNAME") + ":";
            lblPasswordHeader.Content = Translate.ApplyCore("PASSWORD") + ":";
            btnLogin.Content = Translate.ApplyCore("LOGIN");
        }

        public void SetDefault(string username, string password) {
            if (CellSetup.ShowDefaultLogin) {
                tbUsername.Text = username;
                tbPassword.Password = password;
            } else {
                tbUsername.Text = "";
                tbPassword.Password = "";
            }
            tbUsername.Focus();
        }

        private void btnLogin_Click(object sender, RoutedEventArgs e) {

            try {
                CellSetup.LoginUser(tbUsername.Text, tbPassword.Password);
                Close();
            } catch (InvalidCredentials) {
                lblMessage.Content = Translate.ApplyCore("INVALID_USERNAME_OR_PASSWORD");
                tbPassword.Password = "";
                tbPassword.Focus();
                Thread.Sleep(1000);
            }
        }

        private void Username_GotKeyboardFocus(object sender, KeyboardFocusChangedEventArgs e) {
            tbUsername.SelectAll();
        }

        private void Password_GotKeyboardFocus(object sender, KeyboardFocusChangedEventArgs e) {
            tbPassword.Password = "";
        }
    }
}
