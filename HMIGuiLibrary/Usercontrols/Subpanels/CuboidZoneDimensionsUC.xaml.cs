using HMIUtilLibrary.Application;
using HMIUtilLibrary.Datatypes.Cell;
using System.Windows;
using System.Windows.Controls;
using Translate = HMIUtilLibrary.Application.CellTranslation;

namespace HMIGuiLibrary.Usercontrols.Subpanels {

    public partial class CuboidZoneDimensionsUC : UserControl {
        public CuboidZoneDimensionsUC() {
            InitializeComponent();

            CellSetup.LicenceCheckLazy(false);

            CellSetup.LanguageChangedEvent += LoadTranslation;

            LoadTranslation(null, EventArgs.Empty);
            Load();
            SetFrom(null);
        }

        private void Load() {

        }

        private void LoadTranslation(object? sender, EventArgs e) {
            lblHeight.Content = Translate.ApplyCore("CUBOID_HEIGHT") + " (mm):";
            lblLength.Content = Translate.ApplyCore("CUBOID_LENGTH") + " (mm):";
            lblWidth.Content = Translate.ApplyCore("CUBOID_WIDTH") + " (mm):";
            lblXAxisLowerBound.Content = Translate.ApplyCore("CUBOID_X_AXIS_LOWER_BOUND") + " (mm):";
            lblXAxisUpperBound.Content = Translate.ApplyCore("CUBOID_X_AXIS_UPPER_BOUND") + " (mm):";
            lblYAxisLowerBound.Content = Translate.ApplyCore("CUBOID_Y_AXIS_LOWER_BOUND") + " (mm):";
            lblYAxisUpperBound.Content = Translate.ApplyCore("CUBOID_Y_AXIS_UPPER_BOUND") + " (mm):";
            lblZAxisLowerBound.Content = Translate.ApplyCore("CUBOID_Z_AXIS_LOWER_BOUND") + " (mm):";
            lblZAxisUpperBound.Content = Translate.ApplyCore("CUBOID_Z_AXIS_UPPER_BOUND") + " (mm):";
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
            dudXAxisLowerBound.IsEnabled = editable;
            dudXAxisUpperBound.IsEnabled = editable;

            dudYAxisLowerBound.IsEnabled = editable;
            dudYAxisUpperBound.IsEnabled = editable;

            dudZAxisLowerBound.IsEnabled = editable;
            dudZAxisUpperBound.IsEnabled = editable;
        }

        private void LengthValueChanged(object sender, RoutedPropertyChangedEventArgs<object> e) {
            tbCuboidLength.Text = (dudXAxisUpperBound.Value - dudXAxisLowerBound.Value).ToString();
        }

        private void WidthValueChanged(object sender, RoutedPropertyChangedEventArgs<object> e) {
            tbCuboidWidth.Text = (dudYAxisUpperBound.Value - dudYAxisLowerBound.Value).ToString();
        }

        private void HeightValueChanged(object sender, RoutedPropertyChangedEventArgs<object> e) {
            tbCuboidHeight.Text = (dudZAxisUpperBound.Value - dudZAxisLowerBound.Value).ToString();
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
