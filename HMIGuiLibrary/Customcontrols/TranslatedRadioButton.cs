using HMIUtilLibrary.Application;
using System.ComponentModel;
using System.Windows;
using System.Windows.Controls;
using Translate = HMIUtilLibrary.Application.CellTranslation;

namespace HMIGuiLibrary.Customcontrols {
    public class TranslatedRadioButton : RadioButton, IDisposable {

        public string TranslationKey {
            get { return (string)GetValue(KeyProperty); }
            set {
                SetValue(KeyProperty, value);
                SetValue(ContentProperty, GetTranslation());
            }
        }

        static TranslatedRadioButton() {
            DefaultStyleKeyProperty.OverrideMetadata(typeof(TranslatedRadioButton), new FrameworkPropertyMetadata(typeof(TranslatedRadioButton)));
        }

        public static readonly DependencyProperty KeyProperty = DependencyProperty.Register("TranslationKey", typeof(string), typeof(TranslatedRadioButton), new PropertyMetadata("", TranslationKeyChanged));

        protected static void TranslationKeyChanged(DependencyObject obj, DependencyPropertyChangedEventArgs args) {
            if (obj is TranslatedRadioButton t) t.SetValue(ContentProperty, t.GetTranslation());
        }

        public TranslatedRadioButton() {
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
            SetValue(ContentProperty, GetTranslation());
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
