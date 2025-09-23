using HMIGuiLibrary.Elements;
using HMIUtilLibrary.Application;
using HMIUtilLibrary.Datatypes.Cell;
using System.Diagnostics;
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
            window_watcher.LinkListToCollection(cbLanguages, Translate.Instance.AvailableLanguages, false);

            cbLanguages.SelectedItem = Translate.Instance.CurrentLanguage;

            GitCommitInquiry.SetupForAssemblyFromType(GitCommitInquiry.ASSEMBLY_GUI_LIBRARY, GetType());

            string? tmp = GitCommitInquiry.GetCommitForAssembly(GitCommitInquiry.ASSEMBLY_UTIL_LIBRARY);
            tbCommitUtilLibrary.TranslationKey = tmp != null ? "~" + tmp : "[$UNKNOWN_COMMIT]";
            tmp = GitCommitInquiry.GetCommitForAssembly(GitCommitInquiry.ASSEMBLY_GUI_LIBRARY);
            tbCommitGuiLibrary.TranslationKey = tmp != null ? "~" + tmp : "[$UNKNOWN_COMMIT]";
            tmp = GitCommitInquiry.GetCommitForAssembly(GitCommitInquiry.ASSEMBLY_APPLICATION);
            tbCommitApplication.TranslationKey = tmp != null ? "~" + tmp : "[$UNKNOWN_COMMIT]";
        }

        private void List_SelectionChanged(object sender, SelectionChangedEventArgs e) {
            if (cbLanguages.SelectedItem is TranslationLanguage language) {
                Translate.Instance.LoadTranslation(language.LanguageCode);
            } else {
                Translate.Instance.LoadTranslation("en");
            }
        }
    }
}
