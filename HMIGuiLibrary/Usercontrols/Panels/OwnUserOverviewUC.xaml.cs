using HMIGuiLibrary.Elements;
using HMIUtilLibrary.Application;
using HMIUtilLibrary.Datatypes.Cell;
using HMIUtilLibrary.Datatypes.Enums;
using System.Windows;
using System.Windows.Controls;

namespace HMIGuiLibrary.Usercontrols.Panels {

    public partial class OwnUserOverviewUC : UserControl {

        private User? user = null;
        public bool EditAllowed { get; private set; } = false;

        public OwnUserOverviewUC() {
            InitializeComponent();
            CellSetup.LicenceCheckLazy(false);
            Load();
        }

        private void Load() {
            WindowStateWatcher window_watcher = new WindowStateWatcher(this);
            window_watcher.SubscribeToCellUserRoleChangedEvent(OnUserRoleChanged);

            ucDetails.SetEditable(false);
            ucDetails.SetFrom(null);
            btnEdit.IsEnabled = false;
            btnApply.IsEnabled = false;
            btnCancel.IsEnabled = false;
            SetFrom(CellSetup.CurrentUser);
        }

        public void SetFrom(User? u) {
            user = u;
            ucDetails.SetFrom(u);
        }

        private void OnUserRoleChanged(UserRoleChangedEventArgs e) {
            EditAllowed = CellSetup.CheckGranted(e.NewRole, EPermission.ChangeOwnUsername) || CellSetup.CheckGranted(e.NewRole, EPermission.ChangeOwnUserPassword);
            btnEdit.IsEnabled = EditAllowed;
            btnEdit.Visibility = EditAllowed ? Visibility.Visible : Visibility.Hidden;
            btnApply.IsEnabled = false;
        }

        private void Edit_Click(object sender, RoutedEventArgs e) {
            if (CellSetup.LicenceCheckLazy(true)) {
                if (user != null) {
                    Role role = CellSetup.GetRole(user.RoleId);
                    ucDetails.SetEditable(role.CheckGranted(EPermission.ChangeOwnUsername), role.CheckGranted(EPermission.ChangeOwnUserPassword));
                    btnEdit.IsEnabled = false;
                    btnApply.IsEnabled = true;
                    btnCancel.IsEnabled = true;
                    btnEdit.Visibility = Visibility.Hidden;
                    btnApply.Visibility = Visibility.Visible;
                    btnCancel.Visibility = Visibility.Visible;
                }
            }
        }

        private void Apply_Click(object sender, RoutedEventArgs e) {
            ucDetails.SetEditable(false);
            if (user != null) {
                ucDetails.SetTo(user);
                ucDetails.SetFrom(user);
                CellSetup.SaveAccessData();
            }
            btnEdit.IsEnabled = EditAllowed;
            btnApply.IsEnabled = false;
            btnCancel.IsEnabled = false;
            btnEdit.Visibility = EditAllowed ? Visibility.Visible : Visibility.Hidden;
            btnApply.Visibility = Visibility.Hidden;
            btnCancel.Visibility = Visibility.Hidden;
        }

        private void Cancel_Click(object sender, RoutedEventArgs e) {
            ucDetails.SetEditable(false);
            if (user != null) {
                ucDetails.SetFrom(user);
            }
            btnEdit.IsEnabled = EditAllowed;
            btnApply.IsEnabled = false;
            btnCancel.IsEnabled = false;
            btnEdit.Visibility = EditAllowed ? Visibility.Visible : Visibility.Hidden;
            btnApply.Visibility = Visibility.Hidden;
            btnCancel.Visibility = Visibility.Hidden;
        }
    }
}
