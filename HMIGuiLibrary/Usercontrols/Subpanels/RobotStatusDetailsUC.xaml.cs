using HMIGuiLibrary.Elements;
using HMIUtilLibrary.Application;
using HMIUtilLibrary.Robots;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Threading;

namespace HMIGuiLibrary.Usercontrols.Subpanels {

    public partial class RobotStatusDetailsUC : UserControl {

        private bool powering_on = false;

        public IRobotController? Controller { get; private set; }

        public RobotStatusDetailsUC() {
            InitializeComponent();

            CellSetup.LicenceCheckLazy(false);

            Load();
        }

        private void Load() {
            WindowStateWatcher window_watcher = new WindowStateWatcher(this);
            window_watcher.SubscribeToWindowClosedEvent(OnWindowClosed);
        }

        public void SetRobotController(IRobotController controller) {
            if (CellSetup.LicenceCheckLazy(false)) {
                Controller = controller;
                if (Controller != null) {
                    btnClearError.Visibility = Controller.CanClearErrors ? Visibility.Visible : Visibility.Collapsed;
                    btnPowerOn.Visibility = Controller.CanPowerOn ? Visibility.Visible : Visibility.Collapsed;
                    Controller.RobotStateUpdatedEvent += Controller_RobotStateUpdatedEvent;
                    BindingOperations.SetBinding(sldSpeed, Slider.ValueProperty, new Binding() { Source = controller, Path = new PropertyPath("SpeedScalePercent"), Mode = BindingMode.TwoWay });
                }
            }
        }

        private void Controller_RobotStateUpdatedEvent(object? sender, EventArgs e) {
            if (Controller != null) {
                this.Dispatcher.InvokeAsync(new Action(() => {
                    tsMode.IsChecked = Controller.Mode == ERobotMode.Auto;
                    tsMotorsState.IsChecked = Controller.MotorOn;
                    tsMotionPossibleState.IsChecked = Controller.MotionPossible;
                    tsMotionState.IsChecked = Controller.InMotion;
                    tsEMStop.IsChecked = Controller.EStopped;
                    lblErrorCode.Content = Controller.ErrorCodeNumber > 0 ? Controller.ErrorCodeNumber + (!Controller.ErrorCodeString.Equals("") ? " (" + Controller.ErrorCodeString + ")" : "") : "";
                    btnClearError.IsEnabled = Controller.ErrorCodeNumber > 0 || !Controller.ErrorCodeString.Equals("");
                    btnPowerOn.IsEnabled = !(Controller.MotionPossible == true) && !powering_on && !(Controller.InError == true);
                }), DispatcherPriority.Normal);
            }
        }

        private void OnWindowClosed() {
            if (Controller != null) Controller.RobotStateUpdatedEvent -= Controller_RobotStateUpdatedEvent;
            BindingOperations.ClearBinding(sldSpeed, Slider.ValueProperty);
        }

        private void ClearError_Click(object sender, RoutedEventArgs e) {
            if (Controller != null) {
                Controller.ClearError();
            }
        }

        private void PowerOn_Click(object sender, RoutedEventArgs e) {
            if (Controller != null) {
                btnPowerOn.TranslationKey = "POWERING_ON";
                powering_on = true;
                Task.Factory.StartNew(() => {
                    Controller.PowerOn();
                    powering_on = false;
                    this.Dispatcher.InvokeAsync(new Action(() => {
                        btnPowerOn.TranslationKey = "POWER_ON";
                    }), DispatcherPriority.Normal);
                });
            }
        }
    }
}