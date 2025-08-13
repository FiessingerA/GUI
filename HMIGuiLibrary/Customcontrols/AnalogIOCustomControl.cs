using HMIUtilLibrary.IO;
using System.Security.Policy;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Input;
using Xceed.Wpf.Toolkit;
using System.ComponentModel;
using HMIUtilLibrary.Logging;

namespace HMIGuiLibrary.Customcontrols {
    public class AnalogIOCustomControl : DoubleUpDown, INotifyPropertyChanged {

        public ICommand IncreaseAnalogValueCommand { get; }
        public ICommand DecreaseAnalogValueCommand { get; }


        static AnalogIOCustomControl() {
            DefaultStyleKeyProperty.OverrideMetadata(typeof(AnalogIOCustomControl), new FrameworkPropertyMetadata(typeof(AnalogIOCustomControl)));

        }

        public AnalogIOCustomControl() {
            IncreaseAnalogValueCommand = new RelayCommand(_ => IncreaseAnalogValue(), _ => IsEnabled);
            DecreaseAnalogValueCommand = new RelayCommand(_ => DecreaseAnalogValue(), _ => IsEnabled);
        }

        private void IncreaseAnalogValue() {
            if (AnalogValue + Increment <= Maximum)
                AnalogValue += Increment;
            Logger.LogError($"{AnalogValue}");
        }

        private void DecreaseAnalogValue() {
            if (AnalogValue - Increment >= Minimum)
                AnalogValue -= Increment;
        }

        public class RelayCommand : ICommand {
            private readonly Action<object> _execute;
            private readonly Predicate<object> _canExecute;

            public RelayCommand(Action<object> execute, Predicate<object> canExecute = null) {
                _execute = execute;
                _canExecute = canExecute;
            }

            public bool CanExecute(object parameter) => _canExecute == null || _canExecute(parameter);
            public void Execute(object parameter) => _execute(parameter);
            public event EventHandler CanExecuteChanged {
                add { CommandManager.RequerySuggested += value; }
                remove { CommandManager.RequerySuggested -= value; }
            }
        }

        public double Increment {
            get { return (double)GetValue(IncrementProperty); }
            set { SetValue(IncrementProperty, value); }
        }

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

        public event PropertyChangedEventHandler PropertyChanged;
        protected virtual void OnPropertyChanged(string propertyName)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }

        private void OnIncrease() {
            if (this.Value + this.Increment <= this.Maximum) {
                this.Value = this.Value + this.Increment;
            }
        }
    }
}