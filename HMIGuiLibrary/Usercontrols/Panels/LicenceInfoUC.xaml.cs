using HMIGuiLibrary.Windows;
using HMIUtilLibrary.Application;
using HMIUtilLibrary.Datatypes.Enums;
using LicencingLib;
using Microsoft.Win32;
using System.ComponentModel;
using System.Windows;
using System.Windows.Controls;
using Translate = HMIUtilLibrary.Application.CellTranslation;

namespace HMIGuiLibrary.Usercontrols.Panels {

    public partial class LicenceInfoUC : UserControl {

        private const string LICENCE_FILES_FILTER = "Licence Files (*.licence)|*.licence|Licence Request Files (*.licence_request)|*.licence_request|Licence Clearance Files (*.licence_clearance)|*.licence_clearance|Licence Return Files (*.licence_return)|*.licence_return|All files (*.*)|*.*";

        public LicenceInfoUC() {
            InitializeComponent();

            CellSetup.UserRoleChangedEvent += ConfigureUserRole;

            ConfigureUserRole(null, new UserRoleChangedEventArgs(CellSetup.CurrentUserRole));
            Load();
        }

        private void ConfigureUserRole(object? sender, UserRoleChangedEventArgs e) {
            IsEnabled = e.NewRole != null && e.NewRole.CheckGranted(EPermission.ManageLicence);
        }

        private void Load() {
            try {
                LicenceData ld = LicenceManagement.GetLicenceData();
                tbLicenceKey.Text = ld.LicenceId;
            } catch {
                tbLicenceKey.Text = Translate.Instance.ApplyCore("NO_ACTIVATED_LICENCE");
            }
        }

        private void OnLoaded(object sender, RoutedEventArgs e) {
            if (Window.GetWindow(this) != null) Window.GetWindow(this).Closing += OnClosing;
        }

        private void OnClosing(object? sender, CancelEventArgs e) {
            CellSetup.UserRoleChangedEvent -= ConfigureUserRole;
        }

        private void btnRequestLicenceClearance_Click(object sender, RoutedEventArgs e) {
            LicenceKeyWindow lk_w = new LicenceKeyWindow();
            lk_w.Show();
        }

        private void btnActivateLicence_Click(object sender, RoutedEventArgs e) {
            OpenFileDialog open_file_dialog = new OpenFileDialog();
            open_file_dialog.InitialDirectory = null;
            open_file_dialog.Filter = LICENCE_FILES_FILTER;
            open_file_dialog.FilterIndex = 3;
            if (open_file_dialog.ShowDialog() == true) {
                try {
                    LicenceData licence_data = LicenceManagement.ValidateClearance(open_file_dialog.FileName);
                    LicenceManagement.ActivateClearance(open_file_dialog.FileName);
                    MessageBox.Show(Translate.Instance.ApplyCore("LICENCE_ACTIVATED_FOR_KEY_{key}", "{key}", licence_data.LicenceId) + Environment.NewLine + Translate.Instance.ApplyCore("RESTART_APPLICATION"), Translate.Instance.ApplyCore("LICENCE_ACTIVATION"), MessageBoxButton.OK, MessageBoxImage.Information);
                } catch (LicenceException le) {
                    MessageBox.Show(le.Message, "Licence Exception", MessageBoxButton.OK, MessageBoxImage.Error);
                }
                Load();
                CellSetup.LicenceCheckStrict(true);
            }
        }

        private void btnDeleteLicence_Click(object sender, RoutedEventArgs e) {
            try {
                LicenceData ld = LicenceManagement.GetLicenceData();

                MessageBoxResult result = MessageBox.Show(Translate.Instance.ApplyCore("LICENCE_DELETE_CONFIRM_{key}", "{key}", ld.LicenceId), Translate.Instance.ApplyCore("LICENCE_DELETION"), MessageBoxButton.YesNo, MessageBoxImage.Question);
                if (result != MessageBoxResult.Yes) return;

                LicenceManagement.DeleteLicence(ld.LicenceId);
                Load();
                MessageBox.Show(Translate.Instance.ApplyCore("LICENCE_DELETED"), Translate.Instance.ApplyCore("LICENCE_DELETION"), MessageBoxButton.OK, MessageBoxImage.Information);
                CellSetup.LicenceCheckStrict(true);
            } catch {
                tbLicenceKey.Text = Translate.Instance.ApplyCore("NO_ACTIVATED_LICENCE");
            }
        }
    }
}
