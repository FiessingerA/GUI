using HMIUtilLibrary.Application;
using HMIUtilLibrary.IO;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Media;
using Translate = HMIUtilLibrary.Application.CellTranslation;

namespace HMIGuiLibrary.Customcontrols {
    public class DigitalIOCustomControl : CheckBox, IDisposable {
        static DigitalIOCustomControl() {
            DefaultStyleKeyProperty.OverrideMetadata(typeof(DigitalIOCustomControl), new FrameworkPropertyMetadata(typeof(DigitalIOCustomControl)));
        }

        public bool IsSimulated {
            get { return (bool)GetValue(IsSimulatedProperty); }
            set { SetValue(IsSimulatedProperty, value); }
        }

        public bool IsOutput {
            get { return (bool)GetValue(IsOutputProperty); }
            set { SetValue(IsOutputProperty, value); }
        }

        public string DisplayName {
            get { return (string)GetValue(DisplayNameProperty); }
            set { SetValue(DisplayNameProperty, value); }
        }

        public string ApplicationName {
            get { return (string)GetValue(ApplicationNameProperty); }
            set { SetValue(ApplicationNameProperty, value); }
        }

        public string OnText {
            get { return (string)GetValue(OnTextProperty); }
            set { SetValue(OnTextProperty, value); }
        }

        public string OffText {
            get { return (string)GetValue(OffTextProperty); }
            set { SetValue(OffTextProperty, value); }
        }

        public string SimulatedText {
            get { return (string)GetValue(SimulatedTextProperty); }
            set { SetValue(SimulatedTextProperty, value); }
        }

        public string TranslationKeyDisplayName {
            get { return (string)GetValue(KeyDisplayNameProperty); }
            set {
                SetValue(KeyDisplayNameProperty, value);
                SetValue(DisplayNameProperty, GetTranslationDisplayName());
            }
        }

