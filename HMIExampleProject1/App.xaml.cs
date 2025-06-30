using HMIGuiLibrary.Windows;
using HMIExampleProject1.Windows;
using HMIUtilLibrary.Application;
using System.Windows;

namespace HMIExampleProject1 {
    public partial class App : Application {
        public void Application_Startup(object sender, StartupEventArgs e) {
            // initial entrypoint of the entire application, configured in the App.xaml
            HMIExample.Application.ApplicationProgram.Instance.Setup();

            CellSetup.OnLogin += CellSetup_OnLogin;
            CellSetup.OnLogout += CellSetup_OnLogout;

            LoginWindow login_w = new LoginWindow();
            login_w.Show();
        }

        private void CellSetup_OnLogin(object? sender, EventArgs e) {
            MainWindow main = new MainWindow();
            main.Show();
        }

        private void CellSetup_OnLogout(object? sender, EventArgs e) {
            LoginWindow login_w = new LoginWindow();
            login_w.Show();
        }
    }

}
