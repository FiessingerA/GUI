using HMIGuiLibrary.Customcontrols;
using HMIUtilLibrary.Application;
using HMIUtilLibrary.Datatypes.Cell;
using System.Windows;
using System.Windows.Controls;

namespace HMIGuiLibrary.Usercontrols.Subpanels {

    public partial class MovementDynamicsDetailsUC : UserControl {

        public bool ShowUpDownControls {
            get { return (bool)GetValue(ShowUpDownControlsProperty); }
            set { SetValue(ShowUpDownControlsProperty, value); }
        }

        public static readonly DependencyProperty ShowUpDownControlsProperty = DependencyProperty.Register("ShowUpDownControls", typeof(bool), typeof(MovementDynamicsDetailsUC), new PropertyMetadata(true, OnShowUpDownControlsChanged));

        private static void OnShowUpDownControlsChanged(DependencyObject obj, DependencyPropertyChangedEventArgs e) {
            if (obj is MovementDynamicsDetailsUC mdd) {
                mdd.dudSpeedCartMMpS.SetValue(NumPadDoubleUpDownUC.ShowControlsProperty, e.NewValue);
                mdd.dudSpeedCartDegpS.SetValue(NumPadDoubleUpDownUC.ShowControlsProperty, e.NewValue);
                mdd.dudSpeedJointsDegpS.SetValue(NumPadDoubleUpDownUC.ShowControlsProperty, e.NewValue);
                mdd.dudSpeedPercent.SetValue(NumPadDoubleUpDownUC.ShowControlsProperty, e.NewValue);
                mdd.dudAccCartMMpS2.SetValue(NumPadDoubleUpDownUC.ShowControlsProperty, e.NewValue);
                mdd.dudAccJointsDegpS2.SetValue(NumPadDoubleUpDownUC.ShowControlsProperty, e.NewValue);
                mdd.dudAccPercent.SetValue(NumPadDoubleUpDownUC.ShowControlsProperty, e.NewValue);
                mdd.dudBlendingMM.SetValue(NumPadDoubleUpDownUC.ShowControlsProperty, e.NewValue);
                mdd.dudBlendingDeg.SetValue(NumPadDoubleUpDownUC.ShowControlsProperty, e.NewValue);
                mdd.dudBlendingPercent.SetValue(NumPadDoubleUpDownUC.ShowControlsProperty, e.NewValue);
            }
        }

        public MovementDynamicsDetailsUC() {
            InitializeComponent();

            CellSetup.LicenceCheckLazy(false);
        }

        public void SetFrom(MovementDynamics? md) {
            if (md != null) {
                tbDisplayName.TranslationKey = md.DisplayName.Key;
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
                tbDisplayName.TranslationKey = "";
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
            dudSpeedCartMMpS.IsReadOnly = !editable;
            dudSpeedCartDegpS.IsReadOnly = !editable;
            dudSpeedJointsDegpS.IsReadOnly = !editable;
            dudSpeedPercent.IsReadOnly = !editable;
            dudAccCartMMpS2.IsReadOnly = !editable;
            dudAccJointsDegpS2.IsReadOnly = !editable;
            dudAccPercent.IsReadOnly = !editable;
            dudBlendingMM.IsReadOnly = !editable;
            dudBlendingDeg.IsReadOnly = !editable;
            dudBlendingPercent.IsReadOnly = !editable;

            ShowUpDownControls = editable;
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
    }
}
