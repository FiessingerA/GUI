using HMIGuiLibrary.Elements;
using HMIUtilLibrary.Application;
using HMIUtilLibrary.Datatypes.Cell;
using HMIUtilLibrary.Datatypes.Enums;
using System.Windows.Controls;

namespace HMIGuiLibrary.Usercontrols.Panels {
    public partial class GoalsOverviewUC : UserControl {

        public GoalsOverviewUC() {
            InitializeComponent();
            Load();
        }

        private void Load() {
            WindowStateWatcher window_watcher = new WindowStateWatcher(this);
            window_watcher.SubscribeToCellUserRoleChangedEvent(OnUserRoleChanged);

            ucList.CallbackIsElementOfType = OnElementTypeCheck;
            ucList.CallbackSetDetailsEditable = OnSetDetailsEditable;
            ucList.CallbackSetElementFrom = OnSetElementFrom;
            ucList.CallbackSetElementTo = OnSetElementTo;

            ucList.ConfigureList<CellGoal>(CellSetup.Goals, true);
        }

        private void OnUserRoleChanged(UserRoleChangedEventArgs e) {
            ucList.EditAllowed = CellSetup.CheckGranted(e.NewRole, EPermission.ModifyGoals);
            ucList.UserRoleChanged();
        }

        private bool OnElementTypeCheck(object? element) {
            return element is CellGoal;
        }

        private void OnSetDetailsEditable(bool editable) {
            ucDetails.SetEditable(editable);
        }

        private void OnSetElementFrom(object? element) {
            if (element is CellGoal cg) ucDetails.SetFrom(cg);
        }

        private void OnSetElementTo(object? element) {
            if (element is CellGoal cg) {
                ucDetails.SetTo(cg);
                CellSetup.SaveGoals();
            }
        }
    }
}
