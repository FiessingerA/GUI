using HMIUtilLibrary.Application;
using HMIUtilLibrary.Datatypes.Enums;
using HMIUtilLibrary.Logging;
using System.ComponentModel;
using System.Windows;
using System.Windows.Controls;
using Frame = HMIUtilLibrary.Datatypes.Cell.Frame;
using FrameTCPWrapper = HMIUtilLibrary.Datatypes.Cell.FrameTCPWrapper;
using Translate = HMIUtilLibrary.Application.CellTranslation;


namespace HMIGuiLibrary.Usercontrols.Subpanels
{
    public partial class RobotTABTCPDetailsUC : UserControl {

        public bool EditAllowed { get; private set; } = false;

        public RobotTABTCPDetailsUC() {
            InitializeComponent();

            CellSetup.LicenceCheckLazy(false);

            CellSetup.LanguageChangedEvent += LoadTranslation;
            CellSetup.UserRoleChangedEvent += ConfigureUserRole;

            LoadTranslation(null, EventArgs.Empty);
            ConfigureUserRole(null, new UserRoleChangedEventArgs(CellSetup.CurrentUserRole));
            Load();
        }

        private void Load() {
            if (CellSetup.LicenceCheckLazy(false))
            cbList.ItemsSource = CellSetup.FrameTCPWrappers;
            btnApply.IsEnabled = false;
            ucPose.SetEditable(false);
            Active_TCP();
        }

        private void LoadTranslation(object? sender, EventArgs e) {
            btnApply.Content = Translate.ApplyCore("APPLY");
        }

        private void ConfigureUserRole(object? sender, UserRoleChangedEventArgs e) {
            EditAllowed = e.NewRole != null && e.NewRole.CheckGranted(EPermission.ModifyTCPSelection);
            cbList.IsEnabled = true;
            btnApply.IsEnabled = false;
            cbList.SelectedIndex = 0;
        }

        private void OnLoaded(object sender, RoutedEventArgs e) {
            if (Window.GetWindow(this) != null) Window.GetWindow(this).Closing += OnClosing;
        }

        private void Apply_Click(object sender, RoutedEventArgs e) {
            cbList.IsEnabled = true;
            btnApply.IsEnabled = false;
            if (cbList.SelectedItem is FrameTCPWrapper frame_tcp) {
                frame_tcp.TCP = true;
                Active_TCP();
            }
            btnApply.IsEnabled = EditAllowed;
        }

        

        private void Active_TCP() {
            if (FrameTCPWrapper.activ_tcp != null) {
                tbDisplayName.Text = FrameTCPWrapper.activ_tcp.DisplayName.Text;
                tbId.Text = FrameTCPWrapper.activ_tcp.DisplayName.Text;
                tbParentFrame.Text = FrameTCPWrapper.activ_tcp.ParentFrame.DisplayName.Text;
                ucPose.SetFrom(FrameTCPWrapper.activ_tcp.Pose);
                ucPose.SetEditable(false);
            } else {
                tbDisplayName.Text = "";
                tbId.Text = "";
                tbParentFrame.Text = "";
                ucPose.SetFrom(null);
                Visibility = Visibility.Hidden;
            }
        }



        private void List_SelectionChanged(object sender, SelectionChangedEventArgs e) {
            if (cbList.SelectedItem is FrameTCPWrapper frame_tcp) {
                tbChangeId.Text = frame_tcp.DisplayName.Text;
                tbChangeParentFrame.Text = frame_tcp.ParentFrame.DisplayName.Text;
                btnApply.IsEnabled = EditAllowed;
            } else {
                btnApply.IsEnabled = false;
            }
        }

        private void OnClosing(object? sender, CancelEventArgs e) {
            CellSetup.LanguageChangedEvent -= LoadTranslation;
            CellSetup.UserRoleChangedEvent -= ConfigureUserRole;
        }
    }
}



