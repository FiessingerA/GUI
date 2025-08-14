using HMIUtilLibrary.Application;
using HMIUtilLibrary.Datatypes.Basic;
using HMIUtilLibrary.Datatypes.Enums;
using HMIUtilLibrary.IO;
using System.ComponentModel;
using System.Windows;
using System.Windows.Controls;

namespace HMIGuiLibrary.Usercontrols.Panels {

    public partial class IOsOverviewUC : UserControl {

        public IOsOverviewUC() {
            InitializeComponent();

            CellSetup.LicenceCheckLazy(false);

            CellSetup.UserRoleChangedEvent += ConfigureUserRole;

            ConfigureUserRole(null, new UserRoleChangedEventArgs(CellSetup.CurrentUserRole));
            Load();
        }

        private void Load() {
            if (CellSetup.LicenceCheckLazy(false)) {
                cbIODevice.ItemsSource = CellSetup.IOControllers;
                if (cbIODevice.Items.Count > 0) cbIODevice.SelectedIndex = 0;
                cbIOGroup.ItemsSource = null;
                icIOPins.ItemsSource = null;
                SelectIODevice();
            }
        }

        private void ConfigureUserRole(object? sender, UserRoleChangedEventArgs e) {
            icIOPins.IsEnabled = e.NewRole != null ? e.NewRole.CheckGranted(EPermission.ToggleIOs) : false;
        }

        private void OnLoaded(object sender, RoutedEventArgs e) {
            if (Window.GetWindow(this) != null) Window.GetWindow(this).Closing += OnClosing;
        }

        private void IODevices_SelectionChanged(object sender, SelectionChangedEventArgs e) {
            SelectIODevice();
        }

        private void IOGroups_SelectionChanged(object sender, SelectionChangedEventArgs e) {
            SelectIOGroup();
        }

        private void SelectIODevice() {
            if (cbIODevice.SelectedItem is IOManager manager) {
                cbIOGroup.ItemsSource = manager.Database.DigitalIOGroups;
                if (cbIOGroup.Items.Count > 0) cbIOGroup.SelectedIndex = 0;
                SelectIOGroup();
            } else {
                cbIOGroup.ItemsSource = null;
            }
        }

        private void SelectIOGroup() {
            if (cbIOGroup.SelectedItem is IOGroup group) {
                icIOPins.ItemsSource = group.GroupIOs;
            } else {
                icIOPins.ItemsSource = null;
            }
        }

        private void OnClosing(object? sender, CancelEventArgs e) {
            CellSetup.LanguageChangedEvent -= LoadTranslation;
            CellSetup.UserRoleChangedEvent -= ConfigureUserRole;
        }
    }
}
