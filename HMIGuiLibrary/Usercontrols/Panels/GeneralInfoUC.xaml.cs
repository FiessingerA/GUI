using HMIUtilLibrary.Application;
using System.ComponentModel;
using System.Windows;
using System.Windows.Controls;
using Translate = HMIUtilLibrary.Application.CellTranslation;

namespace HMIGuiLibrary.Usercontrols.Panels {

    public partial class GeneralInfoUC : UserControl {

        public GeneralInfoUC() {
            InitializeComponent();

            CellSetup.LicenceCheckLazy(false);

            CellSetup.LanguageChangedEvent += LoadTranslation;

            LoadTranslation(null, EventArgs.Empty);
            Load();
        }

        private void Load() {
            cbLanguages.ItemsSource = Translate.LanguageCodes;
            cbLanguages.SelectedItem = Translate.CurrentLanguageCode;
        }

        private void LoadTranslation(object? sender, EventArgs e) {
            lblLanguageHeader.Content = Translate.ApplyCore("LANGUAGE") + ":";
        }

        private void OnLoaded(object sender, RoutedEventArgs e) {
            if (Window.GetWindow(this) != null) Window.GetWindow(this).Closing += OnClosing;
        }

        private void List_SelectionChanged(object sender, SelectionChangedEventArgs e) {
            if (CellSetup.LicenceCheckLazy(true)) {
                if (cbLanguages.SelectedItem != null && cbLanguages.SelectedItem is string) {
                    Translate.LoadTranslation((string)cbLanguages.SelectedItem);
                } else {
                    Translate.LoadTranslation("en");
                }
            }
        }

        private void OnClosing(object? sender, CancelEventArgs e) {
            CellSetup.LanguageChangedEvent -= LoadTranslation;
        }
    }
}
