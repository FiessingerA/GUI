using HMIUtilLibrary.Application;
using System.ComponentModel;
using System.Windows;
using Translate = HMIUtilLibrary.Application.CellTranslation;

namespace HMIGuiLibrary.Customcontrols {
    public class TranslatedWindow : Window, IDisposable {

        public string TranslationKeyTitle {
            get { return (string)GetValue(KeyProperty); }
            set {
                SetValue(KeyProperty, value);
                SetValue(TitleProperty, GetTranslation());
            }
        }

        static TranslatedWindow() {
            DefaultStyleKeyProperty.OverrideMetadata(typeof(TranslatedWindow), new FrameworkPropertyMetadata(typeof(TranslatedWindow)));
        }

        public static readonly DependencyProperty KeyProperty = DependencyProperty.Register("TranslationKeyTitle", typeof(string), typeof(TranslatedWindow), new PropertyMetadata("", TranslationKeyChanged));

        protected static void TranslationKeyChanged(DependencyObject obj, DependencyPropertyChangedEventArgs args) {
            if (obj is TranslatedWindow t) t.SetValue(TitleProperty, t.GetTranslation());
        }

        public TranslatedWindow() : base() {
            Closing += OnClosing;
            CellSetup.LanguageChangedEvent += LoadTranslation;
        }

        private void OnClosing(object? sender, CancelEventArgs e) {
            Dispose();
        }

        private void LoadTranslation(object? sender, EventArgs e) {
            SetValue(TitleProperty, GetTranslation());
        }

        private string GetTranslation() {
            return Translate.Instance.Apply(TranslationKeyTitle);
        }

        public void Dispose() {
            Closing -= OnClosing;
            CellSetup.LanguageChangedEvent -= LoadTranslation;
        }
    }
}
