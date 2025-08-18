using HMIUtilLibrary.IO;
using System.Windows;
using System.Windows.Data;
using Xceed.Wpf.Toolkit;

namespace HMIGuiLibrary.Customcontrols {
    internal class AnalogDoubleUpDown : DoubleUpDown {

        static AnalogDoubleUpDown() {
            DefaultStyleKeyProperty.OverrideMetadata(typeof(AnalogDoubleUpDown), new FrameworkPropertyMetadata(typeof(AnalogDoubleUpDown)));
        }

        public bool IsOutput {
            get { return (bool)GetValue(IsOutputProperty); }
            set { SetValue(IsOutputProperty, value); }
        }

        public bool IsSimulated {
            get { return (bool)GetValue(IsSimulatedProperty); }
            set { SetValue(IsSimulatedProperty, value); }
        }

        public string SimulatedText {
            get { return (string)GetValue(SimulatedTextProperty); }
            set { SetValue(SimulatedTextProperty, value); }
        }

        public string DisplayName {
            get { return (string)GetValue(DisplayNameProperty); }
            set { SetValue(DisplayNameProperty, value); }
        }

        public string ApplicationName {
            get { return (string)GetValue(ApplicationNameProperty); }
            set { SetValue(ApplicationNameProperty, value); }
        }

        public static readonly DependencyProperty IsOutputProperty = DependencyProperty.Register("IsOutput", typeof(bool), typeof(AnalogDoubleUpDown), new PropertyMetadata(false));
        public static readonly DependencyProperty IsSimulatedProperty = DependencyProperty.Register("IsSimulated", typeof(bool), typeof(AnalogDoubleUpDown), new PropertyMetadata(false));
        public static readonly DependencyProperty SimulatedTextProperty = DependencyProperty.Register("SimulatedText", typeof(string), typeof(AnalogDoubleUpDown), new PropertyMetadata("Simulated"));
        public static readonly DependencyProperty DisplayNameProperty = DependencyProperty.Register("DisplayName", typeof(string), typeof(AnalogDoubleUpDown), new PropertyMetadata(""));
        public static readonly DependencyProperty ApplicationNameProperty = DependencyProperty.Register("ApplicationName", typeof(string), typeof(AnalogDoubleUpDown), new PropertyMetadata(""));

        public void Bind(DigitalIO dio) {
            BindingOperations.SetBinding(this, IsOutputProperty, new Binding() { Source = dio, Path = new PropertyPath("IsOutput"), Mode = BindingMode.OneWay });
            BindingOperations.SetBinding(this, IsSimulatedProperty, new Binding() { Source = dio, Path = new PropertyPath("Simulated"), Mode = BindingMode.OneWay });
            BindingOperations.SetBinding(this, DisplayNameProperty, new Binding() { Source = dio, Path = new PropertyPath("DisplayName"), Mode = BindingMode.OneWay });
            BindingOperations.SetBinding(this, ApplicationNameProperty, new Binding() { Source = dio, Path = new PropertyPath("ApplicationName"), Mode = BindingMode.OneWay });
        }
    }
}
