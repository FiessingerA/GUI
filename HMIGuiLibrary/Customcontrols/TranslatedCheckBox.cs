using HMIUtilLibrary.Application;
using HMIUtilLibrary.Datatypes.Enums;
using System.ComponentModel;
using System.Windows;
using System.Windows.Controls;
using Translate = HMIUtilLibrary.Application.CellTranslation;

namespace HMIGuiLibrary.Customcontrols {
    public class TranslatedCheckBox : CheckBox {

        public string TranslationKey {
            get { return (string)GetValue(KeyProperty); }
            set {
                SetValue(KeyProperty, value);
                SetValue(ContentProperty, GetTranslation());
            }
        }

        public ETranslationSource TranslationSource {
            get { return (ETranslationSource)GetValue(SourceProperty); }
            set {
                SetValue(SourceProperty, value);
                SetValue(ContentProperty, GetTranslation());
            }
        }

        static TranslatedCheckBox() {
            DefaultStyleKeyProperty.OverrideMetadata(typeof(TranslatedCheckBox), new FrameworkPropertyMetadata(typeof(TranslatedCheckBox)));
        }

        public static readonly DependencyProperty KeyProperty = DependencyProperty.Register("TranslationKey", typeof(string), typeof(TranslatedCheckBox), new PropertyMetadata("", TranslationKeyChanged));
        public static readonly DependencyProperty SourceProperty = DependencyProperty.Register("TranslationSource", typeof(ETranslationSource), typeof(TranslatedCheckBox), new PropertyMetadata(ETranslationSource.Undefined));

        protected static void TranslationKeyChanged(DependencyObject obj, DependencyPropertyChangedEventArgs args) {
            if (obj is TranslatedCheckBox t) t.SetValue(ContentProperty, t.GetTranslation());
        }

        public TranslatedCheckBox() {
            Loaded += OnLoaded;
            CellSetup.LanguageChangedEvent += LoadTranslation;
        }

        private void OnLoaded(object sender, RoutedEventArgs e) {
            if (Window.GetWindow(this) != null) Window.GetWindow(this).Closing += OnClosing;
        }

        private void OnClosing(object? sender, CancelEventArgs e) {
            Loaded -= OnLoaded;
            CellSetup.LanguageChangedEvent -= LoadTranslation;
        }

        private void LoadTranslation(object? sender, EventArgs e) {
            SetValue(ContentProperty, GetTranslation());
        }

        private string GetTranslation() {
            return Translate.Instance.Apply(TranslationKey, TranslationSource);
        }
    }
}
