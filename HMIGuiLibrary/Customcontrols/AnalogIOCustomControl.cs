using HMIUtilLibrary.Application;
using HMIUtilLibrary.IO;
using System.Windows;
using System.Windows.Data;
using System.Windows.Media;
using Xceed.Wpf.Toolkit;
using Translate = HMIUtilLibrary.Application.CellTranslation;

namespace HMIGuiLibrary.Customcontrols {
    internal class AnalogIOCustomControl : DoubleUpDown, IDisposable {

        static AnalogIOCustomControl() {
            DefaultStyleKeyProperty.OverrideMetadata(typeof(AnalogIOCustomControl), new FrameworkPropertyMetadata(typeof(AnalogIOCustomControl)));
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
            set {
                SetValue(ApplicationNameProperty, value);
                SetValue(HasApplicationNameProperty, !string.IsNullOrEmpty(value));
            }
        }

        public bool HasApplicationName {
            get { return (bool)GetValue(HasApplicationNameProperty); }
            set { SetValue(HasApplicationNameProperty, value); }
        }

        public string FullName {
            get { return (string)GetValue(FullNameProperty); }
            set { SetValue(FullNameProperty, value); }
        }

        public string SimulatedText {
            get { return (string)GetValue(SimulatedTextProperty); }
            set { SetValue(SimulatedTextProperty, value); }
        }

        public string TranslationKeyDisplayName {
            get { return (string)GetValue(TranslationKeyDisplayNameProperty); }
            set {
                SetValue(TranslationKeyDisplayNameProperty, value);
                SetValue(DisplayNameProperty, GetTranslationDisplayName());
                SetValue(TranslationKeyFullNameProperty, GetTranslationFullName());
            }
        }

        public string TranslationKeyApplicationName {
            get { return (string)GetValue(TranslationKeyApplicationNameProperty); }
            set {
                SetValue(TranslationKeyApplicationNameProperty, value);
                SetValue(ApplicationNameProperty, GetTranslationApplicationName());
                SetValue(TranslationKeyFullNameProperty, GetTranslationFullName());
            }
        }

        public string TranslationKeyFullName {
            get { return (string)GetValue(TranslationKeyFullNameProperty); }
            set {
                SetValue(TranslationKeyFullNameProperty, value);
            }
        }

