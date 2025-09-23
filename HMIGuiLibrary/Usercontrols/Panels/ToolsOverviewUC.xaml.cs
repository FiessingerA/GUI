using HMIGuiLibrary.Elements;
using HMIUtilLibrary.Application;
using HMIUtilLibrary.Datatypes.Cell;
using HMIUtilLibrary.Datatypes.Enums;
using System.Windows.Controls;

namespace HMIGuiLibrary.Usercontrols.Panels {
    public partial class ToolsOverviewUC : UserControl {

        public ToolsOverviewUC() {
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

            ucList.ConfigureList<Tool>(CellSetup.Tools, true);
        }

        private void OnUserRoleChanged(UserRoleChangedEventArgs e) {
            ucList.EditAllowed = CellSetup.CheckGranted(e.NewRole, EPermission.ModifyTools);
            ucList.UserRoleChanged();
        }

        private bool OnElementTypeCheck(object? element) {
            return element is Tool;
        }

        private void OnSetDetailsEditable(bool editable) {
            ucDetails.SetEditable(editable);
        }

        private void OnSetElementFrom(object? element) {
            if (element is Tool t) ucDetails.SetFrom(t);
        }

        private void OnSetElementTo(object? element) {
            if (element is Tool t) {
                ucDetails.SetTo(t);
                ucDetails.SetFrom(t);
                CellSetup.SaveFrames();
                CellSetup.SaveTools();
            }
        }
    }
}
