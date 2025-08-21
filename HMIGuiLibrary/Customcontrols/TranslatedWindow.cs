using HMIUtilLibrary.Application;
using System.Windows;
using Translate = HMIUtilLibrary.Application.CellTranslation;

namespace HMIGuiLibrary.Customcontrols {
    public class TranslatedWindow : Window, IDisposable {

        public string TranslationKeyTitle {
            get { return (string)GetValue(TitleKeyProperty); }
            set {
                SetValue(TitleKeyProperty, value);
                SetValue(TitleProperty, GetTranslation());
            }
        }

        static TranslatedWindow() {
            DefaultStyleKeyProperty.OverrideMetadata(typeof(TranslatedWindow), new FrameworkPropertyMetadata(typeof(TranslatedWindow)));
        }

        public static readonly DependencyProperty TitleKeyProperty = DependencyProperty.Register("TranslationKeyTitle", typeof(string), typeof(TranslatedWindow), new PropertyMetadata("", TranslationKeyChanged));

        protected static void TranslationKeyChanged(DependencyObject obj, DependencyPropertyChangedEventArgs args) {
            if (obj is TranslatedWindow t) t.SetValue(TitleProperty, t.GetTranslation());
        }

        public TranslatedWindow() : base() {
            Loaded += OnLoaded;
            Unloaded += OnUnloaded;
        }

        private void OnLoaded(object sender, RoutedEventArgs e) {
            CellSetup.LanguageChangedEvent += LoadTranslation;
            SetValue(TitleProperty, GetTranslation());
        }

        private void OnUnloaded(object sender, RoutedEventArgs e) {
            CellSetup.LanguageChangedEvent -= LoadTranslation;
        }

        private void LoadTranslation(object? sender, EventArgs e) {
            LoadTranslation();
        }

        public void Dispose() {
            Loaded -= OnLoaded;
            Unloaded -= OnUnloaded;
            CellSetup.LanguageChangedEvent -= LoadTranslation;
        }

        private void LoadTranslation() {
            SetValue(TitleProperty, GetTranslation());
        }

        private string GetTranslation() {
            return Translate.Instance.Apply(TranslationKeyTitle);
        }
    }
}
