using HMIGuiLibrary.Elements;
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
            WindowStateWatcher window_watcher = new WindowStateWatcher(this);
            window_watcher.LinkListToCollection(cbLanguages, Translate.Instance.LanguageCodes, false);

            cbLanguages.SelectedItem = Translate.Instance.CurrentLanguageCode;
        }

        private void List_SelectionChanged(object sender, SelectionChangedEventArgs e) {
            if (cbLanguages.SelectedItem is string language_code) {
                Translate.Instance.LoadTranslation(language_code);
            } else {
                Translate.Instance.LoadTranslation("en");
            }
        }
    }
}
