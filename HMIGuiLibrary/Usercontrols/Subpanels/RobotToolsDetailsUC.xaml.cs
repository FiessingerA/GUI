using HMIUtilLibrary.Application;
using HMIUtilLibrary.Datatypes.Basic;
using HMIUtilLibrary.Datatypes.Enums;
using HMIUtilLibrary.Robots;
using System.ComponentModel;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Threading;
using Tool = HMIUtilLibrary.Datatypes.Cell.Tool;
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
            Current_Tool_Load();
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
                    Current_Tool_Load();
                    Controller.RobotStateUpdatedEvent += Controller_RobotStateUpdatedEvent;
                }
            }
        }

        private void Controller_RobotStateUpdatedEvent(object? sender, EventArgs e) {
            if (Controller != null) {
                this.Dispatcher.Invoke(new Action(() => {
                    if (Controller.ActiveTool != null) {
                        Current_Tool_Load();
                    }
                }), DispatcherPriority.Normal);

            }
        }
        
        private void Preview_Tool_List_SelectionChanged(object sender, SelectionChangedEventArgs e) {
            if (cbPreviewToolList.SelectedItem is Tool preview_tool) {
                Preview_Tool_Load(preview_tool);
                btnApply.IsEnabled = EditAllowed;
            } else {
                btnApply.IsEnabled = false;
            }
        }

        private void Current_Tool_Load() {
            if (Controller != null && Controller.ActiveTool != null) {
                tbCurrentToolDisplayName.Text = Controller.ActiveTool.DisplayName.ToString();
                tbCurrentToolID.Text = Controller.ActiveTool.Id.ToString();
                tbCurrentToolFrameDisplayName.Text = Controller.ActiveTool.FrameData.DisplayName.Text;
            } else {
                tbCurrentToolDisplayName.Text = "";
                tbCurrentToolID.Text = "";
                tbCurrentToolFrameDisplayName.Text = "";
            }
        }

        private void Preview_Tool_Load(Tool preview_tool) {
            if (preview_tool != null) {
                tbPreviewToolID.Text = preview_tool.Id.ToString();
                tbPreviewToolFrameDisplayName.Text = preview_tool.FrameData.DisplayName.Text;
            } else {
                tbCurrentToolID.Text = "";
                tbCurrentToolFrameDisplayName.Text = "";
            }
        }

        private void Apply_Click(object sender, RoutedEventArgs e) {
            cbPreviewToolList.IsEnabled = true;
            btnApply.IsEnabled = false;
            if (cbPreviewToolList.SelectedItem is Tool preview_tool) {
                if (Controller != null && Controller.ActiveTool != null)
                    Controller.ActiveTool = preview_tool;
                Current_Tool_Load();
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



