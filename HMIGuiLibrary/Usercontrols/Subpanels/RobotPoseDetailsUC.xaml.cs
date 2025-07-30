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

    public partial class RobotPoseDetailsUC : UserControl, INotifyChildPropertyChanged {

        public event PropertyChangedEventHandler? PropertyChanged;
        private bool powering_on = false;

        public IRobotController? Controller { get; private set; }
        
        public RobotPoseDetailsUC() {
            InitializeComponent();

            CellSetup.LicenceCheckLazy(false);

            ucPose.SetEditable(false);
            ucConfig.SetEditable(false);
            CellSetup.LanguageChangedEvent += LoadTranslation;

            LoadTranslation(null, EventArgs.Empty);
            Load();
        }

        private void Load() {
            cbReferenceFrame.ItemsSource = CellSetup.Frames;
            cbReferenceFrame.SelectedIndex = 0;
        }

        private void LoadTranslation(object? sender, EventArgs e) {
            lblCurrentTCPInRefFrameHeader.Content = Translate.ApplyCore("CURRENT_TCP_IN_REF_FRAME");
            lblConfigHeader.Content = Translate.ApplyCore("CURRENT_CONFIG") + ":";
            btnCopyPose.Content = Translate.ApplyCore("COPY");
        }

        private void OnLoaded(object sender, RoutedEventArgs e) {
            if (Window.GetWindow(this) != null) Window.GetWindow(this).Closing += OnClosing;
        }

        public void SetRobotController(IRobotController controller) {
            if (CellSetup.LicenceCheckLazy(false)) {
                Controller = controller;
                if (Controller != null) {
                    lblConfigHeader.Visibility = Controller.ProvidesConfig ? Visibility.Visible : Visibility.Collapsed;
                    ucConfig.Visibility = Controller.ProvidesConfig ? Visibility.Visible : Visibility.Collapsed;
                    Controller.RobotStateUpdatedEvent += Controller_RobotStateUpdatedEvent;
                }
            }
        }

        private void Controller_RobotStateUpdatedEvent(object? sender, EventArgs e) {
            if (Controller != null) {
                this.Dispatcher.Invoke(new Action(() => {

                    if (Controller.World != null && Controller.TCP != null) {
                        if (cbReferenceFrame.SelectedItem != null && cbReferenceFrame.SelectedItem is Frame) {
                            ucPose.SetFrom(CellSetup.CalculateTotalTransform((Frame)cbReferenceFrame.SelectedItem, Controller.TCP));
                        }
                    }
                    ucConfig.SetFrom(Controller.CurrentConfig);
                }), DispatcherPriority.Normal);
            }
        }

        private void OnClosing(object? sender, CancelEventArgs e) {
            if (Controller != null) Controller.RobotStateUpdatedEvent -= Controller_RobotStateUpdatedEvent;
            CellSetup.LanguageChangedEvent -= LoadTranslation;
        }

        /// <inheritdoc/>
        public void OnPropertyChanged(string property_name) {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(property_name));
        }

        private void btnCopyPose_Click(object sender, RoutedEventArgs e) {
            if (Controller != null) {
                Pose pose = CellSetup.CalculateTotalTransform((Frame)cbReferenceFrame.SelectedItem, Controller.TCP);
                string str = "new Pose(" + pose.ToCopyString() + ")";
                Clipboard.SetText(str);
            }
        }
    }
}
