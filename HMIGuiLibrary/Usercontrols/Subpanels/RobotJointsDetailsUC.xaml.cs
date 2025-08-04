using HMIUtilLibrary.Application;
using HMIUtilLibrary.Robots;
using System.ComponentModel;
using System.Windows;
using System.Windows.Controls;
using Translate = HMIUtilLibrary.Application.CellTranslation;


namespace HMIGuiLibrary.Usercontrols.Subpanels {
    public partial class RobotJointsDetailsUC : UserControl {

        public IRobotController? Controller { get; private set; }

        public bool EditAllowed { get; private set; } = false;

        public RobotJointsDetailsUC() {
            InitializeComponent();
            CellSetup.LicenceCheckLazy(false);
            ucJoints.SetEditable(false);

            CellSetup.LanguageChangedEvent += LoadTranslation;

            LoadTranslation(null, EventArgs.Empty);
            Load();
        }

        private void Load() {
        }

        private void LoadTranslation(object? sender, EventArgs e) {
            lblCurrentJointsHeader.Content = Translate.ApplyCore("CURRENT_JOINTS") + ":";
            btnCopyJoints.Content = Translate.ApplyCore("COPY");
        }

        private void OnLoaded(object sender, RoutedEventArgs e) {
            if (Window.GetWindow(this) != null) Window.GetWindow(this).Closing += OnClosing;
        }

        private void OnClosing(object? sender, CancelEventArgs e) {
            CellSetup.LanguageChangedEvent -= LoadTranslation;
        }

        private void btnCopyJoints_Click(object sender, RoutedEventArgs e) {
            if (Controller != null) {
                Clipboard.SetText("new Joints6R(" + Controller.Joints.ToCopyString() + ")");
            }
        }
    }
}
