using HMIUtilLibrary.Application;
using System.ComponentModel;
using System.Windows;
using System.Windows.Controls;
using Translate = HMIUtilLibrary.Application.CellTranslation;

namespace HMIGuiLibrary.Customcontrols {
    public class TranslatedTextBlock : TextBlock, IDisposable {

        public string TranslationKey {
            get { return (string)GetValue(KeyProperty); }
            set {
                SetValue(KeyProperty, value);
                SetValue(TextProperty, GetTranslation());
            }
        }

        static TranslatedTextBlock() {
            DefaultStyleKeyProperty.OverrideMetadata(typeof(TranslatedTextBlock), new FrameworkPropertyMetadata(typeof(TranslatedTextBlock)));
        }

        public static readonly DependencyProperty KeyProperty = DependencyProperty.Register("TranslationKey", typeof(string), typeof(TranslatedTextBlock), new PropertyMetadata("", TranslationKeyChanged));
        protected static void TranslationKeyChanged(DependencyObject obj, DependencyPropertyChangedEventArgs args) {
            if (obj is TranslatedTextBlock t) t.SetValue(TextProperty, t.GetTranslation());
        }

        public TranslatedTextBlock() : base() {
            Loaded += OnLoaded;
            CellSetup.LanguageChangedEvent += LoadTranslation;
        }

        private void OnLoaded(object sender, RoutedEventArgs e) {
            if (Window.GetWindow(this) != null) Window.GetWindow(this).Closing += OnClosing;
        }

        private void OnClosing(object? sender, CancelEventArgs e) {
            Dispose();
        }

        private void LoadTranslation(object? sender, EventArgs e) {
            SetValue(TextProperty, GetTranslation());
        }

        private string GetTranslation() {
            return Translate.Instance.Apply(TranslationKey);
        }

        public void Dispose() {
            Loaded -= OnLoaded;
            CellSetup.LanguageChangedEvent -= LoadTranslation;
        }
    }
}
