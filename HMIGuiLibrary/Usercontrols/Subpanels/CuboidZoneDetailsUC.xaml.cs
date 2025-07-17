using HMIUtilLibrary.Application;
using HMIUtilLibrary.Datatypes.Basic;
using HMIUtilLibrary.Datatypes.Cell;
using HMIUtilLibrary.Datatypes.Interfaces;
using HMIUtilLibrary.Robots;
using System.ComponentModel;
using System.Windows;
using System.Windows.Controls;
using Frame = HMIUtilLibrary.Datatypes.Cell.Frame;
using Translate = HMIUtilLibrary.Application.CellTranslation;

namespace HMIGuiLibrary.Usercontrols.Subpanels {

    public partial class CuboidZoneDetailsUC : UserControl {
        public CuboidZoneDetailsUC() {
            InitializeComponent();

            CellSetup.LicenceCheckLazy(false);

            CellSetup.LanguageChangedEvent += LoadTranslation;

            LoadTranslation(null, EventArgs.Empty);
            Load();
        }

        private void Load() {
            
        }

        private void LoadTranslation(object? sender, EventArgs e) {
            lblDisplayNameHeader.Content = Translate.ApplyCore("DISPLAY_NAME") + ":";
            lblIDHeader.Content = Translate.ApplyCore("ID") + ":";
            lblCuboidZoneFrameHeader.Content = Translate.ApplyCore("PARENT_FRAME") + ":";
        }

        private void OnLoaded(object sender, RoutedEventArgs e) {
            if (Window.GetWindow(this) != null) Window.GetWindow(this).Closing += OnClosing;
        }

        public void SetFrom(CuboidZone? c) {
            if (c != null) {
                tbDisplayName.Text = c.DisplayName.Text;
                tbId.Text = c.Id;
                ibCuboidZoneFrame.Text = c.CuboidZoneFrame.ToString();
                ucCuboidZoneAxis.SetFrom(c);
                Visibility = Visibility.Visible;
            } else {
                tbDisplayName.Text = "";
                tbId.Text = "";
                ucCuboidZoneAxis.SetFrom(null);
                Visibility = Visibility.Visible;
            }
        }

        public void SetEditable(bool editable) {
            tbDisplayName.IsEnabled = false;
            tbId.IsEnabled = false;
            tbDisplayName.IsEnabled = false;
            ibCuboidZoneFrame.IsEnabled = false;

            ucCuboidZoneAxis.SetEditable(editable);
        }

        public void SetTo(CuboidZone? c) {
            ucCuboidZoneAxis.SetTo(c);

        }

        private void OnClosing(object? sender, CancelEventArgs e) {
            CellSetup.LanguageChangedEvent -= LoadTranslation;
        }

    }
}