        public string TranslationKeyApplicationName {
            get { return (string)GetValue(KeyApplicationNameProperty); }
            set {
                SetValue(KeyApplicationNameProperty, value);
                SetValue(ApplicationNameProperty, GetTranslationApplicationName());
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

        public string TranslationKeySimulated {
            get { return (string)GetValue(KeySimulatedProperty); }
            set {
                SetValue(KeySimulatedProperty, value);
                SetValue(SimulatedTextProperty, GetTranslationSimulated());
            }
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

        public Brush SimulatedBackground {
            get { return (Brush)GetValue(SimulatedBackgroundProperty); }
            set { SetValue(SimulatedBackgroundProperty, value); }
        }

        public Brush SimulatedForeground {
            get { return (Brush)GetValue(SimulatedForegroundProperty); }
            set { SetValue(SimulatedForegroundProperty, value); }
        }

        public Brush SimulatedBorder {
            get { return (Brush)GetValue(SimulatedBorderProperty); }
            set { SetValue(SimulatedBorderProperty, value); }
        }

        public Brush DisabledForeground {
            get { return (Brush)GetValue(DisabledForegroundProperty); }
            set { SetValue(DisabledForegroundProperty, value); }
        }

        public static readonly DependencyProperty IsSimulatedProperty = DependencyProperty.Register("IsSimulated", typeof(bool), typeof(DigitalIOCustomControl), new PropertyMetadata(false));
        public static readonly DependencyProperty IsOutputProperty = DependencyProperty.Register("IsOutput", typeof(bool), typeof(DigitalIOCustomControl), new PropertyMetadata(false));
        public static readonly DependencyProperty DisplayNameProperty = DependencyProperty.Register("DisplayName", typeof(string), typeof(DigitalIOCustomControl), new PropertyMetadata(""));
        public static readonly DependencyProperty ApplicationNameProperty = DependencyProperty.Register("ApplicationName", typeof(string), typeof(DigitalIOCustomControl), new PropertyMetadata(""));
        public static readonly DependencyProperty OnTextProperty = DependencyProperty.Register("OnText", typeof(string), typeof(DigitalIOCustomControl), new PropertyMetadata("On"));
        public static readonly DependencyProperty OffTextProperty = DependencyProperty.Register("OffText", typeof(string), typeof(DigitalIOCustomControl), new PropertyMetadata("Off"));
        public static readonly DependencyProperty SimulatedTextProperty = DependencyProperty.Register("SimulatedText", typeof(string), typeof(DigitalIOCustomControl), new PropertyMetadata("Simulated"));

        public static readonly DependencyProperty KeyDisplayNameProperty = DependencyProperty.Register("TranslationKeyDisplayName", typeof(string), typeof(DigitalIOCustomControl), new PropertyMetadata("", TranslationKeyDisplayNameChanged));
        public static readonly DependencyProperty KeyApplicationNameProperty = DependencyProperty.Register("TranslationKeyApplicationName", typeof(string), typeof(DigitalIOCustomControl), new PropertyMetadata("", TranslationKeyApplicationNameChanged));
        public static readonly DependencyProperty KeyOnProperty = DependencyProperty.Register("TranslationKeyOn", typeof(string), typeof(DigitalIOCustomControl), new PropertyMetadata("[$ON]", TranslationKeyOnChanged));
        public static readonly DependencyProperty KeyOffProperty = DependencyProperty.Register("TranslationKeyOff", typeof(string), typeof(DigitalIOCustomControl), new PropertyMetadata("[$OFF]", TranslationKeyOffChanged));
        public static readonly DependencyProperty KeySimulatedProperty = DependencyProperty.Register("TranslationKeySimulated", typeof(string), typeof(DigitalIOCustomControl), new PropertyMetadata("[$SIMULATED]", TranslationKeySimulatedChanged));

        public static readonly DependencyProperty StaticBorderProperty = DependencyProperty.Register("StaticBorder", typeof(Brush), typeof(DigitalIOCustomControl), new PropertyMetadata());
        public static readonly DependencyProperty MouseOverBorderProperty = DependencyProperty.Register("MouseOverBorder", typeof(Brush), typeof(DigitalIOCustomControl), new PropertyMetadata());

        public static readonly DependencyProperty UncheckedBackgroundProperty = DependencyProperty.Register("UncheckedBackground", typeof(Brush), typeof(DigitalIOCustomControl), new PropertyMetadata());
        public static readonly DependencyProperty UncheckedForegroundProperty = DependencyProperty.Register("UncheckedForeground", typeof(Brush), typeof(DigitalIOCustomControl), new PropertyMetadata());

        public static readonly DependencyProperty CheckedBackgroundProperty = DependencyProperty.Register("CheckedBackground", typeof(Brush), typeof(DigitalIOCustomControl), new PropertyMetadata());
        public static readonly DependencyProperty CheckedForegroundProperty = DependencyProperty.Register("CheckedForeground", typeof(Brush), typeof(DigitalIOCustomControl), new PropertyMetadata());

        public static readonly DependencyProperty NullBackgroundProperty = DependencyProperty.Register("NullBackground", typeof(Brush), typeof(DigitalIOCustomControl), new PropertyMetadata());
        public static readonly DependencyProperty NullForegroundProperty = DependencyProperty.Register("NullForeground", typeof(Brush), typeof(DigitalIOCustomControl), new PropertyMetadata());

        public static readonly DependencyProperty SimulatedBackgroundProperty = DependencyProperty.Register("SimulatedBackground", typeof(Brush), typeof(DigitalIOCustomControl), new PropertyMetadata());
        public static readonly DependencyProperty SimulatedForegroundProperty = DependencyProperty.Register("SimulatedForeground", typeof(Brush), typeof(DigitalIOCustomControl), new PropertyMetadata());
        public static readonly DependencyProperty SimulatedBorderProperty = DependencyProperty.Register("SimulatedBorder", typeof(Brush), typeof(DigitalIOCustomControl), new PropertyMetadata());

        public static readonly DependencyProperty DisabledForegroundProperty = DependencyProperty.Register("DisabledForeground", typeof(Brush), typeof(DigitalIOCustomControl), new PropertyMetadata());

        protected static void TranslationKeyDisplayNameChanged(DependencyObject obj, DependencyPropertyChangedEventArgs args) {
            if (obj is DigitalIOCustomControl t) t.SetValue(DisplayNameProperty, t.GetTranslationDisplayName());
        }

        protected static void TranslationKeyApplicationNameChanged(DependencyObject obj, DependencyPropertyChangedEventArgs args) {
            if (obj is DigitalIOCustomControl t) t.SetValue(ApplicationNameProperty, t.GetTranslationApplicationName());
        }

        protected static void TranslationKeyOnChanged(DependencyObject obj, DependencyPropertyChangedEventArgs args) {
            if (obj is DigitalIOCustomControl t) t.SetValue(OnTextProperty, t.GetTranslationOn());
        }

        protected static void TranslationKeyOffChanged(DependencyObject obj, DependencyPropertyChangedEventArgs args) {
            if (obj is DigitalIOCustomControl t) t.SetValue(OffTextProperty, t.GetTranslationOff());
        }

        protected static void TranslationKeySimulatedChanged(DependencyObject obj, DependencyPropertyChangedEventArgs args) {
            if (obj is DigitalIOCustomControl t) t.SetValue(SimulatedTextProperty, t.GetTranslationSimulated());
        }

        public DigitalIOCustomControl() : base() {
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
            SetValue(ApplicationNameProperty, GetTranslationApplicationName());
            SetValue(OnTextProperty, GetTranslationOn());
            SetValue(OffTextProperty, GetTranslationOff());
            SetValue(SimulatedTextProperty, GetTranslationSimulated());
        }

        private string GetTranslationDisplayName() {
            return Translate.Instance.Apply(TranslationKeyDisplayName);
        }

        private string GetTranslationApplicationName() {
            return Translate.Instance.Apply(TranslationKeyApplicationName);
        }

        private string GetTranslationOn() {
            return Translate.Instance.Apply(TranslationKeyOn);
        }

        private string GetTranslationOff() {
            return Translate.Instance.Apply(TranslationKeyOff);
        }

        private string GetTranslationSimulated() {
            return Translate.Instance.Apply(TranslationKeySimulated);
        }

        public void Bind(DigitalIO dio, bool translate_display_name = false) {
            BindingOperations.SetBinding(this, IsSimulatedProperty, new Binding() { Source = dio, Path = new PropertyPath("Simulated"), Mode = BindingMode.OneWay });
            BindingOperations.SetBinding(this, IsOutputProperty, new Binding() { Source = dio, Path = new PropertyPath("IsOutput"), Mode = BindingMode.OneWay });
            BindingOperations.SetBinding(this, IsEnabledProperty, new Binding() { Source = dio, Path = new PropertyPath("IsSwitchable"), Mode = BindingMode.OneWay });
            BindingOperations.SetBinding(this, IsCheckedProperty, new Binding() { Source = dio, Path = new PropertyPath("DigitalValueTrigger"), Mode = BindingMode.TwoWay });

            TranslationKeyDisplayName = (!translate_display_name ? "~" : "") + dio.DisplayName;
            TranslationKeyApplicationName = dio.ApplicationName.Key!;
        }
    }
}
