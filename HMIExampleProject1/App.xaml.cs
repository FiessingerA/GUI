using HMIExampleProject1.Windows;
using HMIGuiLibrary.Windows;
using HMIUtilLibrary.Application;
using System.Windows;

namespace HMIExampleProject1 {
    public partial class App : Application {
        public void Application_Startup(object sender, StartupEventArgs e) {
            // initial entrypoint of the entire application, configured in the App.xaml
            ApplicationProgram.Instance.Setup();
            GitCommitInquiry.SetupForAssemblyFromType(GitCommitInquiry.ASSEMBLY_APPLICATION, GetType());

            CellSetup.OnLogin += CellSetup_OnLogin;
            CellSetup.OnLoggedOut += CellSetup_OnLoggedOut;

            LoginWindow login_w = new LoginWindow();
            login_w.Show();
        }

        private void CellSetup_OnLogin(object? sender, EventArgs e) {
            MainWindow main = new MainWindow();
            main.Show();
        }

        private void CellSetup_OnLoggedOut(object? sender, EventArgs e) {
            LoginWindow login_w = new LoginWindow();
            login_w.Show();
        }
    }

}
