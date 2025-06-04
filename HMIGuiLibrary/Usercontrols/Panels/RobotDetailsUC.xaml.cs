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

namespace HMIGuiLibrary.Usercontrols.Panels {

    public partial class RobotDetailsUC : UserControl, INotifyParentPropertyChanged {

        public event PropertyChangedEventHandler? PropertyChanged;
        private bool powering_on = false;

        public IRobotController? Controller { get; private set; }
        public TranslateableProperty TranslatedHeaderStatus { get; private set; }
        public TranslateableProperty TranslatedHeaderPose { get; private set; }
        public TranslateableProperty TranslatedHeaderJoints { get; private set; }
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

        public RobotDetailsUC() {
            InitializeComponent();

            CellSetup.LicenceCheckLazy(false);

            tbDisplayName.IsEnabled = false;
            tbId.IsEnabled = false;
            ucPose.SetEditable(false);
            ucConfig.SetEditable(false);
            ucJoints.SetEditable(false);

            TranslatedHeaderStatus = new TranslateableProperty("STATUS", this, nameof(TranslatedHeaderStatus), false);
            TranslatedHeaderPose = new TranslateableProperty("POSE", this, nameof(TranslatedHeaderPose), false);
            TranslatedHeaderJoints = new TranslateableProperty("JOINTS", this, nameof(TranslatedHeaderJoints), false);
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

            lblSpeedSliderHeader.Content = Translate.ApplyCore("SPEED") + " (%):";

            CellSetup.LanguageChangedEvent += LoadTranslation;

            LoadTranslation(null, EventArgs.Empty);
            Load();
        }

        private void Load() {
            cbReferenceFrame.ItemsSource = CellSetup.Frames;
            cbReferenceFrame.SelectedIndex = 0;
        }

        private void LoadTranslation(object? sender, EventArgs e) {
            lblDisplayNameHeader.Content = Translate.ApplyCore("DISPLAY_NAME") + ":";
            lblIDHeader.Content = Translate.ApplyCore("ID") + ":";
            lblCurrentJointsHeader.Content = Translate.ApplyCore("CURRENT_JOINTS") + ":";
            lblCurrentTCPInRefFrameHeader.Content = Translate.ApplyCore("CURRENT_TCP_IN_REF_FRAME");
            lblConfigHeader.Content = Translate.ApplyCore("CURRENT_CONFIG") + ":";
            lblErrorCodeHeader.Content = Translate.ApplyCore("ERROR_CODE") + ":";
            btnClearError.Content = Translate.ApplyCore("CLEAR_ERROR");
            btnPowerOn.Content = powering_on ? Translate.ApplyCore("POWERING_ON") : Translate.ApplyCore("POWER_ON");
            btnCopyPose.Content = Translate.ApplyCore("COPY");
            btnCopyJoints.Content = Translate.ApplyCore("COPY");
            if (Controller != null) tbDisplayName.Text = Controller.DisplayName.Text;
        }

        private void OnLoaded(object sender, RoutedEventArgs e) {
            if (Window.GetWindow(this) != null) Window.GetWindow(this).Closing += OnClosing;
        }

        public void SetRobotController(IRobotController controller) {
            if (CellSetup.LicenceCheckLazy(false)) {
                Controller = controller;
                if (Controller != null) {
                    tbDisplayName.Text = Controller.DisplayName.Text;
                    tbId.Text = Controller.Id;
                    btnClearError.Visibility = Controller.CanClearErrors ? Visibility.Visible : Visibility.Collapsed;
                    btnPowerOn.Visibility = Controller.CanPowerOn ? Visibility.Visible : Visibility.Collapsed;
                    lblConfigHeader.Visibility = Controller.ProvidesConfig ? Visibility.Visible : Visibility.Collapsed;
                    ucConfig.Visibility = Controller.ProvidesConfig ? Visibility.Visible : Visibility.Collapsed;
                    Controller.RobotStateUpdatedEvent += Controller_RobotStateUpdatedEvent;
                    BindingOperations.SetBinding(sldSpeed, Slider.ValueProperty, new Binding() { Source = controller, Path = new PropertyPath("SpeedScalePercent"), Mode = BindingMode.TwoWay });
                }
            }
        }

        private void Controller_RobotStateUpdatedEvent(object? sender, EventArgs e) {
            if (Controller != null) {
                this.Dispatcher.Invoke(new Action(() => {
                    tsMode.IsChecked = Controller.Mode == RobotMode.Auto;
                    tsMotorsState.IsChecked = Controller.MotorOn;
                    tsMotionPossibleState.IsChecked = Controller.MotionPossible;
                    tsMotionState.IsChecked = Controller.InMotion;
                    tsEMStop.IsChecked = Controller.EStopped;

                    if (Controller.World != null && Controller.TCP != null) {
                        if (cbReferenceFrame.SelectedItem != null && cbReferenceFrame.SelectedItem is Frame) {
                            ucPose.SetFrom(CellSetup.CalculateTotalTransform((Frame)cbReferenceFrame.SelectedItem, Controller.TCP));
                        }
                    }

                    ucJoints.SetFrom(Controller.Joints);
                    ucConfig.SetFrom(Controller.CurrentConfig);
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
            PropertyChangedEventHandler? handler = PropertyChanged;
            if (handler != null) {
                handler(this, new PropertyChangedEventArgs(property_name));
            }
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

        private void btnCopyPose_Click(object sender, RoutedEventArgs e) {
            if (Controller != null) {
                Pose pose = CellSetup.CalculateTotalTransform((Frame)cbReferenceFrame.SelectedItem, Controller.TCP);
                string str = "new Pose(" + pose.ToCopyString() + ")";
                Clipboard.SetText(str);
            }
        }

        private void btnCopyJoints_Click(object sender, RoutedEventArgs e) {
            if (Controller != null) {
                Clipboard.SetText("new Joints6R(" + Controller.Joints.ToCopyString() + ")");
            }
        }
    }
}
