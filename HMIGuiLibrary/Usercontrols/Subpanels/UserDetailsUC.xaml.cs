using HMIGuiLibrary.Elements;
using HMIGuiLibrary.Windows;
using HMIUtilLibrary.Application;
using HMIUtilLibrary.Datatypes.Cell;
using S7.Net;
using System.Runtime.CompilerServices;
using System.Windows;
using System.Windows.Controls;

namespace HMIGuiLibrary.Usercontrols.Subpanels {

    public partial class UserDetailsUC : UserControl {


        public static readonly DependencyProperty ShowButtonRenameUserProperty =  DependencyProperty.Register("ShowButtonRenameUser", typeof(bool), typeof(UserDetailsUC), new PropertyMetadata(true));

        public bool ShowButtonRenameUser {
            get {
                return (bool)GetValue(ShowButtonRenameUserProperty);
            }
            set {
                SetValue(ShowButtonRenameUserProperty, value);
            }
        }

        
        private User? user = null;

        public UserDetailsUC() {
            InitializeComponent();

            CellSetup.LicenceCheckLazy(false);

            Load();
        }

        private void Load() {
            WindowStateWatcher window_watcher = new WindowStateWatcher(this);
            window_watcher.LinkListToCollection(cbRole, CellSetup.Roles, false);
            window_watcher.RegisterListForShutdownClearing(icGrantedPermissions);
        }

        public void SetFrom(User? u) {
            if (u != null) {
                tbUsername.Text = u.Username.Text;

                foreach (Role role in CellSetup.Roles) {
                    if (role.Id.Equals(u.RoleId)) {
                        cbRole.SelectedItem = role;
                        icGrantedPermissions.ItemsSource = role.ListGrantedPermissions();
                    }
                }

                user = u;
                Visibility = Visibility.Visible;
            } else {
                tbUsername.Text = "";
                cbRole.SelectedItem = null;
                icGrantedPermissions.ItemsSource = null;
                user = null;
                Visibility = Visibility.Hidden;
            }
        }

        public void SetEditable(bool editable) {
            tbUsername.IsEnabled = editable;
            cbRole.IsEnabled = editable;
            btnChangePassword.IsEnabled = editable;
            btnChangeUsername.IsEnabled = editable;
        }

        public void SetEditable(bool change_display_name_enabled, bool change_password_enabled) {
            tbUsername.IsEnabled = change_display_name_enabled;
            cbRole.IsEnabled = false;
            btnChangePassword.IsEnabled = change_password_enabled;
            btnChangeUsername.IsEnabled = change_display_name_enabled;
        }

        public void SetTo(User? u) {
            if (u != null) {
                u.Username.Text = tbUsername.Text;
                u.RoleId = ((Role)cbRole.SelectedItem).Id;
            }
        }

        private void btnChangePassword_Click(object sender, RoutedEventArgs e) {
            if (user != null) {
                ChangePasswordWindow cp_w = new ChangePasswordWindow(user);
                cp_w.ShowDialog();
            }
        }

        private void cbRole_SelectionChanged(object sender, SelectionChangedEventArgs e) {
            if (cbRole.SelectedItem is Role role) {
                icGrantedPermissions.ItemsSource = role.ListGrantedPermissions();
            } else {
                icGrantedPermissions.ItemsSource = null;
            }
        }
        
        private void btnChangeUserName_Click (object sender, RoutedEventArgs e) {
            if (user != null) {
                StringInputBoxWindow cu_w = new StringInputBoxWindow("[$CHANGE_USER_NAME]","[$PLEASE_ENTER_NEW_USERNAME]:", CellSetup.CurrentUser?.Username?.Text ??"");
                cu_w.ShowDialog();
                if (cu_w.Input != null) {
                    if (CellSetup.CurrentUser != null) {
                        CellSetup.CurrentUser.Username.Text = cu_w.Input;}
                    CellSetup.SaveAccessData();
                }
                SetFrom(user);
            }
        }
    }
}
