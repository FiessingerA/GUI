using HMIUtilLibrary.Application;
using HMIUtilLibrary.Datatypes.Basic;
using HMIUtilLibrary.Datatypes.Enums;
using HMIUtilLibrary.Datatypes.Interfaces;
using HMIUtilLibrary.Robots;
using System.ComponentModel;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Threading;
using Translate = HMIUtilLibrary.Application.CellTranslation;

namespace HMIGuiLibrary.Usercontrols.Panels {

    public partial class RobotDetailsUC : UserControl, INotifyChildPropertyChanged {

        public event PropertyChangedEventHandler? PropertyChanged;

        public bool EditAllowed { get; private set; } = false;

        public IRobotController? Controller { get; private set; }
        public TranslateableProperty TranslatedHeaderStatus { get; private set; }
        public TranslateableProperty TranslatedHeaderPose { get; private set; }
        public TranslateableProperty TranslatedHeaderJoints { get; private set; }
        public TranslateableProperty TranslatedHeaderActiveTool { get; private set; }

        public RobotDetailsUC() {
            InitializeComponent();
            CellSetup.LicenceCheckLazy(false);

            tbDisplayName.IsEnabled = false;
            tbId.IsEnabled = false;

            TranslatedHeaderStatus = new TranslateableProperty("STATUS", this, nameof(TranslatedHeaderStatus), false);
            TranslatedHeaderPose = new TranslateableProperty("POSE", this, nameof(TranslatedHeaderPose), false);
            TranslatedHeaderJoints = new TranslateableProperty("JOINTS", this, nameof(TranslatedHeaderJoints), false);
            TranslatedHeaderActiveTool = new TranslateableProperty("ACTIVE_TOOL", this, nameof(TranslatedHeaderActiveTool), false);
            ConfigureUserRole(null, new UserRoleChangedEventArgs(CellSetup.CurrentUserRole));

            LoadTranslation(null, EventArgs.Empty);

            CellSetup.LanguageChangedEvent += LoadTranslation;
            CellSetup.UserRoleChangedEvent += ConfigureUserRole;
            Load();
        }

        private void Load() {
        }

        private void ConfigureUserRole(object? sender, UserRoleChangedEventArgs e) {
            tab_item_tcp.Visibility = e.NewRole != null && e.NewRole.CheckGranted(EPermission.SeeTCPSelection) ? Visibility.Visible : Visibility.Collapsed;
        }

        private void LoadTranslation(object? sender, EventArgs e) {
            lblDisplayNameHeader.Content = Translate.ApplyCore("DISPLAY_NAME") + ":";
            lblIDHeader.Content = Translate.ApplyCore("ID") + ":";
            if (Controller != null) tbDisplayName.Text = Controller.DisplayName.Text;
        }

        private void OnLoaded(object sender, RoutedEventArgs e) {
            if (Window.GetWindow(this) != null) Window.GetWindow(this).Closing += OnClosing;
        }

        public void SetRobotController(IRobotController controller) {
            if (CellSetup.LicenceCheckLazy(false)) {
                Controller = controller;
                ucStatusDetails.SetRobotController(controller);
                ucPoseDetails.SetRobotController(controller);
                ucToolDetails.SetRobotController(controller);
                if (Controller != null) {
                    tbDisplayName.Text = Controller.DisplayName.Text;
                    tbId.Text = Controller.Id;
                    Controller.RobotStateUpdatedEvent += Controller_RobotStateUpdatedEvent;
                }
            }
        }

        private void Controller_RobotStateUpdatedEvent(object? sender, EventArgs e) {
            if (Controller != null) {
                this.Dispatcher.Invoke(new Action(() => {
                }), DispatcherPriority.Normal);
            }
        }

        private void OnClosing(object? sender, CancelEventArgs e) {
            if (Controller != null) Controller.RobotStateUpdatedEvent -= Controller_RobotStateUpdatedEvent;
            CellSetup.LanguageChangedEvent -= LoadTranslation;
            CellSetup.UserRoleChangedEvent -= ConfigureUserRole;
        }

        /// <inheritdoc/>
        public void OnPropertyChanged(string property_name) {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(property_name));
        }

        private void ClearError_Click(object sender, RoutedEventArgs e) {
            if (Controller != null) {
                Controller.ClearError();
            }
        }
    }
}
