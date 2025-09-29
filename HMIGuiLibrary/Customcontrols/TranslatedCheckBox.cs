using HMIUtilLibrary.Application;
using System.Windows;
using System.Windows.Controls;
using Translate = HMIUtilLibrary.Application.CellTranslation;

namespace HMIGuiLibrary.Customcontrols {
    public class TranslatedCheckBox : ThemedCheckBox, IDisposable {

        public string TranslationKey {
            get { return (string)GetValue(KeyProperty); }
            set {
                SetValue(KeyProperty, value);
                SetValue(ContentProperty, GetTranslation());
            }
        }

        static TranslatedCheckBox() {
            DefaultStyleKeyProperty.OverrideMetadata(typeof(TranslatedCheckBox), new FrameworkPropertyMetadata(typeof(TranslatedCheckBox)));
        }

        public static readonly DependencyProperty KeyProperty = DependencyProperty.Register("TranslationKey", typeof(string), typeof(TranslatedCheckBox), new PropertyMetadata("", TranslationKeyChanged));

        protected static void TranslationKeyChanged(DependencyObject obj, DependencyPropertyChangedEventArgs args) {
            if (obj is TranslatedCheckBox t) t.SetValue(ContentProperty, t.GetTranslation());
        }

        public TranslatedCheckBox() : base() {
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
        }

        private string GetTranslation() {
            return Translate.Instance.Apply(TranslationKey);
        }
    }
}
