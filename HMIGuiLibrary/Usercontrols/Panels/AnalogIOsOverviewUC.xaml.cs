using HMIUtilLibrary.Application;
using HMIUtilLibrary.Datatypes.Enums;
using HMIUtilLibrary.IO;
using System.ComponentModel;
using System.Windows;
using System.Windows.Controls;

namespace HMIGuiLibrary.Usercontrols.Panels {

    public partial class AnalogIOsOverviewUC : UserControl {

        public AnalogIOsOverviewUC() {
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
            if (cbIODevice.SelectedItem != null && cbIODevice.SelectedItem is IOManager) {
                IOManager manager = (IOManager)cbIODevice.SelectedItem;
                cbIOGroup.ItemsSource = manager.Database.AnalogIOGroups;
                if (cbIOGroup.Items.Count > 0) cbIOGroup.SelectedIndex = 0;
                SelectIOGroup();
            } else {
                cbIOGroup.ItemsSource = null;
            }
        }

        private void SelectIOGroup() {
            if (cbIOGroup.SelectedItem != null && cbIOGroup.SelectedItem is IOGroup) {
                IOGroup group = (IOGroup)cbIOGroup.SelectedItem;
                icIOPins.ItemsSource = group.GroupIOs;
            } else {
                icIOPins.ItemsSource = null;
            }
        }

        private void OnClosing(object? sender, CancelEventArgs e) {
            CellSetup.UserRoleChangedEvent -= ConfigureUserRole;
        }
    }
}

