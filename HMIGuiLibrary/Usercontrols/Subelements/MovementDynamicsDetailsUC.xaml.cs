using HMIUtilLibrary.Application;
using HMIUtilLibrary.Datatypes.Cell;
using System.ComponentModel;
using System.Windows;
using System.Windows.Controls;
using Translate = HMIUtilLibrary.Application.CellTranslation;

namespace HMIGuiLibrary.Usercontrols.Subelements {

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
            lblSpeedMMpSHeader.Content = Translate.ApplyCore("SPEED") + " (mm/s):";
            lblSpeedPercentHeader.Content = Translate.ApplyCore("SPEED") + " (%):";
            lblAccelerationHeader.Content = Translate.ApplyCore("ACCELERATION") + " (%):";
            lblBlendingHeader.Content = Translate.ApplyCore("BLENDING") + " (%):";
        }

        private void OnLoaded(object sender, RoutedEventArgs e) {
            if (Window.GetWindow(this) != null) Window.GetWindow(this).Closing += OnClosing;
        }

        public void SetFrom(MovementDynamics? md) {
            if (md != null) {
                tbDisplayName.Text = md.DisplayName.Text;
                tbId.Text = md.Id;
                dudSpeedMMpS.Value = md.SpeedMMpS;
                dudSpeedPercent.Value = md.SpeedPercent / 100.0;
                dudAcc.Value = md.AccPercent / 100.0;
                dudBlending.Value = md.BlendingPercent / 100.0;
                Visibility = Visibility.Visible;
            } else {
                tbDisplayName.Text = "";
                tbId.Text = "";
                dudSpeedMMpS.Value = 50.0;
                dudSpeedPercent.Value = 0.1;
                dudAcc.Value = 0.5;
                dudBlending.Value = 0.0;
                Visibility = Visibility.Hidden;
            }
        }

        public void SetEditable(bool editable) {
            tbDisplayName.IsEnabled = false;
            tbId.IsEnabled = false;
            dudSpeedMMpS.IsEnabled = editable;
            dudSpeedPercent.IsEnabled = editable;
            dudAcc.IsEnabled = editable;
            dudBlending.IsEnabled = editable;
        }

        public void SetTo(MovementDynamics? md) {
            if (md != null) {
                md.SpeedMMpS = dudSpeedMMpS.Value != null ? (double)dudSpeedMMpS.Value : 50.0;
                md.SpeedPercent = dudSpeedPercent.Value != null ? 100.0 * (double)dudSpeedPercent.Value : 0.1;
                md.AccPercent = dudAcc.Value != null ? 100.0 * (double)dudAcc.Value : 0.5;
                md.BlendingPercent = dudBlending.Value != null ? 100.0 * (double)dudBlending.Value : 0.0;
            }
        }

        private void OnClosing(object? sender, CancelEventArgs e) {
            CellSetup.LanguageChangedEvent -= LoadTranslation;
        }
    }
}
