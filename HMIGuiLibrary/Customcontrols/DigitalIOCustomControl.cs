using HMIUtilLibrary.Application;
using HMIUtilLibrary.Datatypes.Enums;
using HMIUtilLibrary.IO;
using System.ComponentModel;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using Translate = HMIUtilLibrary.Application.CellTranslation;

namespace HMIGuiLibrary.Customcontrols {
    public class DigitalIOCustomControl : CheckBox {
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

        public ETranslationSource TranslationSourceDisplayName {
            get { return (ETranslationSource)GetValue(SourceDisplayNameProperty); }
            set {
                SetValue(SourceDisplayNameProperty, value);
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

        public ETranslationSource TranslationSourceApplicationName {
            get { return (ETranslationSource)GetValue(SourceApplicationNameProperty); }
            set {
                SetValue(SourceApplicationNameProperty, value);
                SetValue(ApplicationNameProperty, GetTranslationApplicationName());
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

        public string TranslationKeySimulated {
            get { return (string)GetValue(KeySimulatedProperty); }
            set {
                SetValue(KeySimulatedProperty, value);
                SetValue(SimulatedTextProperty, GetTranslationSimulated());
            }
        }

        public ETranslationSource TranslationSourceSimulated {
            get { return (ETranslationSource)GetValue(SourceSimulatedProperty); }
            set {
                SetValue(SourceSimulatedProperty, value);
                SetValue(SimulatedTextProperty, GetTranslationSimulated());
            }
        }

        public static readonly DependencyProperty IsSimulatedProperty = DependencyProperty.Register("IsSimulated", typeof(bool), typeof(DigitalIOCustomControl), new PropertyMetadata(false));
        public static readonly DependencyProperty IsOutputProperty = DependencyProperty.Register("IsOutput", typeof(bool), typeof(DigitalIOCustomControl), new PropertyMetadata(false));
        public static readonly DependencyProperty DisplayNameProperty = DependencyProperty.Register("DisplayName", typeof(string), typeof(DigitalIOCustomControl), new PropertyMetadata(""));
        public static readonly DependencyProperty ApplicationNameProperty = DependencyProperty.Register("ApplicationName", typeof(string), typeof(DigitalIOCustomControl), new PropertyMetadata(""));
        public static readonly DependencyProperty OnTextProperty = DependencyProperty.Register("OnText", typeof(string), typeof(DigitalIOCustomControl), new PropertyMetadata("On"));
        public static readonly DependencyProperty OffTextProperty = DependencyProperty.Register("OffText", typeof(string), typeof(DigitalIOCustomControl), new PropertyMetadata("Off"));
        public static readonly DependencyProperty SimulatedTextProperty = DependencyProperty.Register("SimulatedText", typeof(string), typeof(DigitalIOCustomControl), new PropertyMetadata("Simulated"));

        public static readonly DependencyProperty KeyDisplayNameProperty = DependencyProperty.Register("TranslationKeyDisplayName", typeof(string), typeof(DigitalIOCustomControl), new PropertyMetadata("", TranslationKeyDisplayNameChanged));
        public static readonly DependencyProperty SourceDisplayNameProperty = DependencyProperty.Register("TranslationSourceDisplayName", typeof(ETranslationSource), typeof(DigitalIOCustomControl), new PropertyMetadata(ETranslationSource.DoNotTranslate));
        public static readonly DependencyProperty KeyApplicationNameProperty = DependencyProperty.Register("TranslationKeyApplicationName", typeof(string), typeof(DigitalIOCustomControl), new PropertyMetadata("", TranslationKeyApplicationNameChanged));
        public static readonly DependencyProperty SourceApplicationNameProperty = DependencyProperty.Register("TranslationSourceApplicationName", typeof(ETranslationSource), typeof(DigitalIOCustomControl), new PropertyMetadata(ETranslationSource.Undefined));
        public static readonly DependencyProperty KeyOnProperty = DependencyProperty.Register("TranslationKeyOn", typeof(string), typeof(DigitalIOCustomControl), new PropertyMetadata("", TranslationKeyOnChanged));
        public static readonly DependencyProperty SourceOnProperty = DependencyProperty.Register("TranslationSourceOn", typeof(ETranslationSource), typeof(DigitalIOCustomControl), new PropertyMetadata(ETranslationSource.Undefined));
        public static readonly DependencyProperty KeyOffProperty = DependencyProperty.Register("TranslationKeyOff", typeof(string), typeof(DigitalIOCustomControl), new PropertyMetadata("", TranslationKeyOffChanged));
        public static readonly DependencyProperty SourceOffProperty = DependencyProperty.Register("TranslationSourceOff", typeof(ETranslationSource), typeof(DigitalIOCustomControl), new PropertyMetadata(ETranslationSource.Undefined));
        public static readonly DependencyProperty KeySimulatedProperty = DependencyProperty.Register("TranslationKeySimulated", typeof(string), typeof(DigitalIOCustomControl), new PropertyMetadata("", TranslationKeySimulatedChanged));
        public static readonly DependencyProperty SourceSimulatedProperty = DependencyProperty.Register("TranslationSourceSimulated", typeof(ETranslationSource), typeof(DigitalIOCustomControl), new PropertyMetadata(ETranslationSource.Undefined));

        protected static void TranslationKeyDisplayNameChanged(DependencyObject obj, DependencyPropertyChangedEventArgs args) {
            if (obj is DigitalIOCustomControl t) t.SetValue(DisplayNameProperty, t.GetTranslationOn());
        }

        protected static void TranslationKeyApplicationNameChanged(DependencyObject obj, DependencyPropertyChangedEventArgs args) {
            if (obj is DigitalIOCustomControl t) t.SetValue(ApplicationNameProperty, t.GetTranslationOff());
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

        public DigitalIOCustomControl() {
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
            SetValue(ApplicationNameProperty, GetTranslationApplicationName());
            SetValue(OnTextProperty, GetTranslationOn());
            SetValue(OffTextProperty, GetTranslationOff());
            SetValue(SimulatedTextProperty, GetTranslationSimulated());
        }

        private string GetTranslationDisplayName() {
            return Translate.Instance.Apply(TranslationKeyDisplayName, TranslationSourceDisplayName);
        }

        private string GetTranslationApplicationName() {
            return Translate.Instance.Apply(TranslationKeyApplicationName, TranslationSourceApplicationName);
        }

        private string GetTranslationOn() {
            return Translate.Instance.Apply(TranslationKeyOn, TranslationSourceOn);
        }

        private string GetTranslationOff() {
            return Translate.Instance.Apply(TranslationKeyOff, TranslationSourceOff);
        }

        private string GetTranslationSimulated() {
            return Translate.Instance.Apply(TranslationKeySimulated, TranslationSourceSimulated);
        }

        public void Bind(DigitalIO dio) {
            BindingOperations.SetBinding(this, IsSimulatedProperty, new Binding() { Source = dio, Path = new PropertyPath("Simulated"), Mode = BindingMode.OneWay });
            BindingOperations.SetBinding(this, IsOutputProperty, new Binding() { Source = dio, Path = new PropertyPath("IsOutput"), Mode = BindingMode.OneWay });
            BindingOperations.SetBinding(this, IsEnabledProperty, new Binding() { Source = dio, Path = new PropertyPath("IsSwitchable"), Mode = BindingMode.OneWay });
            BindingOperations.SetBinding(this, IsCheckedProperty, new Binding() { Source = dio, Path = new PropertyPath("DigitalValueTrigger"), Mode = BindingMode.TwoWay });

            TranslationKeyDisplayName = dio.DisplayName;
            TranslationSourceDisplayName = ETranslationSource.DoNotTranslate;
            TranslationKeyApplicationName = dio.ApplicationName.Key!;
        }
    }
}
