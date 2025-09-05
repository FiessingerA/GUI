using HMIGuiLibrary.Customcontrols;
using HMIGuiLibrary.Elements;
using HMIUtilLibrary.Application;
using HMIUtilLibrary.Exceptions;
using System.Windows;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Animation;
using System.Windows.Controls;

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

            image_animation();
            
            /*
            try {
                CellSetup.LoginUser(tbUsername.Text, tbPassword.Password);
                is_close_button_not_clicked = true;
                Close();
            } catch (InvalidCredentials) {
                lblMessage.TranslationKey = "[$INVALID_USERNAME_OR_PASSWORD]";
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

        private void OnWindowClosing () {
            if (!is_close_button_not_clicked) Application.Current.Shutdown();
        }

        private void image_animation() {
            Grid grid = (Grid)imgBavarianRobotikLogo.Parent;
            double bavarian_robotik_logo_image_width = imgBavarianRobotikLogo.ActualWidth;
            double bavarian_robotik_titel_label_width = lblBavarianRobotikTitel.ActualWidth;
            
            double grid_column_1_width = grid.ColumnDefinitions[1].ActualWidth;
            double grid_column_2_width = grid.ColumnDefinitions[2].ActualWidth;
            
            double image_target_x_position = (grid_column_1_width + grid_column_2_width - bavarian_robotik_logo_image_width) / 2;
            double label_target_x_position = (grid_column_1_width - grid_column_2_width - bavarian_robotik_titel_label_width) / 2;

            DoubleAnimation image_animation = new DoubleAnimation {
                To = image_target_x_position,
                Duration = TimeSpan.FromSeconds(1),
                EasingFunction = new CubicEase { EasingMode = EasingMode.EaseInOut }
            };

            DoubleAnimation text_animation = new DoubleAnimation {
                To = label_target_x_position,
                Duration = TimeSpan.FromSeconds(1),
                EasingFunction = new CubicEase { EasingMode = EasingMode.EaseInOut }
            };

            text_animation.Completed += (s, e) =>
            {
                try {
                    CellSetup.LoginUser(tbUsername.Text, tbPassword.Password);
                    is_close_button_not_clicked = true;
                    Close();
                } catch (InvalidCredentials) {
                    lblMessage.TranslationKey = "INVALID_USERNAME_OR_PASSWORD";
                    tbPassword.Password = "";
                    tbPassword.Focus();
                    Thread.Sleep(1000);
                }
            };
            transimgBavarianRobotikLogo.BeginAnimation(TranslateTransform.XProperty, image_animation);
            translblBavarianRobotikTitel.BeginAnimation(TranslateTransform.XProperty, text_animation);
            transrecLabelCover.BeginAnimation(TranslateTransform.XProperty, image_animation);
        }
    }
}
