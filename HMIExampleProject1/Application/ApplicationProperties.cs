using System.ComponentModel;
using System.Windows;
using System.Windows.Data;

namespace HMIExampleProject1.Application {
    public class ApplicationProperties : INotifyPropertyChanged {

        public event PropertyChangedEventHandler? PropertyChanged;

        // ToDo: Add new application properties, as shown in the example.
        // Reminder: Application properties need to invoke the PropertyChanged event

        /*private bool cycle_stop_request { get; set; } = false;
        public bool CycleStopRequest {

            get { return cycle_stop_request; }

            set {
                cycle_stop_request = value;
                OnPropertyChanged(nameof(CycleStopRequest));
            }
        }*/

        private void OnPropertyChanged(string property_name) {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(property_name));
        }

        public void AddBinding(string property_name, DependencyObject target, DependencyProperty dp, BindingMode mode = BindingMode.TwoWay) {
            BindingOperations.SetBinding(target, dp, new Binding() { Source = ApplicationProgram.Instance.Properties, Path = new PropertyPath(property_name), Mode = mode });
        }
    }
}
