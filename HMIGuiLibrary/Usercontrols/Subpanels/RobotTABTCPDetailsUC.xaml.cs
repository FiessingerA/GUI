using HMIUtilLibrary.Application;
using System.ComponentModel;
using System.Windows;
using System.Windows.Controls;
using Frame = HMIUtilLibrary.Datatypes.Cell.Frame;
using FrameTCPWrapper = HMIUtilLibrary.Datatypes.Cell.FrameTCPWrapper;
using Translate = HMIUtilLibrary.Application.CellTranslation;


namespace HMIGuiLibrary.Usercontrols.Subpanels
{
    public partial class RobotTABTCPDetailsUC : UserControl {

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
            
            cbList.ItemsSource = CellSetup.CuboidZones;
            btnApply.IsEnabled = false;
            btnCancel.IsEnabled = false;
            if (FrameTCPWrapper.activ_tcp != null) {
                tbDisplayName.Text = FrameTCPWrapper.activ_tcp.DisplayName.Text;
                tbId.Text = FrameTCPWrapper.activ_tcp.DisplayName.Text;
                tbParentFrame.Text = FrameTCPWrapper.activ_tcp.ParentFrame.DisplayName.Text;
                ucPose.SetFrom(FrameTCPWrapper.activ_tcp.Pose);
            } else {
                tbDisplayName.Text = "";
                tbId.Text = "";
                tbParentFrame.Text = "";
                ucPose.SetFrom(null);
                Visibility = Visibility.Hidden;
            } 
        }

        private void LoadTranslation(object? sender, EventArgs e) {
            btnApply.Content = Translate.ApplyCore("APPLY");
            btnCancel.Content = Translate.ApplyCore("CANCEL");
        }

        private void ConfigureUserRole(object? sender, UserRoleChangedEventArgs e) {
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
            btnCancel.IsEnabled = false;
        }

        private void Cancel_Click(object sender, RoutedEventArgs e) {
            cbList.IsEnabled = true;
            btnApply.IsEnabled = false;
            btnCancel.IsEnabled = false;
        }

        private void List_SelectionChanged(object sender, SelectionChangedEventArgs e) {
            if (cbList.SelectedItem is FrameTCPWrapper frame_tcp) {
                tbChangeId.Text = frame_tcp.DisplayName.Text;
                tbChangeParentFrame.Text = frame_tcp.ParentFrame.DisplayName.Text;
            } else {
                btnApply.IsEnabled = false;
                btnCancel.IsEnabled = false;
            }
        }

        private void OnClosing(object? sender, CancelEventArgs e) {
            CellSetup.LanguageChangedEvent -= LoadTranslation;
            CellSetup.UserRoleChangedEvent -= ConfigureUserRole;
        }
    }
}



