using HMIUtilLibrary.Application;
using HMIUtilLibrary.Logging;
using System.ComponentModel;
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
    }
}
