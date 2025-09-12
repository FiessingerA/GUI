using HMIGuiLibrary.Windows;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using System.Windows.Threading;
using Xceed.Wpf.Toolkit;

namespace HMIGuiLibrary.Customcontrols {

    public partial class NumPadDoubleUpDownUC : UserControl {

        public double? Value {
            get { return (double?)UpDown.GetValue(DoubleUpDown.ValueProperty); }
            set { UpDown.SetValue(DoubleUpDown.ValueProperty, value); }
        }

        public double? Increment {
            get { return (double?)UpDown.GetValue(DoubleUpDown.IncrementProperty); }
            set { UpDown.SetValue(DoubleUpDown.IncrementProperty, value); }
        }

        public double? Maximum {
            get { return (double?)UpDown.GetValue(DoubleUpDown.MaximumProperty); }
            set { UpDown.SetValue(DoubleUpDown.MaximumProperty, value); }
        }

        public double? Minimum {
            get { return (double?)UpDown.GetValue(DoubleUpDown.MinimumProperty); }
            set { UpDown.SetValue(DoubleUpDown.MinimumProperty, value); }
        }

        public string TranslationKey {
            get { return (string)GetValue(DisplayNameKeyProperty); }
            set { SetValue(DisplayNameKeyProperty, value); }
        }

        public string FormatString {
            get { return (string)UpDown.GetValue(DoubleUpDown.FormatStringProperty); }
            set { UpDown.SetValue(DoubleUpDown.FormatStringProperty, value); }
        }

        public Brush ValueBackground {
            get { return (Brush)UpDown.GetValue(DoubleUpDown.BackgroundProperty); }
            set { UpDown.SetValue(DoubleUpDown.BackgroundProperty, value); }
        }

        public Brush ValueForeground {
            get { return (Brush)UpDown.GetValue(DoubleUpDown.ForegroundProperty); }
            set { UpDown.SetValue(DoubleUpDown.ForegroundProperty, value); }
        }

        public bool ShowControls {
            get { return (bool)GetValue(ShowControlsProperty); }
            set { SetValue(ShowControlsProperty, value); }
        }

        public bool IsReadOnly {
            get { return (bool)GetValue(IsReadOnlyProperty); }
            set {
                SetValue(IsReadOnlyProperty, value);
                UpDown.SetValue(DoubleUpDown.IsReadOnlyProperty, value);
                NumpadButton.SetValue(Button.IsEnabledProperty, !value);
            }
        }

        public static readonly DependencyProperty ValueProperty = DependencyProperty.Register("Value", typeof(double?), typeof(NumPadDoubleUpDownUC), new PropertyMetadata(OnValueChanged));
        public static readonly DependencyProperty IncrementProperty = DependencyProperty.Register("Increment", typeof(double?), typeof(NumPadDoubleUpDownUC), new PropertyMetadata(OnIncrementChanged));
        public static readonly DependencyProperty MaximumProperty = DependencyProperty.Register("Maximum", typeof(double?), typeof(NumPadDoubleUpDownUC), new PropertyMetadata(OnMaximumChanged));
        public static readonly DependencyProperty MinimumProperty = DependencyProperty.Register("Minimum", typeof(double?), typeof(NumPadDoubleUpDownUC), new PropertyMetadata(OnMinimumChanged));
        public static readonly DependencyProperty DisplayNameKeyProperty = DependencyProperty.Register("TranslationKeyDisplayName", typeof(string), typeof(NumPadDoubleUpDownUC), new PropertyMetadata(""));
        public static readonly DependencyProperty FormatStringProperty = DependencyProperty.Register("FormatString", typeof(string), typeof(NumPadDoubleUpDownUC), new PropertyMetadata(OnFormatChanged));
        public static readonly DependencyProperty ValueBackgroundProperty = DependencyProperty.Register("ValueBackground", typeof(Brush), typeof(NumPadDoubleUpDownUC), new PropertyMetadata(OnValueBackgroundChanged));
        public static readonly DependencyProperty ValueForegroundProperty = DependencyProperty.Register("ValueForeground", typeof(Brush), typeof(NumPadDoubleUpDownUC), new PropertyMetadata(OnValueForegroundChanged));
        public static readonly DependencyProperty ShowControlsProperty = DependencyProperty.Register("ShowControls", typeof(bool), typeof(NumPadDoubleUpDownUC), new PropertyMetadata(true, OnShowControlsChanged));
        public static readonly DependencyProperty IsReadOnlyProperty = DependencyProperty.Register("IsReadOnly", typeof(bool), typeof(NumPadDoubleUpDownUC), new PropertyMetadata(true, OnIsReadOnlyChanged));
        public static readonly RoutedEvent ValueChangedEvent = EventManager.RegisterRoutedEvent("ValueChanged", RoutingStrategy.Bubble, typeof(RoutedPropertyChangedEventHandler<object>), typeof(NumPadDoubleUpDownUC));

