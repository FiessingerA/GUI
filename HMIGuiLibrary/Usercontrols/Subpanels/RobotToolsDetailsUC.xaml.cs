using HMIUtilLibrary.Application;
using HMIUtilLibrary.Datatypes.Cell;
using HMIUtilLibrary.Datatypes.Enums;
using HMIUtilLibrary.Robots;
using System.ComponentModel;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Threading;
using Translate = HMIUtilLibrary.Application.CellTranslation;


namespace HMIGuiLibrary.Usercontrols.Subpanels {
    public partial class RobotToolsDetailsUC : UserControl {

        private Tool? LastTool { get; set; } = null;
        public IRobotController? Controller { get; private set; }

        public RobotToolsDetailsUC() {
            InitializeComponent();
            CellSetup.LicenceCheckLazy(false);

            CellSetup.LanguageChangedEvent += LoadTranslation;
            CellSetup.UserRoleChangedEvent += ConfigureUserRole;

            LoadTranslation(null, EventArgs.Empty);
            ConfigureUserRole(null, new UserRoleChangedEventArgs(CellSetup.CurrentUserRole));
            Load();
        }

        private void Load() {
            if (CellSetup.LicenceCheckLazy(false)) cbPreviewToolList.ItemsSource = CellSetup.Tools;
            LoadCurrentTool();
            ucCurrentPose.SetEditable(false);
            ucPreviewPose.SetEditable(false);
        }

        private void ConfigureUserRole(object? sender, UserRoleChangedEventArgs e) {
            btnSelectTool.IsEnabled = e.NewRole != null && e.NewRole.CheckGranted(EPermission.ModifyTCPSelection);
            btnRemoveTool.IsEnabled = e.NewRole != null && e.NewRole.CheckGranted(EPermission.ModifyTCPSelection);
            cbPreviewToolList.SelectedIndex = 0;
        }

        private void LoadTranslation(object? sender, EventArgs e) {
            lblCurrentToolHeader.Content = Translate.ApplyCore("CURRENT_TOOL") + ":";
            lblCurrentToolIDHeader.Content = Translate.ApplyCore("ID") + ":";
            lblCurrentToolFrameHeader.Content = Translate.ApplyCore("FRAME") + ":";
            lblPreviewToolHeader.Content = Translate.ApplyCore("PREVIEW_TOOL") + ":";
            lblPreviewToolIDHeader.Content = Translate.ApplyCore("ID") + ":";
            lblPreviewToolFrameHeader.Content = Translate.ApplyCore("FRAME") + ":";
            btnSelectTool.Content = Translate.ApplyCore("SELECT_TOOL");
            btnRemoveTool.Content = Translate.ApplyCore("REMOVE_TOOL");
        }

        private void OnLoaded(object sender, RoutedEventArgs e) {
            if (Window.GetWindow(this) != null) Window.GetWindow(this).Closing += OnClosing;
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
                tbCurrentToolDisplayName.Text = Controller.ActiveTool.DisplayName.Text;
                tbCurrentToolID.Text = Controller.ActiveTool.Id;
                tbCurrentToolFrame.Text = Controller.ActiveTool.FrameData.DisplayName.Text;
                ucCurrentPose.SetFrom(Controller.ActiveTool.FrameData.Pose);
                LastTool = Controller.ActiveTool;
            } else {
                tbCurrentToolDisplayName.Text = "";
                tbCurrentToolID.Text = "";
                tbCurrentToolFrame.Text = "";
                ucCurrentPose.SetFrom(null);
                LastTool = null;
            }
        }

        private void LoadPreviewTool(Tool preview_tool) {
            if (preview_tool != null) {
                tbPreviewToolID.Text = preview_tool.Id;
                tbPreviewToolFrame.Text = preview_tool.FrameData.DisplayName.Text;
                ucPreviewPose.SetFrom(preview_tool.FrameData.Pose);
            } else {
                tbPreviewToolID.Text = "";
                tbPreviewToolFrame.Text = "";
                ucPreviewPose.SetFrom(null);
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

        private void OnClosing(object? sender, CancelEventArgs e) {
            if (Controller != null) Controller.RobotStateUpdatedEvent -= Controller_RobotStateUpdatedEvent;
            CellSetup.LanguageChangedEvent -= LoadTranslation;
            CellSetup.UserRoleChangedEvent -= ConfigureUserRole;
        }
    }
}



