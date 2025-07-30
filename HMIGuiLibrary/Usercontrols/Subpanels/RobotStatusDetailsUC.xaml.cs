using HMIUtilLibrary.Application;
using HMIUtilLibrary.Datatypes.Basic;
using HMIUtilLibrary.Datatypes.Interfaces;
using HMIUtilLibrary.Robots;
using System.ComponentModel;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Threading;
using Frame = HMIUtilLibrary.Datatypes.Cell.Frame;
using Translate = HMIUtilLibrary.Application.CellTranslation;

namespace HMIGuiLibrary.Usercontrols.Subpanels {

    public partial class RobotStatusDetailsUC : UserControl, INotifyChildPropertyChanged {

        public event PropertyChangedEventHandler? PropertyChanged;
        private bool powering_on = false;

        public IRobotController? Controller { get; private set; }

        /// </summary>
        public TranslateableProperty TranslatedAuto { get; private set; }
        public TranslateableProperty TranslatedManual { get; private set; }
        public TranslateableProperty TranslatedMode { get; private set; }
        public TranslateableProperty TranslatedOn { get; private set; }
        public TranslateableProperty TranslatedOff { get; private set; }
        public TranslateableProperty TranslatedMotorsState { get; private set; }
        public TranslateableProperty TranslatedReady { get; private set; }
        public TranslateableProperty TranslatedHold { get; private set; }
        public TranslateableProperty TranslatedMotionPossibleState { get; private set; }
        public TranslateableProperty TranslatedInMotion { get; private set; }
        public TranslateableProperty TranslatedStandstill { get; private set; }
        public TranslateableProperty TranslatedMotionState { get; private set; }
        public TranslateableProperty TranslatedEMStopState { get; private set; }
        public TranslateableProperty TranslatedPressed { get; private set; }
        public TranslateableProperty TranslatedReleased { get; private set; }

        public RobotStatusDetailsUC() {
            InitializeComponent();

            CellSetup.LicenceCheckLazy(false);
            TranslatedAuto = new TranslateableProperty("AUTO", this, nameof(TranslatedAuto), false);
            TranslatedManual = new TranslateableProperty("MANUAL", this, nameof(TranslatedManual), false);
            TranslatedMode = new TranslateableProperty("MODE", this, nameof(TranslatedMode), false);
            TranslatedOn = new TranslateableProperty("ON", this, nameof(TranslatedOn), false);
            TranslatedOff = new TranslateableProperty("OFF", this, nameof(TranslatedOff), false);
            TranslatedMotorsState = new TranslateableProperty("MOTORS_STATE", this, nameof(TranslatedMotorsState), false);
            TranslatedReady = new TranslateableProperty("READY", this, nameof(TranslatedReady), false);
            TranslatedHold = new TranslateableProperty("HOLD", this, nameof(TranslatedHold), false);
            TranslatedMotionPossibleState = new TranslateableProperty("MOTION_POSSIBLE", this, nameof(TranslatedMotionPossibleState), false);
            TranslatedInMotion = new TranslateableProperty("IN_MOTION", this, nameof(TranslatedInMotion), false);
            TranslatedStandstill = new TranslateableProperty("STANDSTILL", this, nameof(TranslatedStandstill), false);
            TranslatedMotionState = new TranslateableProperty("MOTION_STATE", this, nameof(TranslatedMotionState), false);
            TranslatedEMStopState = new TranslateableProperty("EM_STOP_STATE", this, nameof(TranslatedEMStopState), false);
            TranslatedPressed = new TranslateableProperty("PRESSED", this, nameof(TranslatedPressed), false);
            TranslatedReleased = new TranslateableProperty("RELEASED", this, nameof(TranslatedReleased), false);

            CellSetup.LanguageChangedEvent += LoadTranslation;

            LoadTranslation(null, EventArgs.Empty);
            Load();
        }

        private void Load() {
        }

        private void LoadTranslation(object? sender, EventArgs e) {
            lblSpeedSliderHeader.Content = Translate.ApplyCore("SPEED") + " (%):";
            lblErrorCodeHeader.Content = Translate.ApplyCore("ERROR_CODE") + ":";
            btnClearError.Content = Translate.ApplyCore("CLEAR_ERROR");
            btnPowerOn.Content = powering_on ? Translate.ApplyCore("POWERING_ON") : Translate.ApplyCore("POWER_ON");
        }

        private void OnLoaded(object sender, RoutedEventArgs e) {
            if (Window.GetWindow(this) != null) Window.GetWindow(this).Closing += OnClosing;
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
                this.Dispatcher.Invoke(new Action(() => {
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

        private void OnClosing(object? sender, CancelEventArgs e) {
            if (Controller != null) Controller.RobotStateUpdatedEvent -= Controller_RobotStateUpdatedEvent;
            CellSetup.LanguageChangedEvent -= LoadTranslation;
            BindingOperations.ClearBinding(sldSpeed, Slider.ValueProperty);
        }

        /// <inheritdoc/>
        public void OnPropertyChanged(string property_name) {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(property_name));
        }

        private void ClearError_Click(object sender, RoutedEventArgs e) {
            if (Controller != null) {
                Controller.ClearError();
            }
        }

        private void PowerOn_Click(object sender, RoutedEventArgs e) {
            if (Controller != null) {
                btnPowerOn.Content = Translate.ApplyCore("POWERING_ON");
                powering_on = true;
                Task.Factory.StartNew(() => {
                    Controller.PowerOn();
                    powering_on = false;
                    this.Dispatcher.Invoke(new Action(() => {
                        btnPowerOn.Content = Translate.ApplyCore("POWER_ON");
                    }), DispatcherPriority.Normal);
                });
            }
        }
    }
}