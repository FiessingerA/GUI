using System.Windows;
using Translate = HMIUtilLibrary.Application.CellTranslation;

namespace HMIGuiLibrary.Windows {
    public partial class StringInputBoxWindow : Window {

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

        public StringInputBoxWindow(string title, string text, string default_value) {
            InitializeComponent();

            LoadTranslation(title, text);
            tbInput.Text = default_value;
        }

        private void LoadTranslation(string title, string text) {
            Title = title;
            lblText.Content = text;
            btnApply.Content = Translate.ApplyCore("APPLY");
            btnCancel.Content = Translate.ApplyCore("CANCEL");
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
