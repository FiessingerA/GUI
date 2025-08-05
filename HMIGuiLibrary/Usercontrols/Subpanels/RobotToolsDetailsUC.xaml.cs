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

        public bool EditAllowed { get; private set; } = false;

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
            btnApply.IsEnabled = false;
            ucCurrentPose.SetEditable(false);
            ucPreviewPose.SetEditable(false);
        }

        private void ConfigureUserRole(object? sender, UserRoleChangedEventArgs e) {
            EditAllowed = e.NewRole != null && e.NewRole.CheckGranted(EPermission.ModifyTCPSelection);
            cbPreviewToolList.IsEnabled = true;
            btnApply.IsEnabled = EditAllowed;
            cbPreviewToolList.SelectedIndex = 0;
        }

        private void LoadTranslation(object? sender, EventArgs e) {
            btnApply.Content = Translate.ApplyCore("APPLY");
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
                this.Dispatcher.Invoke(new Action(() => {
                    if (Controller.ActiveTool != null) {
                        LoadCurrentTool();
                    }
                }), DispatcherPriority.Normal);

            }
        }

        private void PreviewToolList_SelectionChanged(object sender, SelectionChangedEventArgs e) {
            if (cbPreviewToolList.SelectedItem is Tool preview_tool) {
                LoadPreviewTool(preview_tool);
                btnApply.IsEnabled = EditAllowed;
            } else {
                btnApply.IsEnabled = false;
            }
        }

        private void LoadCurrentTool() {
            if (Controller != null && Controller.ActiveTool != null) {
                tbCurrentToolDisplayName.Text = Controller.ActiveTool.DisplayName.Text;
                tbCurrentToolID.Text = Controller.ActiveTool.Id;
                tbCurrentToolFrame.Text = Controller.ActiveTool.FrameData.DisplayName.Text;
            } else {
                tbCurrentToolDisplayName.Text = "";
                tbCurrentToolID.Text = "";
                tbCurrentToolFrame.Text = "";
            }
        }

        private void LoadPreviewTool(Tool preview_tool) {
            if (preview_tool != null) {
                tbPreviewToolID.Text = preview_tool.Id;
                tbPreviewToolFrame.Text = preview_tool.FrameData.DisplayName.Text;
            } else {
                tbCurrentToolID.Text = "";
                tbCurrentToolFrame.Text = "";
            }
        }

        private void Apply_Click(object sender, RoutedEventArgs e) {
            cbPreviewToolList.IsEnabled = true;
            btnApply.IsEnabled = false;
            if (cbPreviewToolList.SelectedItem is Tool preview_tool) {
                if (Controller != null && Controller.ActiveTool != null) {
                    Controller.ActiveTool = preview_tool;
                }
                LoadCurrentTool();
            }
            btnApply.IsEnabled = EditAllowed;
        }

        private void OnClosing(object? sender, CancelEventArgs e) {
            if (Controller != null) Controller.RobotStateUpdatedEvent -= Controller_RobotStateUpdatedEvent;
            CellSetup.LanguageChangedEvent -= LoadTranslation;
            CellSetup.UserRoleChangedEvent -= ConfigureUserRole;
        }
    }
}



