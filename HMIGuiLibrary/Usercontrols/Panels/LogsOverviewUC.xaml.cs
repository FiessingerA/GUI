using HMIGuiLibrary.Elements;
using HMIUtilLibrary.Application;
using HMIUtilLibrary.Datatypes.Basic;
using HMIUtilLibrary.Logging;
using Microsoft.WindowsAPICodePack.Dialogs;
using System.IO.Compression;
using System.Windows;
using System.Windows.Controls;

namespace HMIGuiLibrary.Usercontrols.Panels {
    public partial class LogsOverviewUC : UserControl {

        public LogsOverviewUC() {
            InitializeComponent();

            Load();
        }

        private void Load() {
            WindowStateWatcher window_watcher = new WindowStateWatcher(this);
            window_watcher.LinkListToCollection(lbLogs, Logger.Logs, false);
            iudKeepLogs.Value = Logger.KeepLogs;
        }

        private void iudKeepLogs_Changed(object sender, RoutedPropertyChangedEventArgs<object> e) {
            Logger.KeepLogs = iudKeepLogs.Value != null ? (int)iudKeepLogs.Value : 0;
        }

        private void btnExportLogs_Click(object sender, RoutedEventArgs e) {
            CommonOpenFileDialog open_file_dialog = new CommonOpenFileDialog();
            open_file_dialog.InitialDirectory = null;
            open_file_dialog.IsFolderPicker = true;
            if (open_file_dialog.ShowDialog() == CommonFileDialogResult.Ok) {

                string start_path = Logger.GetLogfilePath() + "\\";
                string zip_path = open_file_dialog.FileName + "\\Logs_" + DateTime.Now.ToString("yyyy-MM-dd--HH-mm-ss") + ".zip";

                ZipFile.CreateFromDirectory(start_path, zip_path);
            }
        }

        private void btnCopyLogs_Click(object sender, RoutedEventArgs e) {
            string str = "";
            foreach (string s in lbLogs.Items) {
                str += s + "\n";
            }
            Clipboard.SetText(str);
        }
    }
}
