using HMIUtilLibrary.IO;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Input;
using Xceed.Wpf.Toolkit;


namespace HMIGuiLibrary.Customcontrols {
    public class AnalogIOCustomControl : DoubleUpDown {
        static AnalogIOCustomControl() {
            DefaultStyleKeyProperty.OverrideMetadata(typeof(AnalogIOCustomControl), new FrameworkPropertyMetadata(typeof(AnalogIOCustomControl)));
        }

        public ICommand IncreaseCommand { get; }








        public bool IsSimulated {
            get { return (bool)GetValue(IsSimulatedProperty); }
            set { SetValue(IsSimulatedProperty, value); }
        }

        public bool IsOutput {
            get { return (bool)GetValue(IsOutputProperty); }
            set { SetValue(IsOutputProperty, value); }
        }

        public double AnalogValue {
            get { return (double)GetValue(AnalogValueProperty); }
            set { SetValue(AnalogValueProperty, value); }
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

        public static readonly DependencyProperty IsSimulatedProperty = DependencyProperty.Register("IsSimulated", typeof(bool), typeof(AnalogIOCustomControl), new PropertyMetadata(false));
        public static readonly DependencyProperty IsOutputProperty = DependencyProperty.Register("IsOutput", typeof(bool), typeof(AnalogIOCustomControl), new PropertyMetadata(false));
        public static readonly DependencyProperty AnalogValueProperty = DependencyProperty.Register("AnalogValue", typeof(double), typeof(AnalogIOCustomControl), new PropertyMetadata(0.0));
        public static readonly DependencyProperty DisplayNameProperty = DependencyProperty.Register("DisplayName", typeof(string), typeof(AnalogIOCustomControl), new PropertyMetadata(""));
        public static readonly DependencyProperty ApplicationNameProperty = DependencyProperty.Register("ApplicationName", typeof(string), typeof(AnalogIOCustomControl), new PropertyMetadata(""));
        public static readonly DependencyProperty OnTextProperty = DependencyProperty.Register("OnText", typeof(string), typeof(AnalogIOCustomControl), new PropertyMetadata("On"));
        public static readonly DependencyProperty OffTextProperty = DependencyProperty.Register("OffText", typeof(string), typeof(AnalogIOCustomControl), new PropertyMetadata("Off"));
        public static readonly DependencyProperty SimulatedTextProperty = DependencyProperty.Register("SimulatedText", typeof(string), typeof(AnalogIOCustomControl), new PropertyMetadata("Simulated"));

        public void Bind(AnalogIO aio) {
            


            BindingOperations.SetBinding(this, IsSimulatedProperty, new Binding() { Source = aio, Path = new PropertyPath("Simulated"), Mode = BindingMode.OneWay });
            BindingOperations.SetBinding(this, IsOutputProperty, new Binding() { Source = aio, Path = new PropertyPath("IsOutput"), Mode = BindingMode.OneWay });
            BindingOperations.SetBinding(this, IsEnabledProperty, new Binding() { Source = aio, Path = new PropertyPath("IsSwitchable"), Mode = BindingMode.OneWay });
            BindingOperations.SetBinding(this, AnalogValueProperty, new Binding() { Source = aio, Path = new PropertyPath("AnalogValueTrigger"), Mode = BindingMode.TwoWay });
            BindingOperations.SetBinding(this, DisplayNameProperty, new Binding() { Source = aio, Path = new PropertyPath("DisplayName"), Mode = BindingMode.OneWay });
            BindingOperations.SetBinding(this, ApplicationNameProperty, new Binding() { Source = aio, Path = new PropertyPath("ApplicationName"), Mode = BindingMode.OneWay });
        }




        private void OnIncrease() {
            if (this.Value + this.Increment <= this.Maximum) {
                this.Value = this.Value + this.Increment;
            }
        }

        IncreaseCommand = new RelayCommand(OnIncrease);

    }
}