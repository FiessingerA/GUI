using HMIUtilLibrary.Application;
using HMIUtilLibrary.Datatypes.Cell;
using HMIUtilLibrary.Datatypes.Enums;
using System.ComponentModel;
using System.Windows;
using System.Windows.Controls;
using CuboidZone = HMIUtilLibrary.Datatypes.Cell.CuboidZone;
using Translate = HMIUtilLibrary.Application.CellTranslation;

namespace HMIGuiLibrary.Usercontrols.Panels {
    public partial class CuboidZonesOverviewUC : UserControl {

        public bool EditAllowed { get; private set; } = false;

        public CuboidZonesOverviewUC() {
            InitializeComponent();

            CellSetup.LicenceCheckLazy(false);

            ucDetails.SetEditable(false);
            btnEdit.IsEnabled = false;
            btnApply.IsEnabled = false;
            btnCancel.IsEnabled = false;

            CellSetup.LanguageChangedEvent += LoadTranslation;
            CellSetup.UserRoleChangedEvent += ConfigureUserRole;

            LoadTranslation(null, EventArgs.Empty);
            ConfigureUserRole(null, new UserRoleChangedEventArgs(CellSetup.CurrentUserRole));
            Load();
        }

        private void Load() {
            if (CellSetup.LicenceCheckLazy(false))
            cbList.ItemsSource = CellSetup.CuboidZones;
            ucDetails.SetFrom(null);
            btnEdit.IsEnabled = false;
            btnApply.IsEnabled = false;
            btnCancel.IsEnabled = false;
            chkVisible.IsEnabled = false;
            cbList.SelectedIndex = -1;
        }

        private void LoadTranslation(object? sender, EventArgs e) {
            btnEdit.Content = Translate.ApplyCore("EDIT");
            btnApply.Content = Translate.ApplyCore("APPLY");
            btnCancel.Content = Translate.ApplyCore("CANCEL");
            chkVisible.Content = Translate.ApplyCore("VISIBLE_IN_SCENE");
        }

        private void ConfigureUserRole(object? sender, UserRoleChangedEventArgs e) {
            EditAllowed = e.NewRole != null && e.NewRole.CheckGranted(EPermission.ModifyCuboidZones);
            cbList.IsEnabled = true;
            ucDetails.SetEditable(false);
            btnApply.IsEnabled = false;
            cbList.SelectedIndex = 0;
        }

        private void OnLoaded(object sender, RoutedEventArgs e) {
            if (Window.GetWindow(this) != null) Window.GetWindow(this).Closing += OnClosing;
        }

        private void Edit_Click(object sender, RoutedEventArgs e) {
            if (cbList.SelectedItem != null) {
                cbList.IsEnabled = false;
                ucDetails.SetEditable(true);
                if (cbList.SelectedItem is CuboidZone) {
                    CuboidZone cuboidZone = (CuboidZone)cbList.SelectedItem;
                    ucDetails.SetFrom(cuboidZone);
                }
                btnEdit.IsEnabled = false;
                btnApply.IsEnabled = true;
                btnCancel.IsEnabled = true;
            }
        }

        private void Apply_Click(object sender, RoutedEventArgs e) {
            cbList.IsEnabled = true;
            ucDetails.SetEditable(false);
            if (cbList.SelectedItem is CuboidZone) {
                CuboidZone cuboidZone = (CuboidZone)cbList.SelectedItem;
                ucDetails.SetTo(cuboidZone);
                ucDetails.SetFrom(cuboidZone);
                CellSetup.SaveCuboidZones();
            }
            btnEdit.IsEnabled = true;
            btnApply.IsEnabled = false;
            btnCancel.IsEnabled = false;
        }

        private void Cancel_Click(object sender, RoutedEventArgs e) {
            cbList.IsEnabled = true;
            ucDetails.SetEditable(false);
            if (cbList.SelectedItem is CuboidZone) {
                CuboidZone cuboidZone = (CuboidZone)cbList.SelectedItem;
                ucDetails.SetFrom(cuboidZone);
            }
            btnEdit.IsEnabled = true;
            btnApply.IsEnabled = false;
            btnCancel.IsEnabled = false;
        }

        private void List_SelectionChanged(object sender, SelectionChangedEventArgs e) {
            if (cbList.SelectedItem is CuboidZone) {
                CuboidZone cuboidZone = (CuboidZone)cbList.SelectedItem;
                ucDetails.SetFrom(cuboidZone);
                chkVisible.IsChecked = cuboidZone.Visible;
                btnEdit.IsEnabled = EditAllowed;
                chkVisible.IsEnabled = true;
            } else {
                ucDetails.SetFrom(null);
                btnEdit.IsEnabled = false;
                btnApply.IsEnabled = false;
                btnCancel.IsEnabled = false;
                chkVisible.IsEnabled = false;
            }
        }

        private void OnClosing(object? sender, CancelEventArgs e) {
            CellSetup.LanguageChangedEvent -= LoadTranslation;
            CellSetup.UserRoleChangedEvent -= ConfigureUserRole;
        }

        private void Visible_Changed(object sender, RoutedEventArgs e) {
            if (cbList.SelectedItem is CuboidZone) {
                CuboidZone cuboidZone = (CuboidZone)cbList.SelectedItem;
                cuboidZone.Visible = chkVisible.IsChecked == true;
            }
        }
    }
}
