using HMIUtilLibrary.IO;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;

namespace HMIGuiLibrary.Customcontrols {
    public class AnalogIOCustomControl : CheckBox {
        static AnalogIOCustomControl() {
            DefaultStyleKeyProperty.OverrideMetadata(typeof(AnalogIOCustomControl), new FrameworkPropertyMetadata(typeof(AnalogIOCustomControl)));
        }


        public double AnalogValue {
            get { return (double)GetValue(AnalogValueProperty); }
            set { SetValue(AnalogValueProperty, value); }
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


        public static readonly DependencyProperty DoubleValueProperty = DependencyProperty.Register("IsSimulated", typeof(bool), typeof(DigitalIOCustomControl), new PropertyMetadata(false));


        DependencyProperty.Register(nameof(DoubleValue), typeof(double), typeof(AnalogIOCustomControl),
        new FrameworkPropertyMetadata(default(double), FrameworkPropertyMetadataOptions.BindsTwoWayByDefault));





        public static readonly DependencyProperty IsSimulatedProperty = DependencyProperty.Register("IsSimulated", typeof(bool), typeof(DigitalIOCustomControl), new PropertyMetadata(false));
        public static readonly DependencyProperty IsOutputProperty = DependencyProperty.Register("IsOutput", typeof(bool), typeof(DigitalIOCustomControl), new PropertyMetadata(false));
        public static readonly DependencyProperty DisplayNameProperty = DependencyProperty.Register("DisplayName", typeof(string), typeof(DigitalIOCustomControl), new PropertyMetadata(""));
        public static readonly DependencyProperty ApplicationNameProperty = DependencyProperty.Register("ApplicationName", typeof(string), typeof(DigitalIOCustomControl), new PropertyMetadata(""));
        public static readonly DependencyProperty OnTextProperty = DependencyProperty.Register("OnText", typeof(string), typeof(DigitalIOCustomControl), new PropertyMetadata("On"));
        public static readonly DependencyProperty OffTextProperty = DependencyProperty.Register("OffText", typeof(string), typeof(DigitalIOCustomControl), new PropertyMetadata("Off"));
        public static readonly DependencyProperty SimulatedTextProperty = DependencyProperty.Register("SimulatedText", typeof(string), typeof(DigitalIOCustomControl), new PropertyMetadata("Simulated"));

        public void Bind(AnalogIO aio) {
            BindingOperations.SetBinding(this, IsSimulatedProperty, new Binding() { Source = aio, Path = new PropertyPath("Simulated"), Mode = BindingMode.OneWay });
            BindingOperations.SetBinding(this, IsOutputProperty, new Binding() { Source = aio, Path = new PropertyPath("IsOutput"), Mode = BindingMode.OneWay });
            BindingOperations.SetBinding(this, IsEnabledProperty, new Binding() { Source = aio, Path = new PropertyPath("IsSwitchable"), Mode = BindingMode.OneWay });
            BindingOperations.SetBinding(this, IsCheckedProperty, new Binding() { Source = aio, Path = new PropertyPath("DigitalValueTrigger"), Mode = BindingMode.TwoWay });
            BindingOperations.SetBinding(this, DisplayNameProperty, new Binding() { Source = aio, Path = new PropertyPath("DisplayName"), Mode = BindingMode.OneWay });
            BindingOperations.SetBinding(this, ApplicationNameProperty, new Binding() { Source = aio, Path = new PropertyPath("ApplicationName"), Mode = BindingMode.OneWay });
        }
    }
}