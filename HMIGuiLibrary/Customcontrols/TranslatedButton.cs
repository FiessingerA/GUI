using HMIUtilLibrary.Application;
using System.Windows;
using Translate = HMIUtilLibrary.Application.CellTranslation;

namespace HMIGuiLibrary.Customcontrols {
    public class TranslatedButton : ThemedButton, IDisposable {

        public string TranslationKey {
            get { return (string)GetValue(TranslationKeyProperty); }
            set {
                SetValue(TranslationKeyProperty, value);
                SetValue(ContentProperty, GetTranslation());
            }
        }

        public string TranslationKeyToolTip {
            get { return (string)GetValue(TranslationKeyToolTipProperty); }
            set {
                SetValue(TranslationKeyToolTipProperty, value);
                SetValue(ToolTipProperty, GetToolTipTranslation());
            }
        }

        static TranslatedButton() {
            DefaultStyleKeyProperty.OverrideMetadata(typeof(TranslatedButton), new FrameworkPropertyMetadata(typeof(TranslatedButton)));
        }

        public static readonly DependencyProperty TranslationKeyProperty = DependencyProperty.Register("TranslationKey", typeof(string), typeof(TranslatedButton), new PropertyMetadata("", TranslationKeyChanged));
        public static readonly DependencyProperty TranslationKeyToolTipProperty = DependencyProperty.Register("TranslationKeyToolTip", typeof(string), typeof(TranslatedButton), new PropertyMetadata("", TranslationKeyToolTipChanged));

        protected static void TranslationKeyChanged(DependencyObject obj, DependencyPropertyChangedEventArgs args) {
            if (obj is TranslatedButton t) t.SetValue(ContentProperty, t.GetTranslation());
        }

        protected static void TranslationKeyToolTipChanged(DependencyObject obj, DependencyPropertyChangedEventArgs args) {
            if (obj is TranslatedButton t) t.SetValue(ToolTipProperty, t.GetToolTipTranslation());
        }

        public TranslatedButton() : base() {
            Loaded += OnLoaded;
            Unloaded += OnUnloaded;
        }

        private void OnLoaded(object sender, RoutedEventArgs e) {
            CellSetup.LanguageChangedEvent += LoadTranslation;
            LoadTranslation();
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
            SetValue(ContentProperty, GetTranslation());
            SetValue(ToolTipProperty, GetToolTipTranslation());
        }

        private string GetTranslation() {
            return Translate.Instance.Apply(TranslationKey);
        }

        private string? GetToolTipTranslation() {
            string s = Translate.Instance.Apply(TranslationKeyToolTip);
            return string.IsNullOrEmpty(s) ? null : s;
        }
    }
}
