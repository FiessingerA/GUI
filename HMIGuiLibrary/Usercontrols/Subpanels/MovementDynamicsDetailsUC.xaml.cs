using HMIUtilLibrary.Application;
using HMIUtilLibrary.Datatypes.Cell;
using System.ComponentModel;
using System.Windows;
using System.Windows.Controls;
using Translate = HMIUtilLibrary.Application.CellTranslation;

namespace HMIGuiLibrary.Usercontrols.Subpanels {

    public partial class MovementDynamicsDetailsUC : UserControl {
        public MovementDynamicsDetailsUC() {
            InitializeComponent();

            CellSetup.LicenceCheckLazy(false);

            CellSetup.LanguageChangedEvent += LoadTranslation;

            LoadTranslation(null, EventArgs.Empty);
        }

        private void LoadTranslation(object? sender, EventArgs e) {
            lblDisplayNameHeader.Content = Translate.ApplyCore("DISPLAY_NAME") + ":";
            lblIDHeader.Content = Translate.ApplyCore("ID") + ":";
            lblLinMovements.Content = Translate.ApplyCore("LIN_MOVEMENTS") + ":";
            lblPtPMovements.Content = Translate.ApplyCore("PTP_MOVEMENTS") + ":";
            lblPercent.Content = Translate.ApplyCore("PERCENT_OF_MAX") + ":";
            lblSpeedCartMMpSHeader.Content = Translate.ApplyCore("TRANSLATORY_SPEED") + " (mm/s):";
            lblSpeedCartDegpSHeader.Content = Translate.ApplyCore("ROTATORY_SPEED") + " (deg/s):*";
            lblSpeedJointsDegpSHeader.Content = Translate.ApplyCore("SPEED") + " (deg/s):";
            lblSpeedPercentHeader.Content = Translate.ApplyCore("SPEED") + " (%):";
            lblAccelerationCartMMpS2Header.Content = Translate.ApplyCore("ACCELERATION") + " (mm/s²):";
            lblAccelerationJointsDegpS2Header.Content = Translate.ApplyCore("ACCELERATION") + " (deg/s²):";
            lblAccelerationPercentHeader.Content = Translate.ApplyCore("ACCELERATION") + " (%):";
            lblBlendingMMHeader.Content = Translate.ApplyCore("BLENDING") + " (mm):";
            lblBlendingDegHeader.Content = Translate.ApplyCore("BLENDING") + " (deg):*";
            lblBlendingPercentHeader.Content = Translate.ApplyCore("BLENDING") + " (%):";
            lblWarningMovementParameters.Content = Translate.ApplyCore("WARNING_MOVEMENT_PARAMETERS");
            lblInfoPureRotations.Content = "* " + Translate.ApplyCore("TOOLTIP_PURE_ROTATION");
        }

        private void OnLoaded(object sender, RoutedEventArgs e) {
            if (Window.GetWindow(this) != null) Window.GetWindow(this).Closing += OnClosing;
        }

        public void SetFrom(MovementDynamics? md) {
            if (md != null) {
                tbDisplayName.Text = md.DisplayName.Text;
                tbId.Text = md.Id;
                dudSpeedCartMMpS.Value = md.SpeedCartesianMMpS;
                dudSpeedCartDegpS.Value = md.SpeedCartesianDegpS;
                dudSpeedJointsDegpS.Value = md.SpeedJointsDegpS;
                dudSpeedPercent.Value = md.SpeedPercent / 100.0;
                dudAccCartMMpS2.Value = md.AccCartesianMMpS2;
                dudAccJointsDegpS2.Value = md.AccJointsDegpS2;
                dudAccPercent.Value = md.AccPercent / 100.0;
                dudBlendingMM.Value = md.BlendingMM;
                dudBlendingDeg.Value = md.BlendingDeg;
                dudBlendingPercent.Value = md.BlendingPercent / 100.0;
                Visibility = Visibility.Visible;
            } else {
                tbDisplayName.Text = "";
                tbId.Text = "";

                dudSpeedCartMMpS.Value = 50.0;
                dudSpeedCartDegpS.Value = 10.0;
                dudSpeedJointsDegpS.Value = 10.0;
                dudSpeedPercent.Value = 0.1;
                dudAccCartMMpS2.Value = 100.0;
                dudAccJointsDegpS2.Value = 100.0;
                dudAccPercent.Value = 0.5;
                dudBlendingMM.Value = 0.0;
                dudBlendingDeg.Value = 0.0;
                dudBlendingPercent.Value = 0.0;

                Visibility = Visibility.Hidden;
            }
        }

        public void SetEditable(bool editable) {
            tbDisplayName.IsEnabled = false;
            tbId.IsEnabled = false;
            dudSpeedCartMMpS.IsEnabled = editable;
            dudSpeedCartDegpS.IsEnabled = editable;
            dudSpeedJointsDegpS.IsEnabled = editable;
            dudSpeedPercent.IsEnabled = editable;
            dudAccCartMMpS2.IsEnabled = editable;
            dudAccJointsDegpS2.IsEnabled = editable;
            dudAccPercent.IsEnabled = editable;
            dudBlendingMM.IsEnabled = editable;
            dudBlendingDeg.IsEnabled = editable;
            dudBlendingPercent.IsEnabled = editable;
        }

        public void SetTo(MovementDynamics? md) {
            if (md != null) {
                md.SpeedCartesianMMpS = dudSpeedCartMMpS.Value != null ? (double)dudSpeedCartMMpS.Value : 50.0;
                md.SpeedCartesianDegpS = dudSpeedCartDegpS.Value != null ? (double)dudSpeedCartDegpS.Value : 10.0;
                md.SpeedJointsDegpS = dudSpeedCartDegpS.Value != null ? (double)dudSpeedCartDegpS.Value : 10.0;
                md.SpeedPercent = dudSpeedPercent.Value != null ? 100.0 * (double)dudSpeedPercent.Value : 0.1;
                md.AccCartesianMMpS2 = dudAccCartMMpS2.Value != null ? 100.0 * (double)dudAccCartMMpS2.Value : 100.0;
                md.AccJointsDegpS2 = dudAccJointsDegpS2.Value != null ? 100.0 * (double)dudAccJointsDegpS2.Value : 100.0;
                md.AccPercent = dudAccPercent.Value != null ? 100.0 * (double)dudAccPercent.Value : 0.5;
                md.BlendingMM = dudBlendingMM.Value != null ? 100.0 * (double)dudBlendingMM.Value : 0.0;
                md.BlendingDeg = dudBlendingDeg.Value != null ? 100.0 * (double)dudBlendingDeg.Value : 0.0;
                md.BlendingPercent = dudBlendingPercent.Value != null ? 100.0 * (double)dudBlendingPercent.Value : 0.0;
            }
        }

        private void OnClosing(object? sender, CancelEventArgs e) {
            CellSetup.LanguageChangedEvent -= LoadTranslation;
        }
    }
}
