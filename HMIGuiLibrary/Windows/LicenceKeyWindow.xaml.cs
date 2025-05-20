using LicencingLib;
using Microsoft.WindowsAPICodePack.Dialogs;
using System.Windows;
using Translate = HMIUtilLibrary.Application.CellTranslation;

namespace HMIGuiLibrary.Windows {
    public partial class LicenceKeyWindow : Window {

        public LicenceKeyWindow() {
            InitializeComponent();

            LoadTranslation();

            tbLicenceKey.Focus();
        }

        private void LoadTranslation() {
            Title = Translate.ApplyCore("LICENCE_KEY");
            lblEnterLicenceKey.Content = Translate.ApplyCore("ENTER_LICENCE_KEY") + ":";
            btnConfirm.Content = Translate.ApplyCore("CONFIRM");
            btnCancel.Content = Translate.ApplyCore("CANCEL");
            btnPaste.Content = Translate.ApplyCore("PASTE");
        }

        private void btnApply_Click(object sender, RoutedEventArgs e) {
            CommonOpenFileDialog open_file_dialog = new CommonOpenFileDialog();
            open_file_dialog.InitialDirectory = null;
            open_file_dialog.IsFolderPicker = true;
            if (open_file_dialog.ShowDialog() == CommonFileDialogResult.Ok) {
                LicenceManagement.CreateLicenceClearanceRequestFile(tbLicenceKey.Text, open_file_dialog.FileName);
                Close();
            }
        }

        private void btnCancel_Click(object sender, RoutedEventArgs e) {
            Close();
        }

        private void btnPaste_Click(object sender, RoutedEventArgs e) {
            tbLicenceKey.Text = Clipboard.GetText();
        }
    }
}
