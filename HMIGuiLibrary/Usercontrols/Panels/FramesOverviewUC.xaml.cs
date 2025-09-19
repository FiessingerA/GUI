using HMIGuiLibrary.Elements;
using HMIUtilLibrary.Application;
using HMIUtilLibrary.Datatypes.Enums;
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

            ucList.CallbackIsElementOfType = OnElementTypeCheck;
            ucList.CallbackSetDetailsEditable = OnSetDetailsEditable;
            ucList.CallbackSetElementFrom = OnSetElementFrom;
            ucList.CallbackSetElementTo = OnSetElementTo;


            ucList.ConfigureList<Frame>(CellSetup.Frames, true);
        }

        private void OnUserRoleChanged(UserRoleChangedEventArgs e) {
            ucList.EditAllowed = CellSetup.CheckGranted(e.NewRole, EPermission.ModifyFrames);
            ucList.UserRoleChanged();
        }

        private bool OnElementTypeCheck(object? element) {
            return element is Frame;
        }

        private void OnSetDetailsEditable(bool editable) {
            ucDetails.SetEditable(editable);
        }

        private void OnSetElementFrom(object? element) {
            if (element is Frame cg) ucDetails.SetFrom(cg);
        }

        private void OnSetElementTo(object? element) {
            if (element is Frame cg) {
                ucDetails.SetTo(cg);
                CellSetup.SaveFrames();
            }
        }
    }
}
