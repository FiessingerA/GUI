using HMIGuiLibrary.Customcontrols;
using HMIUtilLibrary.Application;
using HMIUtilLibrary.Datatypes.Basic;
using System.Windows;
using System.Windows.Controls;

namespace HMIGuiLibrary.Usercontrols.Subpanels {

    public partial class PoseDataUC : UserControl {

        public bool ShowUpDownControls {
            get { return (bool)GetValue(ShowUpDownControlsProperty); }
            set { SetValue(ShowUpDownControlsProperty, value); }
        }

        public static readonly DependencyProperty ShowUpDownControlsProperty = DependencyProperty.Register("ShowUpDownControls", typeof(bool), typeof(PoseDataUC), new PropertyMetadata(true, OnShowUpDownControlsChanged));

        private static void OnShowUpDownControlsChanged(DependencyObject obj, DependencyPropertyChangedEventArgs e) {
            if (obj is PoseDataUC pd) {
                pd.dudX.SetValue(NumPadDoubleUpDownUC.ShowControlsProperty, e.NewValue);
                pd.dudY.SetValue(NumPadDoubleUpDownUC.ShowControlsProperty, e.NewValue);
                pd.dudZ.SetValue(NumPadDoubleUpDownUC.ShowControlsProperty, e.NewValue);
                pd.dudRX.SetValue(NumPadDoubleUpDownUC.ShowControlsProperty, e.NewValue);
                pd.dudRY.SetValue(NumPadDoubleUpDownUC.ShowControlsProperty, e.NewValue);
                pd.dudRZ.SetValue(NumPadDoubleUpDownUC.ShowControlsProperty, e.NewValue);
            }
        }

        public PoseDataUC() {
            InitializeComponent();

            CellSetup.LicenceCheckLazy(false);

            SetFrom(null);
        }

        public void SetFrom(Pose? p) {
            if (p != null) {
                Rotation r = p.Rotation.ToRotation();

                dudX.Value = p.Position.X;
                dudY.Value = p.Position.Y;
                dudZ.Value = p.Position.Z;

                dudRX.Value = r.RX;
                dudRY.Value = r.RY;
                dudRZ.Value = r.RZ;
            } else {
                dudX.Value = 0.0;
                dudY.Value = 0.0;
                dudZ.Value = 0.0;

                dudRX.Value = 0.0;
                dudRY.Value = 0.0;
                dudRZ.Value = 0.0;
            }
        }

        public void SetEditable(bool editable) {
            dudX.IsReadOnly = !editable;
            dudY.IsReadOnly = !editable;
            dudZ.IsReadOnly = !editable;
            dudRX.IsReadOnly = !editable;
            dudRY.IsReadOnly = !editable;
            dudRZ.IsReadOnly = !editable;

            ShowUpDownControls = editable;
        }

        public void SetTo(Pose? p) {
            if (p != null) {
                p.Position.X = (dudX.Value != null ? (double)dudX.Value : 0.0);
                p.Position.Y = (dudY.Value != null ? (double)dudY.Value : 0.0);
                p.Position.Z = (dudZ.Value != null ? (double)dudZ.Value : 0.0);
                p.Rotation.FromValuesExtrinsicEulerXYZ(
                    (dudRX.Value != null ? (double)dudRX.Value : 0.0),
                    (dudRY.Value != null ? (double)dudRY.Value : 0.0),
                    (dudRZ.Value != null ? (double)dudRZ.Value : 0.0));
            }
        }
    }
}
