using HMIGuiLibrary.Customcontrols;
using HMIGuiLibrary.Elements;
using HMIUtilLibrary.Application;
using System.Collections.ObjectModel;
using System.Windows;
using System.Windows.Controls;

namespace HMIGuiLibrary.Usercontrols.Subpanels {

    public delegate void SetDetailsEditable(bool editable);
    public delegate void ElementAction(object? element);
    public delegate bool ElementRequest(object element);

    public partial class ListUC : UserControl {

        public bool ShowNew {
            get { return (bool)GetValue(ShowNewProperty); }
            set { SetValue(ShowNewProperty, value); }
        }

        public bool ShowDelete {
            get { return (bool)GetValue(ShowDeleteProperty); }
            set { SetValue(ShowDeleteProperty, value); }
        }

        public static readonly DependencyProperty ShowNewProperty = DependencyProperty.Register("ShowNew", typeof(bool), typeof(ListUC), new PropertyMetadata(true, OnShowNewChanged));
        public static readonly DependencyProperty ShowDeleteProperty = DependencyProperty.Register("ShowDelete", typeof(bool), typeof(ListUC), new PropertyMetadata(true, OnShowDeleteChanged));

        private static void OnShowNewChanged(DependencyObject obj, DependencyPropertyChangedEventArgs e) {
            if (obj is ListUC l && e.NewValue is bool) {
                if (e.NewValue is bool new_value) l.btnNew.SetValue(TranslatedButton.VisibilityProperty, new_value ? Visibility.Visible : Visibility.Collapsed);
            }
        }

        private static void OnShowDeleteChanged(DependencyObject obj, DependencyPropertyChangedEventArgs e) {
            if (obj is ListUC l && e.NewValue is bool) {
                if (e.NewValue is bool new_value) l.btnDelete.SetValue(TranslatedButton.VisibilityProperty, new_value ? Visibility.Visible : Visibility.Collapsed);
            }
        }

        public bool CreateAllowed { get; set; } = false;
        public bool EditAllowed { get; set; } = false;
        public bool DeleteAllowed { get; set; } = false;

        public SetDetailsEditable? CallbackSetDetailsEditable { get; set; } = null;
        public ElementAction? CallbackSetElementFrom { get; set; } = null;
        public ElementAction? CallbackSetElementTo { get; set; } = null;
        public ElementRequest? CallbackIsElementOfType { get; set; } = null;
        public ElementRequest? CallbackCanDeleteElement { get; set; } = null;
        public ElementRequest? CallbackRequestDeleteElement { get; set; } = null;

        public ListUC() {
            InitializeComponent();
        }

        public void ConfigureList<T>(ObservableCollection<T> collection) {
            WindowStateWatcher window_watcher = new WindowStateWatcher(this);
            window_watcher.LinkListToCollection(cbList, collection, true);

            CallbackSetDetailsEditable?.Invoke(false);
            CallbackSetElementFrom?.Invoke(null);
            btnNew.IsEnabled = CreateAllowed;
            btnEdit.IsEnabled = false;
            btnDelete.IsEnabled = false;
            btnApply.IsEnabled = false;
            btnCancel.IsEnabled = false;
            cbList.SelectedIndex = 0;
        }

        public void UserRoleChanged() {
            btnNew.IsEnabled = CreateAllowed;
            cbList.IsEnabled = true;
            CallbackSetDetailsEditable?.Invoke(false);
            btnApply.IsEnabled = false;
        }

        private void Edit_Click(object sender, RoutedEventArgs e) {
            if (CellSetup.LicenceCheckLazy(true)) {
                if (cbList.SelectedItem != null) {
                    cbList.IsEnabled = false;
                    CallbackSetDetailsEditable?.Invoke(true);
                    btnNew.IsEnabled = false;
                    btnEdit.IsEnabled = false;
                    btnDelete.IsEnabled = false;
                    btnApply.IsEnabled = true;
                    btnCancel.IsEnabled = true;
                }
            }
        }

        private void Apply_Click(object sender, RoutedEventArgs e) {
            cbList.IsEnabled = true;
            CallbackSetDetailsEditable?.Invoke(false);
            if (cbList.SelectedItem != null && (CallbackIsElementOfType == null || CallbackIsElementOfType.Invoke(cbList.SelectedItem))) {
                CallbackSetElementTo?.Invoke(cbList.SelectedItem);
                CallbackSetElementFrom?.Invoke(cbList.SelectedItem);
                btnDelete.IsEnabled = DeleteAllowed && (CallbackCanDeleteElement == null || CallbackCanDeleteElement.Invoke(cbList.SelectedItem));
            }
            btnNew.IsEnabled = CreateAllowed;
            btnEdit.IsEnabled = EditAllowed;
            btnApply.IsEnabled = false;
            btnCancel.IsEnabled = false;
        }

        private void Cancel_Click(object sender, RoutedEventArgs e) {
            cbList.IsEnabled = true;
            CallbackSetDetailsEditable?.Invoke(false);
            if (cbList.SelectedItem != null && (CallbackIsElementOfType == null || CallbackIsElementOfType.Invoke(cbList.SelectedItem))) {
                CallbackSetElementFrom?.Invoke(cbList.SelectedItem);
                btnDelete.IsEnabled = DeleteAllowed && (CallbackCanDeleteElement == null || CallbackCanDeleteElement.Invoke(cbList.SelectedItem));
            }
            btnNew.IsEnabled = CreateAllowed;
            btnEdit.IsEnabled = EditAllowed;
            btnApply.IsEnabled = false;
            btnCancel.IsEnabled = false;
        }

        private void List_SelectionChanged(object sender, SelectionChangedEventArgs e) {
            if (cbList.SelectedItem != null && (CallbackIsElementOfType == null || CallbackIsElementOfType.Invoke(cbList.SelectedItem))) {
                CallbackSetElementFrom?.Invoke(cbList.SelectedItem);
                btnEdit.IsEnabled = EditAllowed;
                btnDelete.IsEnabled = DeleteAllowed && (CallbackCanDeleteElement == null || CallbackCanDeleteElement.Invoke(cbList.SelectedItem));
            } else {
                CallbackSetElementFrom?.Invoke(null);
                btnNew.IsEnabled = CreateAllowed;
                btnEdit.IsEnabled = false;
                btnDelete.IsEnabled = false;
                btnApply.IsEnabled = false;
                btnCancel.IsEnabled = false;
            }
        }

        private void Delete_Click(object sender, RoutedEventArgs e) {
            if (cbList.SelectedItem != null && (CallbackIsElementOfType == null || CallbackIsElementOfType.Invoke(cbList.SelectedItem))) {
                if (CallbackRequestDeleteElement != null && CallbackRequestDeleteElement.Invoke(cbList.SelectedItem)){
                    btnEdit.IsEnabled = false;
                    btnDelete.IsEnabled = false;
                }
            }
        }
    }
}
