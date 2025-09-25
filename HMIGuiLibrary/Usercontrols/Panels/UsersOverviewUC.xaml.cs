using HMIGuiLibrary.Elements;
using HMIGuiLibrary.Windows;
using HMIUtilLibrary.Application;
using HMIUtilLibrary.Datatypes.Cell;
using HMIUtilLibrary.Datatypes.Enums;
using System.Windows;
using System.Windows.Controls;
using Translate = HMIUtilLibrary.Application.CellTranslation;

namespace HMIGuiLibrary.Usercontrols.Panels {

    public partial class UsersOverviewUC : UserControl {

        public UsersOverviewUC() {
            InitializeComponent();
            CellSetup.LicenceCheckLazy(false);
            Load();
        }

        private void Load() {
            WindowStateWatcher window_watcher = new WindowStateWatcher(this);
            window_watcher.SubscribeToCellUserRoleChangedEvent(OnUserRoleChanged);

            ucList.CallbackIsElementOfType = OnElementTypeCheck;
            ucList.CallbackSetDetailsEditable = OnSetDetailsEditable;
            ucList.CallbackSetElementFrom = OnSetElementFrom;
            ucList.CallbackSetElementTo = OnSetElementTo;
            ucList.CallbackCanDeleteElement = OnCanDeleteElement;
            ucList.CallbackRequestDeleteElement = OnRequestDeleteElement;
            ucList.CallbackRequestNewElement = OnRequestNewElement;

            ucList.ConfigureList<User>(CellSetup.Users, false);
        }

        private void OnUserRoleChanged(UserRoleChangedEventArgs e) {
            ucList.CreateAllowed = CellSetup.CheckGranted(e.NewRole, EPermission.AddUsers);
            ucList.EditAllowed = CellSetup.CheckGranted(e.NewRole, EPermission.EditUsers);
            ucList.DeleteAllowed = CellSetup.CheckGranted(e.NewRole, EPermission.DeleteUsers);
            ucList.UserRoleChanged();
            ucList.SelectedItem = CellSetup.CurrentUser;
        }

        private bool OnElementTypeCheck(object? element) {
            return element is User;
        }

        private void OnSetDetailsEditable(bool editable) {
            ucDetails.SetEditableWithApplyCancelAccess(editable);
        }

        private void OnSetElementFrom(object? element) {
            if (element is User u) ucDetails.SetFrom(u);
        }

        private void OnSetElementTo(object? element) {
            if (element is User u) {
                ucDetails.SetTo(u);
                CellSetup.SaveAccessData();
            }
        }
        private void OnRequestNewElement() {
            if (CellSetup.LicenceCheckLazy(true)) {
                CreateUserWindow cu_w = new CreateUserWindow();
                cu_w.ShowDialog();
            }
        }

        private bool OnCanDeleteElement(object element) {
            return (element is User u) ? CellSetup.CanDeleteUser(u) : false;
        }

        private bool OnRequestDeleteElement(object element) {
            if (element is User user && CellSetup.LicenceCheckLazy(true)) {
                MessageBoxResult result = MessageBox.Show(Translate.Instance.Apply("[$DELETE_USER_CONFIRM_{user}]", "{user}", user.Username.Text), Translate.Instance.Apply("[$DELETE_USER_HEADER]"), MessageBoxButton.YesNo, MessageBoxImage.Question);
                if (result == MessageBoxResult.Yes) {
                    CellSetup.DeleteUser(user);
                    CellSetup.SaveAccessData();
                    return true;
                } else {
                    return false;
                }
            } else {
                return false;
            }
        }
    }
}
