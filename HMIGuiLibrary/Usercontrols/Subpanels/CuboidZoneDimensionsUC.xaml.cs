using HMIGuiLibrary.Customcontrols;
using HMIUtilLibrary.Application;
using HMIUtilLibrary.Datatypes.Cell;
using System.Windows;
using System.Windows.Controls;

namespace HMIGuiLibrary.Usercontrols.Subpanels {

    public partial class CuboidZoneDimensionsUC : UserControl {

        public bool ShowUpDownControls {
            get { return (bool)GetValue(ShowUpDownControlsProperty); }
            set { SetValue(ShowUpDownControlsProperty, value); }
        }

        public static readonly DependencyProperty ShowUpDownControlsProperty = DependencyProperty.Register("ShowUpDownControls", typeof(bool), typeof(CuboidZoneDimensionsUC), new PropertyMetadata(true, OnShowUpDownControlsChanged));

        private static void OnShowUpDownControlsChanged(DependencyObject obj, DependencyPropertyChangedEventArgs e) {
            if (obj is CuboidZoneDimensionsUC czd) {
                czd.dudXAxisLowerBound.SetValue(NumPadDoubleUpDownUC.ShowControlsProperty, e.NewValue);
                czd.dudXAxisUpperBound.SetValue(NumPadDoubleUpDownUC.ShowControlsProperty, e.NewValue);
                czd.dudYAxisLowerBound.SetValue(NumPadDoubleUpDownUC.ShowControlsProperty, e.NewValue);
                czd.dudYAxisUpperBound.SetValue(NumPadDoubleUpDownUC.ShowControlsProperty, e.NewValue);
                czd.dudZAxisLowerBound.SetValue(NumPadDoubleUpDownUC.ShowControlsProperty, e.NewValue);
                czd.dudZAxisUpperBound.SetValue(NumPadDoubleUpDownUC.ShowControlsProperty, e.NewValue);
            }
        }

        public CuboidZoneDimensionsUC() {
            InitializeComponent();

            CellSetup.LicenceCheckLazy(false);

            Load();
            SetFrom(null);
        }

        private void Load() {

        }

        public void SetFrom(CuboidZone? c) {
            if (c != null) {
                dudXAxisLowerBound.Value = c.LowerBounds.X;
                dudXAxisUpperBound.Value = c.UpperBounds.X;

                dudYAxisLowerBound.Value = c.LowerBounds.Y;
                dudYAxisUpperBound.Value = c.UpperBounds.Y;

                dudZAxisLowerBound.Value = c.LowerBounds.Z;
                dudZAxisUpperBound.Value = c.UpperBounds.Z;

            } else {
                dudXAxisLowerBound.Value = 0;
                dudXAxisUpperBound.Value = 0;

                dudYAxisLowerBound.Value = 0;
                dudYAxisUpperBound.Value = 0;

                dudZAxisLowerBound.Value = 0;
                dudZAxisUpperBound.Value = 0;
            }
        }

        public void SetEditable(bool editable) {
            dudXAxisLowerBound.IsReadOnly = !editable;
            dudXAxisUpperBound.IsReadOnly = !editable;

            dudYAxisLowerBound.IsReadOnly = !editable;
            dudYAxisUpperBound.IsReadOnly = !editable;

            dudZAxisLowerBound.IsReadOnly = !editable;
            dudZAxisUpperBound.IsReadOnly = !editable;

            ShowUpDownControls = editable;
        }

        private void Length_ValueChanged(object sender, RoutedPropertyChangedEventArgs<object> e) {
            dudCuboidLength.Value = dudXAxisUpperBound.Value - dudXAxisLowerBound.Value;
        }

        private void Width_ValueChanged(object sender, RoutedPropertyChangedEventArgs<object> e) {
            dudCuboidWidth.Value = dudYAxisUpperBound.Value - dudYAxisLowerBound.Value;
        }

        private void Height_ValueChanged(object sender, RoutedPropertyChangedEventArgs<object> e) {
            dudCuboidHeight.Value = dudZAxisUpperBound.Value - dudZAxisLowerBound.Value;
        }

        public void SetTo(CuboidZone? c) {
            if (c != null) {
                c.LowerBounds.X = (dudXAxisLowerBound.Value != null ? (double)dudXAxisLowerBound.Value : 0.0);
                c.UpperBounds.X = (dudXAxisUpperBound.Value != null ? (double)dudXAxisUpperBound.Value : 0.0);

                c.LowerBounds.Y = (dudYAxisLowerBound.Value != null ? (double)dudYAxisLowerBound.Value : 0.0);
                c.UpperBounds.Y = (dudYAxisUpperBound.Value != null ? (double)dudYAxisUpperBound.Value : 0.0);

                c.LowerBounds.Z = (dudZAxisLowerBound.Value != null ? (double)dudZAxisLowerBound.Value : 0.0);
                c.UpperBounds.Z = (dudZAxisUpperBound.Value != null ? (double)dudZAxisUpperBound.Value : 0.0);
            }
        }
    }
}
