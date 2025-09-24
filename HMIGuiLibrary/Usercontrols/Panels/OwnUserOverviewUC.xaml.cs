using HMIGuiLibrary.Elements;
using HMIUtilLibrary.Application;
using HMIUtilLibrary.Datatypes.Cell;
using HMIUtilLibrary.Datatypes.Enums;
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
            SetFrom(CellSetup.CurrentUser);
        }

        public void SetFrom(User? u) {
            user = u;
            ucDetails.SetFrom(u);
        }

        private void OnUserRoleChanged(UserRoleChangedEventArgs e) {
            EditAllowed = CellSetup.CheckGranted(e.NewRole, EPermission.ChangeOwnUsername) || CellSetup.CheckGranted(e.NewRole, EPermission.ChangeOwnUserPassword);
            if (user != null) {
                Role role = CellSetup.GetRole(user.RoleId);
                ucDetails.SetEditable(role.CheckGranted(EPermission.ChangeOwnUsername), role.CheckGranted(EPermission.ChangeOwnUserPassword));
            }
        }
    }
}
