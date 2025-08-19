using HMIGuiLibrary.Elements;
using HMIUtilLibrary.Application;
using HMIUtilLibrary.Datatypes.Enums;
using System.Windows;
using System.Windows.Controls;
using Frame = HMIUtilLibrary.Datatypes.Cell.Frame;

namespace HMIGuiLibrary.Usercontrols.Panels {
    public partial class FramesOverviewUC : UserControl {

        public bool EditAllowed { get; private set; } = false;

        public FramesOverviewUC() {
            InitializeComponent();
            Load();
        }

        private void Load() {
            WindowStateWatcher window_watcher = new WindowStateWatcher(this);
            window_watcher.SubscribeToCellUserRoleChangedEvent(OnUserRoleChanged);
            window_watcher.LinkListToCollection(cbList, CellSetup.Frames, true);

            ucDetails.SetEditable(false);
            ucDetails.SetFrom(null);
            btnEdit.IsEnabled = false;
            btnApply.IsEnabled = false;
            btnCancel.IsEnabled = false;
            chkVisible.IsEnabled = false;
            cbList.SelectedIndex = -1;
        }

        private void OnUserRoleChanged(UserRoleChangedEventArgs e) {
            EditAllowed = e.NewRole != null && e.NewRole.CheckGranted(EPermission.ModifyFrames);
            cbList.IsEnabled = true;
            ucDetails.SetEditable(false);
            btnApply.IsEnabled = false;
            cbList.SelectedIndex = 0;
        }

        private void Edit_Click(object sender, RoutedEventArgs e) {
            if (cbList.SelectedItem != null) {
                cbList.IsEnabled = false;
                ucDetails.SetEditable(true);
                btnEdit.IsEnabled = false;
                btnApply.IsEnabled = true;
                btnCancel.IsEnabled = true;
            }
        }

        private void Apply_Click(object sender, RoutedEventArgs e) {
            cbList.IsEnabled = true;
            ucDetails.SetEditable(false);
            if (cbList.SelectedItem is Frame frame) {
                ucDetails.SetTo(frame);
                ucDetails.SetFrom(frame);
                CellSetup.SaveFrames();
            }
            btnEdit.IsEnabled = true;
            btnApply.IsEnabled = false;
            btnCancel.IsEnabled = false;
        }

        private void Cancel_Click(object sender, RoutedEventArgs e) {
            cbList.IsEnabled = true;
            ucDetails.SetEditable(false);
            if (cbList.SelectedItem is Frame frame) {
                ucDetails.SetFrom(frame);
            }
            btnEdit.IsEnabled = true;
            btnApply.IsEnabled = false;
            btnCancel.IsEnabled = false;
        }

        private void List_SelectionChanged(object sender, SelectionChangedEventArgs e) {
            if (cbList.SelectedItem is Frame frame) {
                ucDetails.SetFrom(frame);
                chkVisible.IsChecked = frame.Visible;
                btnEdit.IsEnabled = frame.Editable && EditAllowed;
                chkVisible.IsEnabled = true;
            } else {
                ucDetails.SetFrom(null);
                btnEdit.IsEnabled = false;
                btnApply.IsEnabled = false;
                btnCancel.IsEnabled = false;
                chkVisible.IsEnabled = false;
            }
        }

        private void Visible_Changed(object sender, RoutedEventArgs e) {
            if (cbList.SelectedItem is Frame frame) {
                frame.Visible = chkVisible.IsChecked == true;
            }
        }
    }
}
