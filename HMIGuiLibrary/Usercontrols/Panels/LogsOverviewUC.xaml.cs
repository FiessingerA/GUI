using HMIUtilLibrary.Application;
using HMIUtilLibrary.Logging;
using Microsoft.WindowsAPICodePack.Dialogs;
using System.ComponentModel;
using System.IO.Compression;
using System.Windows;
using System.Windows.Controls;
using Translate = HMIUtilLibrary.Application.CellTranslation;

namespace HMIGuiLibrary.Usercontrols.Panels {
    public partial class LogsOverviewUC : UserControl {

        public LogsOverviewUC() {
            InitializeComponent();

            CellSetup.LanguageChangedEvent += LoadTranslation;

            LoadTranslation(null, EventArgs.Empty);
            Load();
        }

        private void Load() {
            lbLogs.ItemsSource = Logger.Logs;
            iudKeepLogs.Value = Logger.KeepLogs;
        }

        private void LoadTranslation(object? sender, EventArgs e) {
            lblKeepLinesHeader.Content = Translate.ApplyCore("KEEP_LINES") + ":";
            btnExportLogs.Content = Translate.ApplyCore("EXPORT_LOGS");
        }

        private void OnLoaded(object sender, RoutedEventArgs e) {
            if (Window.GetWindow(this) != null) Window.GetWindow(this).Closing += OnClosing;
        }

        private void OnClosing(object? sender, CancelEventArgs e) {
            CellSetup.LanguageChangedEvent -= LoadTranslation;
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
    }
}
