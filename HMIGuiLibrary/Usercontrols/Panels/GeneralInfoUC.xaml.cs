using HMIUtilLibrary.Application;
using System.Windows.Controls;
using Translate = HMIUtilLibrary.Application.CellTranslation;

namespace HMIGuiLibrary.Usercontrols.Panels {

    public partial class GeneralInfoUC : UserControl {

        public GeneralInfoUC() {
            InitializeComponent();

            CellSetup.LicenceCheckLazy(false);
            Load();
        }

        private void Load() {
            cbLanguages.ItemsSource = Translate.Instance.LanguageCodes;
            cbLanguages.SelectedItem = Translate.Instance.CurrentLanguageCode;
        }

        private void List_SelectionChanged(object sender, SelectionChangedEventArgs e) {
            if (CellSetup.LicenceCheckLazy(true)) {
                if (cbLanguages.SelectedItem is string language_code) {
                    Translate.Instance.LoadTranslation(language_code);
                } else {
                    Translate.Instance.LoadTranslation("en");
                }
            }
        }
    }
}
