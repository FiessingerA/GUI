using HMIUtilLibrary.Application;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using Translate = HMIUtilLibrary.Application.CellTranslation;

namespace HMIGuiLibrary.Customcontrols {
    public class TwoStateCustomControl : CheckBox, IDisposable {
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

        public string TranslationKeyOn {
            get { return (string)GetValue(KeyOnProperty); }
            set { SetValue(OnTextProperty, GetTranslationOn()); }
        }

        public string TranslationKeyOff {
            get { return (string)GetValue(KeyOffProperty); }
            set { SetValue(OffTextProperty, GetTranslationOff()); }
        }

        public Brush StaticBorder {
            get { return (Brush)GetValue(StaticBorderProperty); }
            set { SetValue(StaticBorderProperty, value); }
        }

        public Brush MouseOverBorder {
            get { return (Brush)GetValue(MouseOverBorderProperty); }
            set { SetValue(MouseOverBorderProperty, value); }
        }

        public Brush UncheckedBackground {
            get { return (Brush)GetValue(UncheckedBackgroundProperty); }
            set { SetValue(UncheckedBackgroundProperty, value); }
        }

        public Brush UncheckedForeground {
            get { return (Brush)GetValue(UncheckedForegroundProperty); }
            set { SetValue(UncheckedForegroundProperty, value); }
        }

        public Brush CheckedBackground {
            get { return (Brush)GetValue(CheckedBackgroundProperty); }
            set { SetValue(CheckedBackgroundProperty, value); }
        }

        public Brush CheckedForeground {
            get { return (Brush)GetValue(CheckedForegroundProperty); }
            set { SetValue(CheckedForegroundProperty, value); }
        }

        public Brush NullBackground {
            get { return (Brush)GetValue(NullBackgroundProperty); }
            set { SetValue(NullBackgroundProperty, value); }
        }

        public Brush NullForeground {
            get { return (Brush)GetValue(NullForegroundProperty); }
            set { SetValue(NullForegroundProperty, value); }
        }

        public static readonly DependencyProperty DisplayNameProperty = DependencyProperty.Register("DisplayName", typeof(string), typeof(TwoStateCustomControl), new PropertyMetadata(""));
        public static readonly DependencyProperty OnTextProperty = DependencyProperty.Register("OnText", typeof(string), typeof(TwoStateCustomControl), new PropertyMetadata("On"));
        public static readonly DependencyProperty OffTextProperty = DependencyProperty.Register("OffText", typeof(string), typeof(TwoStateCustomControl), new PropertyMetadata("Off"));

        public static readonly DependencyProperty KeyDisplayNameProperty = DependencyProperty.Register("TranslationKeyDisplayName", typeof(string), typeof(TwoStateCustomControl), new PropertyMetadata("", TranslationKeyDisplayNameChanged));
        public static readonly DependencyProperty KeyOnProperty = DependencyProperty.Register("TranslationKeyOn", typeof(string), typeof(TwoStateCustomControl), new PropertyMetadata("[$ON]", TranslationKeyOnChanged));
        public static readonly DependencyProperty KeyOffProperty = DependencyProperty.Register("TranslationKeyOff", typeof(string), typeof(TwoStateCustomControl), new PropertyMetadata("[$OFF]", TranslationKeyOffChanged));

        public static readonly DependencyProperty StaticBorderProperty = DependencyProperty.Register("StaticBorder", typeof(Brush), typeof(TwoStateCustomControl), new PropertyMetadata());
        public static readonly DependencyProperty MouseOverBorderProperty = DependencyProperty.Register("MouseOverBorder", typeof(Brush), typeof(TwoStateCustomControl), new PropertyMetadata());

        public static readonly DependencyProperty UncheckedBackgroundProperty = DependencyProperty.Register("UncheckedBackground", typeof(Brush), typeof(TwoStateCustomControl), new PropertyMetadata());
        public static readonly DependencyProperty UncheckedForegroundProperty = DependencyProperty.Register("UncheckedForeground", typeof(Brush), typeof(TwoStateCustomControl), new PropertyMetadata());

        public static readonly DependencyProperty CheckedBackgroundProperty = DependencyProperty.Register("CheckedBackground", typeof(Brush), typeof(TwoStateCustomControl), new PropertyMetadata());
        public static readonly DependencyProperty CheckedForegroundProperty = DependencyProperty.Register("CheckedForeground", typeof(Brush), typeof(TwoStateCustomControl), new PropertyMetadata());

        public static readonly DependencyProperty NullBackgroundProperty = DependencyProperty.Register("NullBackground", typeof(Brush), typeof(TwoStateCustomControl), new PropertyMetadata());
        public static readonly DependencyProperty NullForegroundProperty = DependencyProperty.Register("NullForeground", typeof(Brush), typeof(TwoStateCustomControl), new PropertyMetadata());

        protected static void TranslationKeyDisplayNameChanged(DependencyObject obj, DependencyPropertyChangedEventArgs args) {
            if (obj is TwoStateCustomControl t) t.SetValue(DisplayNameProperty, t.GetTranslationDisplayName());
        }

        protected static void TranslationKeyOnChanged(DependencyObject obj, DependencyPropertyChangedEventArgs args) {
            if (obj is TwoStateCustomControl t) t.SetValue(OnTextProperty, t.GetTranslationOn());
        }

        protected static void TranslationKeyOffChanged(DependencyObject obj, DependencyPropertyChangedEventArgs args) {
            if (obj is TwoStateCustomControl t) t.SetValue(OffTextProperty, t.GetTranslationOff());
        }

        public TwoStateCustomControl() : base() {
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
            SetValue(DisplayNameProperty, GetTranslationDisplayName());
            SetValue(OnTextProperty, GetTranslationOn());
            SetValue(OffTextProperty, GetTranslationOff());
        }

        private string GetTranslationDisplayName() {
            return Translate.Instance.Apply(TranslationKeyDisplayName);
        }

        private string GetTranslationOn() {
            return Translate.Instance.Apply(TranslationKeyOn);
        }

        private string GetTranslationOff() {
            return Translate.Instance.Apply(TranslationKeyOff);
        }
    }
}
