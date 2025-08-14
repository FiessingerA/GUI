using HMIUtilLibrary.Application;
using HMIUtilLibrary.Datatypes.Enums;
using System.ComponentModel;
using System.Windows;
using Translate = HMIUtilLibrary.Application.CellTranslation;

namespace HMIGuiLibrary.Customcontrols {
    public class TranslatedWindow : Window {

        public string TranslationKeyTitle {
            get { return (string)GetValue(KeyProperty); }
            set {
                SetValue(KeyProperty, value);
                SetValue(TitleProperty, GetTranslation());
            }
        }

        public ETranslationSource TranslationSourceTitle {
            get { return (ETranslationSource)GetValue(SourceProperty); }
            set {
                SetValue(SourceProperty, value);
                SetValue(TitleProperty, GetTranslation());
            }
        }

        static TranslatedWindow() {
            DefaultStyleKeyProperty.OverrideMetadata(typeof(TranslatedWindow), new FrameworkPropertyMetadata(typeof(TranslatedWindow)));
        }

        public static readonly DependencyProperty KeyProperty = DependencyProperty.Register("TranslationKeyTitle", typeof(string), typeof(TranslatedWindow), new PropertyMetadata("", TranslationKeyChanged));
        public static readonly DependencyProperty SourceProperty = DependencyProperty.Register("TranslationSourceTitle", typeof(ETranslationSource), typeof(TranslatedWindow), new PropertyMetadata(ETranslationSource.Undefined));
        protected static void TranslationKeyChanged(DependencyObject obj, DependencyPropertyChangedEventArgs args) {
            if (obj is TranslatedWindow t) t.SetValue(ContentProperty, t.GetTranslation());
        }

        public TranslatedWindow() : base() {
            Closing += OnClosing;
            CellSetup.LanguageChangedEvent += LoadTranslation;
        }

        private void OnClosing(object? sender, CancelEventArgs e) {
            CellSetup.LanguageChangedEvent -= LoadTranslation;
        }

        private void LoadTranslation(object? sender, EventArgs e) {
            SetValue(ContentProperty, GetTranslation());
        }

        private string GetTranslation() {
            return Translate.Instance.Apply(TranslationKeyTitle, TranslationSourceTitle);
        }
    }
}
