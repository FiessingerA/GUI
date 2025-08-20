using HMIUtilLibrary.Application;
using System.ComponentModel;
using System.Windows;
using System.Windows.Controls;
using Translate = HMIUtilLibrary.Application.CellTranslation;

namespace HMIGuiLibrary.Customcontrols {
    public class TranslatedTextBox : TextBox, IDisposable {

        public string TranslationKey {
            get { return (string)GetValue(KeyProperty); }
            set {
                SetValue(KeyProperty, value);
                SetValue(TextProperty, GetTranslation());
            }
        }

        static TranslatedTextBox() {
            DefaultStyleKeyProperty.OverrideMetadata(typeof(TranslatedTextBox), new FrameworkPropertyMetadata(typeof(TranslatedTextBox)));
        }

        public static readonly DependencyProperty KeyProperty = DependencyProperty.Register("TranslationKey", typeof(string), typeof(TranslatedTextBox), new PropertyMetadata("", TranslationKeyChanged));

        protected static void TranslationKeyChanged(DependencyObject obj, DependencyPropertyChangedEventArgs args) {
            if (obj is TranslatedTextBox t) t.SetValue(TextProperty, t.GetTranslation());
        }

        public TranslatedTextBox() : base() {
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
