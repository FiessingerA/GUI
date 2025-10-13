using HMIGuiLibrary.Windows;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using System.Windows.Threading;
using Xceed.Wpf.Toolkit;

namespace HMIGuiLibrary.Customcontrols {

    public partial class NumPadAnalogIOsUpDownUC : UserControl {

        public int? Value {
            get { return (int?)UpDown.GetValue(IntegerUpDown.ValueProperty); }
            set { UpDown.SetValue(IntegerUpDown.ValueProperty, value); }
        }

        public int? Increment {
            get { return (int?)UpDown.GetValue(IntegerUpDown.IncrementProperty); }
            set { UpDown.SetValue(IntegerUpDown.IncrementProperty, value); }
        }

        public int? Maximum {
            get { return (int?)UpDown.GetValue(IntegerUpDown.MaximumProperty); }
            set { UpDown.SetValue(IntegerUpDown.MaximumProperty, value); }
        }

        public int? Minimum {
            get { return (int?)UpDown.GetValue(IntegerUpDown.MinimumProperty); }
            set { UpDown.SetValue(IntegerUpDown.MinimumProperty, value); }
        }

        public string TranslationKey {
            get { return (string)GetValue(DisplayNameKeyProperty); }
            set { SetValue(DisplayNameKeyProperty, value); }
        }

        public Brush ValueBackground {
            get { return (Brush)UpDown.GetValue(IntegerUpDown.BackgroundProperty); }
            set { UpDown.SetValue(IntegerUpDown.BackgroundProperty, value); }
        }

        public Brush ValueForeground {
            get { return (Brush)UpDown.GetValue(IntegerUpDown.ForegroundProperty); }
            set { UpDown.SetValue(IntegerUpDown.ForegroundProperty, value); }
        }

        public bool ShowControls {
            get { return (bool)GetValue(ShowControlsProperty); }
            set { SetValue(ShowControlsProperty, value); }
        }

        public bool IsReadOnly {
            get { return (bool)GetValue(IsReadOnlyProperty); }
            set {
                SetValue(IsReadOnlyProperty, value);
                UpDown.SetValue(IntegerUpDown.IsReadOnlyProperty, value);
                NumpadButton.SetValue(Button.IsEnabledProperty, !value);
            }
        }
        
        public static readonly DependencyProperty ValueProperty = DependencyProperty.Register("Value", typeof(int?), typeof(NumPadAnalogIOsUpDownUC), new PropertyMetadata(OnValueChanged));
        public static readonly DependencyProperty IncrementProperty = DependencyProperty.Register("Increment", typeof(int?), typeof(NumPadAnalogIOsUpDownUC), new PropertyMetadata(OnIncrementChanged));
        public static readonly DependencyProperty MaximumProperty = DependencyProperty.Register("Maximum", typeof(int?), typeof(NumPadAnalogIOsUpDownUC), new PropertyMetadata(OnMaximumChanged));
        public static readonly DependencyProperty MinimumProperty = DependencyProperty.Register("Minimum", typeof(int?), typeof(NumPadAnalogIOsUpDownUC), new PropertyMetadata(OnMinimumChanged));
        public static readonly DependencyProperty DisplayNameKeyProperty = DependencyProperty.Register("TranslationKeyDisplayName", typeof(string), typeof(NumPadAnalogIOsUpDownUC), new PropertyMetadata(""));
        public static readonly DependencyProperty ValueBackgroundProperty = DependencyProperty.Register("ValueBackground", typeof(Brush), typeof(NumPadAnalogIOsUpDownUC), new PropertyMetadata(OnValueBackgroundChanged));
        public static readonly DependencyProperty ValueForegroundProperty = DependencyProperty.Register("ValueForeground", typeof(Brush), typeof(NumPadAnalogIOsUpDownUC), new PropertyMetadata(OnValueForegroundChanged));
        public static readonly DependencyProperty ShowControlsProperty = DependencyProperty.Register("ShowControls", typeof(bool), typeof(NumPadAnalogIOsUpDownUC), new PropertyMetadata(true, OnShowControlsChanged));
        public static readonly DependencyProperty IsReadOnlyProperty = DependencyProperty.Register("IsReadOnly", typeof(bool), typeof(NumPadAnalogIOsUpDownUC), new PropertyMetadata(true, OnIsReadOnlyChanged));
        public static readonly RoutedEvent ValueChangedEvent = EventManager.RegisterRoutedEvent("ValueChanged", RoutingStrategy.Bubble, typeof(RoutedPropertyChangedEventHandler<object>), typeof(NumPadAnalogIOsUpDownUC));

        private static void OnValueChanged(DependencyObject obj, DependencyPropertyChangedEventArgs e) {
            if (obj is NumPadAnalogIOsUpDownUC iud) iud.UpDown.SetValue(IntegerUpDown.ValueProperty, e.NewValue);
        }

