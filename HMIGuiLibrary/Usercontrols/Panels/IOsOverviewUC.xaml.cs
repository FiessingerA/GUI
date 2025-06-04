using HMIUtilLibrary.Application;
using HMIUtilLibrary.Datatypes.Basic;
using HMIUtilLibrary.Datatypes.Enums;
using HMIUtilLibrary.Datatypes.Interfaces;
using HMIUtilLibrary.IO;
using System.ComponentModel;
using System.Windows;
using System.Windows.Controls;
using Translate = HMIUtilLibrary.Application.CellTranslation;

namespace HMIGuiLibrary.Usercontrols.Panels {

    public partial class IOsOverviewUC : UserControl, INotifyParentPropertyChanged {

        public event PropertyChangedEventHandler? PropertyChanged;

        public TranslateableProperty TranslatedOn { get; private set; }
        public TranslateableProperty TranslatedOff { get; private set; }
        public TranslateableProperty TranslatedSimulated { get; private set; }
        public IOsOverviewUC() {
            InitializeComponent();

            CellSetup.LicenceCheckLazy(false);

            TranslatedOn = new TranslateableProperty("ON", this, nameof(TranslatedOn), false);
            TranslatedOff = new TranslateableProperty("OFF", this, nameof(TranslatedOff), false);
            TranslatedSimulated = new TranslateableProperty("SIMULATED", this, nameof(TranslatedSimulated), false);

            CellSetup.LanguageChangedEvent += LoadTranslation;
            CellSetup.UserRoleChangedEvent += ConfigureUserRole;

            LoadTranslation(null, EventArgs.Empty);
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

        private void LoadTranslation(object? sender, EventArgs e) {
            lblIODeviceHeader.Content = Translate.ApplyCore("IO_DEVICE") + ":";
            lblIOGroupHeader.Content = Translate.ApplyCore("IO_GROUP") + ":";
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
                cbIOGroup.ItemsSource = manager.Database.DigitalIOGroups;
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

        /// <inheritdoc/>
        public void OnPropertyChanged(string property_name) {
            PropertyChangedEventHandler? handler = PropertyChanged;
            if (handler != null) {
                handler(this, new PropertyChangedEventArgs(property_name));
            }
        }

        private void OnClosing(object? sender, CancelEventArgs e) {
            CellSetup.LanguageChangedEvent -= LoadTranslation;
            CellSetup.UserRoleChangedEvent -= ConfigureUserRole;
        }
    }
}
