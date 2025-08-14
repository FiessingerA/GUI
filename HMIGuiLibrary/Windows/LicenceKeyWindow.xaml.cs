using HMIGuiLibrary.Customcontrols;
using LicencingLib;
using Microsoft.WindowsAPICodePack.Dialogs;
using System.Windows;

namespace HMIGuiLibrary.Windows {
    public partial class LicenceKeyWindow : TranslatedWindow {

        public LicenceKeyWindow() {
            InitializeComponent();

            tbLicenceKey.Focus();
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