        private static void OnValueChanged(DependencyObject obj, DependencyPropertyChangedEventArgs e) {
            if (obj is NumPadDoubleUpDownUC dud) dud.UpDown.SetValue(DoubleUpDown.ValueProperty, e.NewValue);
        }

        private static void OnIncrementChanged(DependencyObject obj, DependencyPropertyChangedEventArgs e) {
            if (obj is NumPadDoubleUpDownUC dud) dud.UpDown.SetValue(DoubleUpDown.IncrementProperty, e.NewValue);
        }

        private static void OnMinimumChanged(DependencyObject obj, DependencyPropertyChangedEventArgs e) {
            if (obj is NumPadDoubleUpDownUC dud) dud.UpDown.SetValue(DoubleUpDown.MinimumProperty, e.NewValue);
        }

        private static void OnMaximumChanged(DependencyObject obj, DependencyPropertyChangedEventArgs e) {
            if (obj is NumPadDoubleUpDownUC dud) dud.UpDown.SetValue(DoubleUpDown.MaximumProperty, e.NewValue);
        }

        private static void OnFormatChanged(DependencyObject obj, DependencyPropertyChangedEventArgs e) {
            if (obj is NumPadDoubleUpDownUC dud && e.NewValue is string s) dud.UpDown.SetValue(DoubleUpDown.FormatStringProperty, s);
        }

        private static void OnValueBackgroundChanged(DependencyObject obj, DependencyPropertyChangedEventArgs e) {
            if (obj is NumPadDoubleUpDownUC dud && e.NewValue is Brush b) dud.UpDown.SetValue(DoubleUpDown.BackgroundProperty, b);
        }

        private static void OnValueForegroundChanged(DependencyObject obj, DependencyPropertyChangedEventArgs e) {
            if (obj is NumPadDoubleUpDownUC dud && e.NewValue is Brush b) dud.UpDown.SetValue(DoubleUpDown.ForegroundProperty, b);
        }

        private static void OnShowControlsChanged(DependencyObject obj, DependencyPropertyChangedEventArgs e) {
            if (obj is NumPadDoubleUpDownUC dud) {
                dud.UpDown.SetValue(DoubleUpDown.ShowButtonSpinnerProperty, e.NewValue);

                if (e.NewValue is bool new_value) dud.NumpadButton.SetValue(DoubleUpDown.VisibilityProperty, new_value ? Visibility.Visible : Visibility.Collapsed);
            }
        }

        private static void OnIsReadOnlyChanged(DependencyObject obj, DependencyPropertyChangedEventArgs e) {
            if (obj is NumPadDoubleUpDownUC dud && e.NewValue is bool b) {
                dud.UpDown.SetValue(DoubleUpDown.IsReadOnlyProperty, b);
                dud.NumpadButton.SetValue(Button.IsEnabledProperty, !b);
            }
        }

        public event RoutedPropertyChangedEventHandler<object> ValueChanged {
            add { AddHandler(ValueChangedEvent, value); }
            remove { RemoveHandler(ValueChangedEvent, value); }
        }

        public NumPadDoubleUpDownUC() {
            InitializeComponent();

            UpDown.Background = ValueBackground;
            UpDown.VerticalContentAlignment = VerticalAlignment.Center;
            FormatString = "F1";
            Margin = new Thickness(2);
        }

        private void UpDown_ValueChanged(object sender, RoutedPropertyChangedEventArgs<object> e) {
            RaiseEvent(new RoutedPropertyChangedEventArgs<object>(e.OldValue, e.NewValue, ValueChangedEvent));
        }

        private void NumpadBtton_Click(object sender, RoutedEventArgs e) {
            this.Dispatcher.InvokeAsync(new Action(() => {
                NumPadDoubleWindow np_w = new NumPadDoubleWindow(TranslationKey, UpDown.Value ?? 0.0, UpDown.FormatString, UpDown.Minimum, UpDown.Maximum);
                np_w.ShowDialog();

                if (np_w.Applied) UpDown.Value = np_w.ResultValue;
            }), DispatcherPriority.Normal);
        }
    }
}
