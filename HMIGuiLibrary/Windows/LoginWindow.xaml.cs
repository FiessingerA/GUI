using HMIGuiLibrary.Customcontrols;
using HMIUtilLibrary.Application;
using HMIUtilLibrary.Exceptions;
using System.Windows;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Animation;
using System.Windows.Controls;

namespace HMIGuiLibrary.Windows {
    public partial class LoginWindow : TranslatedWindow {

        public LoginWindow() {
            InitializeComponent();

            WindowState = CellSetup.GeneralMainWindowState;
            WindowStyle = CellSetup.GeneralMainWindowStyle;
            ResizeMode = CellSetup.GeneralMainWindowResizeMode;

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

            image_animation();
            
            /*
            try {
                CellSetup.LoginUser(tbUsername.Text, tbPassword.Password);
                Close();
            } catch (InvalidCredentials) {
                lblMessage.TranslationKey = "INVALID_USERNAME_OR_PASSWORD";
                tbPassword.Password = "";
                tbPassword.Focus();
                Thread.Sleep(1000);
            }*/
        }

        private void Username_GotKeyboardFocus(object sender, KeyboardFocusChangedEventArgs e) {
            tbUsername.SelectAll();
        }

        private void Password_GotKeyboardFocus(object sender, KeyboardFocusChangedEventArgs e) {
            tbPassword.Password = "";
        }



        private void image_animation() {
            var grid = (Grid)imgLogo.Parent;
            double imageWidth = imgLogo.ActualWidth;
            double textwidth = labelTitel.ActualWidth;

            // Spaltenbreiten
            var col1 = grid.ColumnDefinitions[1].ActualWidth;
            var col2 = grid.ColumnDefinitions[2].ActualWidth;

            // Ziel X berechnen (zentriert in Spalten 1+2)
            double targetX = (col1 + col2 - imageWidth) / 2;
            double targetXText = (col1 - col2 - textwidth) / 2;
            // Animation erstellen
            var anim = new DoubleAnimation {
                To = targetX,
                Duration = TimeSpan.FromSeconds(1),
                EasingFunction = new CubicEase { EasingMode = EasingMode.EaseInOut }
            };

            var animtext = new DoubleAnimation {
                To = targetXText,
                Duration = TimeSpan.FromSeconds(1),
                EasingFunction = new CubicEase { EasingMode = EasingMode.EaseInOut }
            };

            // Event, wenn Animation fertig ist
            animtext.Completed += (s, e) =>
            {
                try {
                    CellSetup.LoginUser(tbUsername.Text, tbPassword.Password);
                    Close();
                } catch (InvalidCredentials) {
                    lblMessage.TranslationKey = "INVALID_USERNAME_OR_PASSWORD";
                    tbPassword.Password = "";
                    tbPassword.Focus();
                    Thread.Sleep(1000);
                }
            };

            imgLogoTransform.BeginAnimation(TranslateTransform.XProperty, anim);
            txtTransform.BeginAnimation(TranslateTransform.XProperty, animtext);
            Rectangle_transform.BeginAnimation(TranslateTransform.XProperty, anim);
        }
    }
}
