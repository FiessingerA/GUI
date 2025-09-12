using HMIGuiLibrary.Elements;
using HMIUtilLibrary.Application;
using HMIUtilLibrary.Datatypes.Cell;
using HMIUtilLibrary.Datatypes.Enums;
using HMIUtilLibrary.Robots;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Threading;

namespace HMIGuiLibrary.Usercontrols.Subpanels {
    public partial class RobotToolsDetailsUC : UserControl {

        private Tool? LastTool { get; set; } = null;
        public IRobotController? Controller { get; private set; }

        public RobotToolsDetailsUC() {
            InitializeComponent();
            Load();
        }

        private void Load() {
            WindowStateWatcher window_watcher = new WindowStateWatcher(this);
            window_watcher.SubscribeToWindowClosedEvent(OnWindowClosed);
            window_watcher.SubscribeToCellUserRoleChangedEvent(OnUserRoleChanged);
            window_watcher.LinkListToCollection(cbPreviewToolList, CellSetup.Tools, true);

            LoadCurrentTool();
            ucCurrentToolPose.SetEditable(false);
            ucPreviewToolPose.SetEditable(false);
        }

        private void OnUserRoleChanged(UserRoleChangedEventArgs e) {
            btnSelectTool.IsEnabled = CellSetup.CheckGranted(e.NewRole, EPermission.ModifyTCPSelection);
            btnRemoveTool.IsEnabled = CellSetup.CheckGranted(e.NewRole, EPermission.ModifyTCPSelection);
            cbPreviewToolList.SelectedIndex = 0;
        }

        public void SetRobotController(IRobotController controller) {
            if (CellSetup.LicenceCheckLazy(false)) {
                Controller = controller;
                if (Controller != null) {
                    LoadCurrentTool();
                    Controller.RobotStateUpdatedEvent += Controller_RobotStateUpdatedEvent;
                }
            }
        }

        private void Controller_RobotStateUpdatedEvent(object? sender, EventArgs e) {
            if (Controller != null) {
                if (LastTool != Controller.ActiveTool) {
                    this.Dispatcher.InvokeAsync(new Action(() => {
                        LoadCurrentTool();
                    }), DispatcherPriority.Normal);
                }
            }
        }

        private void PreviewToolList_SelectionChanged(object sender, SelectionChangedEventArgs e) {
            if (cbPreviewToolList.SelectedItem is Tool preview_tool) {
                LoadPreviewTool(preview_tool);
            }
        }

        private void LoadCurrentTool() {
            if (Controller != null && Controller.ActiveTool != null) {
                tbCurrentToolDisplayName.TranslationKey = Controller.ActiveTool.DisplayName.Key;
                tbCurrentToolID.Text = Controller.ActiveTool.Id;
                tbCurrentToolFrame.TranslationKey = Controller.ActiveTool.FrameData.DisplayName.Key;
                ucCurrentToolPose.SetFrom(Controller.ActiveTool.FrameData.Pose);
                LastTool = Controller.ActiveTool;
            } else {
                tbCurrentToolDisplayName.TranslationKey = "";
                tbCurrentToolID.Text = "";
                tbCurrentToolFrame.TranslationKey = "";
                ucCurrentToolPose.SetFrom(null);
                LastTool = null;
            }
        }

        private void LoadPreviewTool(Tool? preview_tool) {
            if (preview_tool != null) {
                tbPreviewToolID.Text = preview_tool.Id;
                tbPreviewToolFrame.TranslationKey = preview_tool.FrameData.DisplayName.Key;
                ucPreviewToolPose.SetFrom(preview_tool.FrameData.Pose);
            } else {
                tbPreviewToolID.Text = "";
                tbPreviewToolFrame.TranslationKey = "";
                ucPreviewToolPose.SetFrom(null);
            }
        }

        private void SelectTool_Click(object sender, RoutedEventArgs e) {
            if (cbPreviewToolList.SelectedItem is Tool preview_tool) {
                if (Controller != null) Controller.ActiveTool = preview_tool;
            }
        }

        private void RemoveTool_Click(object sender, RoutedEventArgs e) {
            if (Controller != null) Controller.ActiveTool = null;
        }

        private void OnWindowClosed() {
            if (Controller != null) Controller.RobotStateUpdatedEvent -= Controller_RobotStateUpdatedEvent;
        }
    }
}



