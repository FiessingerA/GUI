using HMIGuiLibrary.Elements;
using HMIGuiLibrary.Windows;
using HMIUtilLibrary.Application;
using HMIUtilLibrary.Datatypes.Enums;
using LicencingLib;
using LicencingLib.Elements;
using Microsoft.Win32;
using System.Windows;
using System.Windows.Controls;
using Translate = HMIUtilLibrary.Application.CellTranslation;

namespace HMIGuiLibrary.Usercontrols.Panels {

    public partial class LicenceInfoUC : UserControl {

        private const string LICENCE_FILES_FILTER = "Licence Files (*.licence)|*.licence|Licence Request Files (*.licence_request)|*.licence_request|Licence Clearance Files (*.licence_clearance)|*.licence_clearance|Licence Return Files (*.licence_return)|*.licence_return|All files (*.*)|*.*";

        public LicenceInfoUC() {
            InitializeComponent();
            Load();
        }

        private void Load() {
            WindowStateWatcher window_watcher = new WindowStateWatcher(this);
            window_watcher.SubscribeToCellUserRoleChangedEvent(OnUserRoleChanged);

            SetLicenceText();
        }

        private void SetLicenceText() {
            try {
                LicenceData ld = LicenceManagement.GetLicenceData();
                tbLicenceKey.TranslationKey = "~" + ld.LicenceId;

                if (ld.LicenceStructureVersion <= new LicenceVersion("V1.x")) {
                    tbLicenceExpiry.TranslationKey = "[$LICENCE_UNLIMITED]";
                } else {
                    if (ld.LicenceTTL > 0 && ld.LicenceExpiry != null) {
                        tbLicenceExpiry.TranslationKey = "~" + ld.LicenceExpiry?.ToString("dd.MM.yyyy");
                    } else {
                        tbLicenceExpiry.TranslationKey = "[$LICENCE_UNLIMITED]";
                    }
                }

            } catch {
                tbLicenceKey.TranslationKey = "[$NO_ACTIVATED_LICENCE]";
                tbLicenceExpiry.TranslationKey = "";
            }
        }

        private void OnUserRoleChanged(UserRoleChangedEventArgs e) {
            IsEnabled = CellSetup.CheckGranted(e.NewRole, EPermission.ManageLicence);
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
                    MessageBox.Show(Translate.Instance.Apply("[$LICENCE_ACTIVATED_FOR_KEY_{key}]", "{key}", licence_data.LicenceId) + Environment.NewLine + Translate.Instance.Apply("[$RESTART_APPLICATION]"), Translate.Instance.Apply("[$LICENCE_ACTIVATION]"), MessageBoxButton.OK, MessageBoxImage.Information);
                } catch (LicenceException le) {
                    MessageBox.Show(le.Message, "Licence Exception", MessageBoxButton.OK, MessageBoxImage.Error);
                }
                SetLicenceText();
                CellSetup.LicenceCheckStrict(true);
            }
        }

        private void btnDeleteLicence_Click(object sender, RoutedEventArgs e) {
            try {
                LicenceData ld = LicenceManagement.GetLicenceData();

                MessageBoxResult result = MessageBox.Show(Translate.Instance.Apply("[$LICENCE_DELETE_CONFIRM_{key}]", "{key}", ld.LicenceId), Translate.Instance.Apply("[$LICENCE_DELETION]"), MessageBoxButton.YesNo, MessageBoxImage.Question);
                if (result != MessageBoxResult.Yes) return;

                LicenceManagement.DeleteLicence(ld.LicenceId);
                SetLicenceText();
                MessageBox.Show(Translate.Instance.Apply("[$LICENCE_DELETED]"), Translate.Instance.Apply("[$LICENCE_DELETION]"), MessageBoxButton.OK, MessageBoxImage.Information);
                CellSetup.LicenceCheckStrict(true);
            } catch {
                tbLicenceKey.TranslationKey = "[$NO_ACTIVATED_LICENCE]";
            }
        }
    }
}
