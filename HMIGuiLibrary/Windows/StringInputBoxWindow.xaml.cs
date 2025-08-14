using HMIGuiLibrary.Customcontrols;
using System.Windows;

namespace HMIGuiLibrary.Windows {
    public partial class StringInputBoxWindow : TranslatedWindow {

        public bool Applied { get; private set; } = false;

        public string? Input {
            get {
                if (Applied) {
                    return tbInput.Text;
                } else {
                    return null;
                }
            }
        }

        public StringInputBoxWindow(string translation_key_title, string translation_key_text, string default_value) {
            InitializeComponent();

            TranslationKeyTitle = translation_key_title;
            lblText.TranslationKey = translation_key_text;
            tbInput.Text = default_value;
        }

        private void btnCancel_Click(object sender, RoutedEventArgs e) {
            Close();
        }

        private void btnConfirm_Click(object sender, RoutedEventArgs e) {
            Applied = true;
            Close();
        }
    }
}