        public string TranslationKeySimulated {
            get { return (string)GetValue(TranslationKeySimulatedProperty); }
            set {
                SetValue(TranslationKeySimulatedProperty, value);
                SetValue(SimulatedTextProperty, GetTranslationSimulated());
            }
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

        public static readonly DependencyProperty IsOutputProperty = DependencyProperty.Register("IsOutput", typeof(bool), typeof(AnalogIOCustomControl), new PropertyMetadata(false));
        public static readonly DependencyProperty IsSimulatedProperty = DependencyProperty.Register("IsSimulated", typeof(bool), typeof(AnalogIOCustomControl), new PropertyMetadata(false));
        public static readonly DependencyProperty SimulatedTextProperty = DependencyProperty.Register("SimulatedText", typeof(string), typeof(AnalogIOCustomControl), new PropertyMetadata("Simulated"));
        public static readonly DependencyProperty DisplayNameProperty = DependencyProperty.Register("DisplayName", typeof(string), typeof(AnalogIOCustomControl), new PropertyMetadata(""));
        public static readonly DependencyProperty ApplicationNameProperty = DependencyProperty.Register("ApplicationName", typeof(string), typeof(AnalogIOCustomControl), new PropertyMetadata("", ApplicationNameChanged));
        public static readonly DependencyProperty HasApplicationNameProperty = DependencyProperty.Register("HasApplicationName", typeof(bool), typeof(AnalogIOCustomControl), new PropertyMetadata(false));
        public static readonly DependencyProperty FullNameProperty = DependencyProperty.Register("FullName", typeof(string), typeof(AnalogIOCustomControl), new PropertyMetadata(""));

        public static readonly DependencyProperty TranslationKeyDisplayNameProperty = DependencyProperty.Register("TranslationKeyDisplayName", typeof(string), typeof(AnalogIOCustomControl), new PropertyMetadata("", TranslationKeyDisplayNameChanged));
        public static readonly DependencyProperty TranslationKeyApplicationNameProperty = DependencyProperty.Register("TranslationKeyApplicationName", typeof(string), typeof(AnalogIOCustomControl), new PropertyMetadata("", TranslationKeyApplicationNameChanged));
        public static readonly DependencyProperty TranslationKeyFullNameProperty = DependencyProperty.Register("TranslationKeyFullName", typeof(string), typeof(AnalogIOCustomControl), new PropertyMetadata("", TranslationKeyFullNameChanged));
        public static readonly DependencyProperty TranslationKeySimulatedProperty = DependencyProperty.Register("TranslationKeySimulated", typeof(string), typeof(AnalogIOCustomControl), new PropertyMetadata("[$SIMULATED]", TranslationKeySimulatedChanged));

        public static readonly DependencyProperty SimulatedBackgroundProperty = DependencyProperty.Register("SimulatedBackground", typeof(Brush), typeof(AnalogIOCustomControl), new PropertyMetadata());
        public static readonly DependencyProperty SimulatedForegroundProperty = DependencyProperty.Register("SimulatedForeground", typeof(Brush), typeof(AnalogIOCustomControl), new PropertyMetadata());
        public static readonly DependencyProperty SimulatedBorderProperty = DependencyProperty.Register("SimulatedBorder", typeof(Brush), typeof(AnalogIOCustomControl), new PropertyMetadata());

        protected static void TranslationKeyDisplayNameChanged(DependencyObject obj, DependencyPropertyChangedEventArgs args) {
            if (obj is AnalogIOCustomControl t) t.SetValue(DisplayNameProperty, t.GetTranslationDisplayName());
        }

        protected static void TranslationKeyApplicationNameChanged(DependencyObject obj, DependencyPropertyChangedEventArgs args) {
            if (obj is AnalogIOCustomControl t) t.SetValue(ApplicationNameProperty, t.GetTranslationApplicationName());
        }

        protected static void TranslationKeyFullNameChanged(DependencyObject obj, DependencyPropertyChangedEventArgs args) {
            if (obj is AnalogIOCustomControl t) t.SetValue(ApplicationNameProperty, t.GetTranslationFullName());
        }

        protected static void TranslationKeySimulatedChanged(DependencyObject obj, DependencyPropertyChangedEventArgs args) {
            if (obj is AnalogIOCustomControl t) t.SetValue(SimulatedTextProperty, t.GetTranslationSimulated());
        }
        protected static void ApplicationNameChanged(DependencyObject obj, DependencyPropertyChangedEventArgs args) {
            if (obj is AnalogIOCustomControl t) t.SetValue(HasApplicationNameProperty, !string.IsNullOrEmpty(t.ApplicationName));
        }

        public AnalogIOCustomControl() : base() {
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
            SetValue(SimulatedTextProperty, GetTranslationSimulated());
        }

        private string GetTranslationDisplayName() {
            return Translate.Instance.Apply(TranslationKeyDisplayName);
        }

        private string GetTranslationApplicationName() {
            return Translate.Instance.Apply(TranslationKeyApplicationName);
        }

        private string GetTranslationFullName() {
            if (string.IsNullOrEmpty(TranslationKeyApplicationName)) {
                return Translate.Instance.Apply(TranslationKeyDisplayName);
            } else {
                return Translate.Instance.Apply(TranslationKeyDisplayName) + ": " + Translate.Instance.Apply(TranslationKeyApplicationName);
            }            
        }

        private string GetTranslationSimulated() {
            return Translate.Instance.Apply(TranslationKeySimulated);
        }

        public void Bind(AnalogIO aio, bool translate_display_name = false) {
            BindingOperations.SetBinding(this, IsOutputProperty, new Binding() { Source = aio, Path = new PropertyPath("IsOutput"), Mode = BindingMode.OneWay });
            BindingOperations.SetBinding(this, IsSimulatedProperty, new Binding() { Source = aio, Path = new PropertyPath("Simulated"), Mode = BindingMode.OneWay });
            BindingOperations.SetBinding(this, DisplayNameProperty, new Binding() { Source = aio, Path = new PropertyPath("DisplayName"), Mode = BindingMode.OneWay });
            BindingOperations.SetBinding(this, ApplicationNameProperty, new Binding() { Source = aio, Path = new PropertyPath("ApplicationName"), Mode = BindingMode.OneWay });

            TranslationKeyDisplayName = (!translate_display_name ? "~" : "") + aio.DisplayName;
            TranslationKeyApplicationName = aio.ApplicationName.Key!;
        }
    }
}