        private static void OnIncrementChanged(DependencyObject obj, DependencyPropertyChangedEventArgs e) {
            if (obj is NumPadAnalogIOsUpDownUC iud) iud.UpDown.SetValue(IntegerUpDown.IncrementProperty, e.NewValue);
        }

        private static void OnMinimumChanged(DependencyObject obj, DependencyPropertyChangedEventArgs e) {
            if (obj is NumPadAnalogIOsUpDownUC iud) iud.UpDown.SetValue(IntegerUpDown.MinimumProperty, e.NewValue);
        }

        private static void OnMaximumChanged(DependencyObject obj, DependencyPropertyChangedEventArgs e) {
            if (obj is NumPadAnalogIOsUpDownUC iud) iud.UpDown.SetValue(IntegerUpDown.MaximumProperty, e.NewValue);
        }

        private static void OnValueBackgroundChanged(DependencyObject obj, DependencyPropertyChangedEventArgs e) {
            if (obj is NumPadAnalogIOsUpDownUC iud && e.NewValue is Brush b) iud.UpDown.SetValue(IntegerUpDown.BackgroundProperty, b);
        }

        private static void OnValueForegroundChanged(DependencyObject obj, DependencyPropertyChangedEventArgs e) {
            if (obj is NumPadAnalogIOsUpDownUC iud && e.NewValue is Brush b) iud.UpDown.SetValue(IntegerUpDown.ForegroundProperty, b);
        }

        private static void OnShowControlsChanged(DependencyObject obj, DependencyPropertyChangedEventArgs e) {
            if (obj is NumPadAnalogIOsUpDownUC iud) {
                iud.UpDown.SetValue(IntegerUpDown.ShowButtonSpinnerProperty, e.NewValue);

                if (e.NewValue is bool new_value) iud.NumpadButton.SetValue(IntegerUpDown.VisibilityProperty, new_value ? Visibility.Visible : Visibility.Collapsed);
            }
        }

        private static void OnIsReadOnlyChanged(DependencyObject obj, DependencyPropertyChangedEventArgs e) {
            if (obj is NumPadAnalogIOsUpDownUC iud && e.NewValue is bool b) {
                iud.UpDown.SetValue(IntegerUpDown.IsReadOnlyProperty, b);
                iud.NumpadButton.SetValue(Button.IsEnabledProperty, !b);
            }
        }

        public event RoutedPropertyChangedEventHandler<object> ValueChanged {
            add { AddHandler(ValueChangedEvent, value); }
            remove { RemoveHandler(ValueChangedEvent, value); }
        }

        public NumPadAnalogIOsUpDownUC() {
            InitializeComponent();

            UpDown.Background = ValueBackground;
            UpDown.VerticalContentAlignment = VerticalAlignment.Center;
            Margin = new Thickness(2);
        }

        public static readonly DependencyProperty TranslationKeyApplicationNameProperty = DependencyProperty.Register("TranslationKeyApplicationName", typeof(string), typeof(NumPadAnalogIOsUpDownUC), new PropertyMetadata(string.Empty));
        public static readonly DependencyProperty TranslationKeyDisplayNameLabelProperty = DependencyProperty.Register("TranslationKeyDisplayNameLabel", typeof(string), typeof(NumPadAnalogIOsUpDownUC), new PropertyMetadata(string.Empty));
        public static readonly DependencyProperty IsInputProperty = DependencyProperty.Register("IsInput", typeof(bool), typeof(NumPadAnalogIOsUpDownUC), new PropertyMetadata(false));

        public string TranslationKeyDisplayNameLabel {
            get { return (string)GetValue(TranslationKeyDisplayNameLabelProperty); }
            set { SetValue(TranslationKeyDisplayNameLabelProperty, value); }
        }

        public string TranslationKeyApplicationName {
            get { return (string)GetValue(TranslationKeyApplicationNameProperty); }
            set { SetValue(TranslationKeyApplicationNameProperty, value); }
        }

        public bool IsInput {
            get { return (bool)GetValue(IsInputProperty); }
            set {
                SetValue(IsInputProperty, value);
            }
        }

        private void UpDown_ValueChanged(object sender, RoutedPropertyChangedEventArgs<object> e) {
            RaiseEvent(new RoutedPropertyChangedEventArgs<object>(e.OldValue, e.NewValue, ValueChangedEvent));
        }

        private void NumpadBtton_Click(object sender, RoutedEventArgs e) {
            this.Dispatcher.InvokeAsync(new Action(() => {
                NumPadIntegerWindow np_w = new NumPadIntegerWindow(TranslationKey, UpDown.Value ?? 0, UpDown.Minimum, UpDown.Maximum);
                np_w.ShowDialog();

                if (np_w.Applied) UpDown.Value = (int)np_w.ResultValue;
            }), DispatcherPriority.Normal);
        }
    }
}
