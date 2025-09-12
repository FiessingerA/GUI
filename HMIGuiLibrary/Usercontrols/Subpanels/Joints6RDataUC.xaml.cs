using HMIGuiLibrary.Customcontrols;
using HMIUtilLibrary.Application;
using HMIUtilLibrary.Datatypes.Basic;
using System.Windows;
using System.Windows.Controls;

namespace HMIGuiLibrary.Usercontrols.Subpanels {

    public partial class Joints6RDataUC : UserControl {

        public bool ShowUpDownControls {
            get { return (bool)GetValue(ShowUpDownControlsProperty); }
            set { SetValue(ShowUpDownControlsProperty, value); }
        }

        public static readonly DependencyProperty ShowUpDownControlsProperty = DependencyProperty.Register("ShowUpDownControls", typeof(bool), typeof(Joints6RDataUC), new PropertyMetadata(true, OnShowUpDownControlsChanged));

        private static void OnShowUpDownControlsChanged(DependencyObject obj, DependencyPropertyChangedEventArgs e) {
            if (obj is Joints6RDataUC j6r) {
                j6r.dudJ1.SetValue(NumPadDoubleUpDownUC.ShowControlsProperty, e.NewValue);
                j6r.dudJ2.SetValue(NumPadDoubleUpDownUC.ShowControlsProperty, e.NewValue);
                j6r.dudJ3.SetValue(NumPadDoubleUpDownUC.ShowControlsProperty, e.NewValue);
                j6r.dudJ4.SetValue(NumPadDoubleUpDownUC.ShowControlsProperty, e.NewValue);
                j6r.dudJ5.SetValue(NumPadDoubleUpDownUC.ShowControlsProperty, e.NewValue);
                j6r.dudJ6.SetValue(NumPadDoubleUpDownUC.ShowControlsProperty, e.NewValue);
            }
        }

        public Joints6RDataUC() {
            InitializeComponent();

            CellSetup.LicenceCheckLazy(false);

            SetFrom(null);
        }

        public void SetFrom(Joints6R? j) {
            if (j != null) {

                dudJ1.Value = j.J1;
                dudJ2.Value = j.J2;
                dudJ3.Value = j.J3;
                dudJ4.Value = j.J4;
                dudJ5.Value = j.J5;
                dudJ6.Value = j.J6;
            } else {
                dudJ1.Value = 0.0;
                dudJ2.Value = 0.0;
                dudJ3.Value = 0.0;
                dudJ4.Value = 0.0;
                dudJ5.Value = 0.0;
                dudJ6.Value = 0.0;
            }
        }

        public void SetEditable(bool editable) {
            dudJ1.IsReadOnly = !editable;
            dudJ2.IsReadOnly = !editable;
            dudJ3.IsReadOnly = !editable;
            dudJ4.IsReadOnly = !editable;
            dudJ5.IsReadOnly = !editable;
            dudJ6.IsReadOnly = !editable;

            ShowUpDownControls = editable;
        }

        public void SetTo(Joints6R? j) {
            if (j != null) {
                j.J1 = (dudJ1.Value != null ? (double)dudJ1.Value : 0.0);
                j.J2 = (dudJ2.Value != null ? (double)dudJ2.Value : 0.0);
                j.J3 = (dudJ3.Value != null ? (double)dudJ3.Value : 0.0);
                j.J4 = (dudJ4.Value != null ? (double)dudJ4.Value : 0.0);
                j.J5 = (dudJ5.Value != null ? (double)dudJ5.Value : 0.0);
                j.J6 = (dudJ6.Value != null ? (double)dudJ6.Value : 0.0);
            }
        }
    }
}
