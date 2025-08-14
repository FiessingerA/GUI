using HMIUtilLibrary.Application;
using HMIUtilLibrary.Datatypes.Enums;
using System.ComponentModel;
using System.Windows;
using System.Windows.Controls;
using Translate = HMIUtilLibrary.Application.CellTranslation;

namespace HMIGuiLibrary.Customcontrols {
    public class TwoStateCustomControl : CheckBox {
        static TwoStateCustomControl() {
            DefaultStyleKeyProperty.OverrideMetadata(typeof(TwoStateCustomControl), new FrameworkPropertyMetadata(typeof(TwoStateCustomControl)));
        }

        public string DisplayName {
            get { return (string)GetValue(DisplayNameProperty); }
            set { SetValue(DisplayNameProperty, value); }
        }

        public string OnText {
            get { return (string)GetValue(OnTextProperty); }
            set { SetValue(OnTextProperty, value); }
        }

        public string OffText {
            get { return (string)GetValue(OffTextProperty); }
            set { SetValue(OffTextProperty, value); }
        }

        public string TranslationKeyDisplayName {
            get { return (string)GetValue(KeyDisplayNameProperty); }
            set {
                SetValue(KeyDisplayNameProperty, value);
                SetValue(DisplayNameProperty, GetTranslationDisplayName());
            }
        }

        public ETranslationSource TranslationSourceDisplayName {
            get { return (ETranslationSource)GetValue(SourceDisplayNameProperty); }
            set {
                SetValue(SourceDisplayNameProperty, value);
                SetValue(DisplayNameProperty, GetTranslationDisplayName());
            }
        }

        public string TranslationKeyOn {
            get { return (string)GetValue(KeyOnProperty); }
            set { SetValue(OnTextProperty, GetTranslationOn()); }
        }

        public ETranslationSource TranslationSourceOn {
            get { return (ETranslationSource)GetValue(SourceOnProperty); }
            set {
                SetValue(SourceOnProperty, value);
                SetValue(OnTextProperty, GetTranslationOn());
            }
        }

        public string TranslationKeyOff {
            get { return (string)GetValue(KeyOffProperty); }
            set { SetValue(OffTextProperty, GetTranslationOff()); }
        }

        public ETranslationSource TranslationSourceOff {
            get { return (ETranslationSource)GetValue(SourceOffProperty); }
            set {
                SetValue(SourceOffProperty, value);
                SetValue(OffTextProperty, GetTranslationOff());
            }
        }

        public static readonly DependencyProperty DisplayNameProperty = DependencyProperty.Register("DisplayName", typeof(string), typeof(TwoStateCustomControl), new PropertyMetadata(""));
        public static readonly DependencyProperty OnTextProperty = DependencyProperty.Register("OnText", typeof(string), typeof(TwoStateCustomControl), new PropertyMetadata("On"));
        public static readonly DependencyProperty OffTextProperty = DependencyProperty.Register("OffText", typeof(string), typeof(TwoStateCustomControl), new PropertyMetadata("Off"));

        public static readonly DependencyProperty KeyDisplayNameProperty = DependencyProperty.Register("TranslationKeyDisplayName", typeof(string), typeof(TwoStateCustomControl), new PropertyMetadata("", TranslationKeyDisplayNameChanged));
        public static readonly DependencyProperty SourceDisplayNameProperty = DependencyProperty.Register("TranslationSourceDisplayName", typeof(ETranslationSource), typeof(TwoStateCustomControl), new PropertyMetadata(ETranslationSource.Undefined));
        public static readonly DependencyProperty KeyOnProperty = DependencyProperty.Register("TranslationKeyOn", typeof(string), typeof(TwoStateCustomControl), new PropertyMetadata("", TranslationKeyOnChanged));
        public static readonly DependencyProperty SourceOnProperty = DependencyProperty.Register("TranslationSourceOn", typeof(ETranslationSource), typeof(TwoStateCustomControl), new PropertyMetadata(ETranslationSource.Undefined));
        public static readonly DependencyProperty KeyOffProperty = DependencyProperty.Register("TranslationKeyOff", typeof(string), typeof(TwoStateCustomControl), new PropertyMetadata("", TranslationKeyOffChanged));
        public static readonly DependencyProperty SourceOffProperty = DependencyProperty.Register("TranslationSourceOff", typeof(ETranslationSource), typeof(TwoStateCustomControl), new PropertyMetadata(ETranslationSource.Undefined));

        protected static void TranslationKeyDisplayNameChanged(DependencyObject obj, DependencyPropertyChangedEventArgs args) {
            if (obj is TwoStateCustomControl t) t.SetValue(DisplayNameProperty, t.GetTranslationOn());
        }

        protected static void TranslationKeyOnChanged(DependencyObject obj, DependencyPropertyChangedEventArgs args) {
            if (obj is TwoStateCustomControl t) t.SetValue(OnTextProperty, t.GetTranslationOn());
        }

        protected static void TranslationKeyOffChanged(DependencyObject obj, DependencyPropertyChangedEventArgs args) {
            if (obj is TwoStateCustomControl t) t.SetValue(OffTextProperty, t.GetTranslationOff());
        }

        public TwoStateCustomControl() {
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
            SetValue(DisplayNameProperty, GetTranslationDisplayName());
            SetValue(OnTextProperty, GetTranslationOn());
            SetValue(OffTextProperty, GetTranslationOff());
        }

        private string GetTranslationDisplayName() {
            return Translate.Instance.Apply(TranslationKeyDisplayName, TranslationSourceDisplayName);
        }

        private string GetTranslationOn() {
            return Translate.Instance.Apply(TranslationKeyOn, TranslationSourceOn);
        }

        private string GetTranslationOff() {
            return Translate.Instance.Apply(TranslationKeyOff, TranslationSourceOff);
        }
    }
}
