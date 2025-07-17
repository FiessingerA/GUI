using HMIUtilLibrary.Application;
using HMIUtilLibrary.Datatypes.Cell;
using System.Windows;
using System.Windows.Controls;

namespace HMIGuiLibrary.Usercontrols.Subpanels {

    public partial class CuboidZoneAxisUC : UserControl {
        public CuboidZoneAxisUC() {
            InitializeComponent();
            CellSetup.LicenceCheckLazy(false);
            SetFrom(null);
        }

        public void SetFrom(CuboidZone? c) {
            if (c != null) {
                dudXAxisLowerBound.Value = c.XAxisLowerBound;
                dudXAxisUpperBound.Value = c.XAxisUpperBound;

                dudYAxisLowerBound.Value = c.YAxisLowerBound;
                dudYAxisUpperBound.Value = c.YAxisUpperBound;

                dudZAxisLowerBound.Value = c.ZAxisLowerBound;
                dudZAxisUpperBound.Value = c.ZAxisUpperBound;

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
            dudXAxisLowerBound.IsEnabled = editable;
            dudXAxisUpperBound.IsEnabled = editable;

            dudYAxisLowerBound.IsEnabled = editable;
            dudYAxisUpperBound.IsEnabled = editable;

            dudZAxisLowerBound.IsEnabled = editable;
            dudZAxisUpperBound.IsEnabled = editable;
        }

        private void LengthValueChanged(object sender, RoutedPropertyChangedEventArgs<object> e) {
            txtbXLength.Text = (dudXAxisUpperBound.Value - dudXAxisLowerBound.Value).ToString();
        }

        private void WidthValueChanged(object sender, RoutedPropertyChangedEventArgs<object> e) {
            txtbYWidth.Text = (dudYAxisUpperBound.Value - dudYAxisLowerBound.Value).ToString();
        }

        private void HeightValueChanged(object sender, RoutedPropertyChangedEventArgs<object> e) {
            txtbYHeight.Text = (dudZAxisUpperBound.Value - dudZAxisLowerBound.Value).ToString();
        }

        public void SetTo(CuboidZone? c) {
            if (c != null) {
                c.XAxisLowerBound = (dudXAxisLowerBound.Value != null ? (double)dudXAxisLowerBound.Value : 0.0);
                c.XAxisUpperBound = (dudXAxisUpperBound.Value != null ? (double)dudXAxisUpperBound.Value : 0.0);

                c.YAxisLowerBound = (dudYAxisLowerBound.Value != null ? (double)dudYAxisLowerBound.Value : 0.0);
                c.YAxisUpperBound = (dudYAxisUpperBound.Value != null ? (double)dudYAxisUpperBound.Value : 0.0);

                c.ZAxisLowerBound = (dudZAxisLowerBound.Value != null ? (double)dudZAxisLowerBound.Value : 0.0);
                c.ZAxisUpperBound = (dudZAxisUpperBound.Value != null ? (double)dudZAxisUpperBound.Value : 0.0);
            }
        }
    }
}
