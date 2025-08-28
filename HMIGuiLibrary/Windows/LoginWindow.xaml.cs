using HMIGuiLibrary.Customcontrols;
using HMIGuiLibrary.Elements;
using HMIUtilLibrary.Application;
using HMIUtilLibrary.Exceptions;
using System.Windows;
using System.Windows.Input;

namespace HMIGuiLibrary.Windows {
    public partial class LoginWindow : TranslatedWindow {

        private bool is_close_button_not_clicked = false;

        public LoginWindow() {
            InitializeComponent();

            WindowState = CellSetup.GeneralMainWindowState;
            WindowStyle = CellSetup.GeneralMainWindowStyle;
            ResizeMode = CellSetup.GeneralMainWindowResizeMode;

            new WindowStateWatcher(this).SubscribeToWindowClosingEvent(OnWindowClosing);

            SetDefault("", "");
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
                is_close_button_not_clicked = true;
                Close();
            } catch (InvalidCredentials) {
                lblMessage.TranslationKey = "[$INVALID_USERNAME_OR_PASSWORD]";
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

        private void OnWindowClosing() {
            if (!is_close_button_not_clicked) Application.Current.Shutdown();
        }
    }
}
