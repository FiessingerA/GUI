using HMIGuiLibrary.Elements;
using HMIUtilLibrary.Application;
using HMIUtilLibrary.Datatypes.Enums;
using HMIUtilLibrary.IO;
using System.Windows.Controls;

namespace HMIGuiLibrary.Usercontrols.Panels {

    public partial class AnalogIOsOverviewUC : UserControl {

        public AnalogIOsOverviewUC() {
            InitializeComponent();
            Load();
        }

        private void Load() {
            WindowStateWatcher window_watcher = new WindowStateWatcher(this);
            window_watcher.SubscribeToCellUserRoleChangedEvent(OnUserRoleChanged);
            window_watcher.LinkListToCollection(cbIODevice, CellSetup.IOControllers, true);
            window_watcher.RegisterListForShutdownClearing(cbIOGroup);
            window_watcher.RegisterListForShutdownClearing(icIOPins);
            if (cbIODevice.Items.Count > 0) cbIODevice.SelectedIndex = 0;
            SelectIODevice();
        }

        private void OnUserRoleChanged(UserRoleChangedEventArgs e) {
            icIOPins.IsEnabled = e.NewRole != null ? e.NewRole.CheckGranted(EPermission.ToggleIOs) : false;
        }

        private void IODevices_SelectionChanged(object sender, SelectionChangedEventArgs e) {
            SelectIODevice();
        }

        private void IOGroups_SelectionChanged(object sender, SelectionChangedEventArgs e) {
            SelectIOGroup();
        }

        private void SelectIODevice() {
            if (cbIODevice.SelectedItem is IOManager manager) {
                cbIOGroup.ItemsSource = manager.Database.AnalogIOGroups;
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
    }
}

