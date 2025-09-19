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
    public delegate void NewElementRequest();

    public partial class ListUC : UserControl {

        public bool ShowNew {
            get { return (bool)GetValue(ShowNewProperty); }
            set { SetValue(ShowNewProperty, value); }
        }

        public bool ShowDelete {
            get { return (bool)GetValue(ShowDeleteProperty); }
            set { SetValue(ShowDeleteProperty, value); }
        }

        public object? SelectedItem {
            get { return lbList.SelectedItem; }
            set {
                lbList.SelectedItem = value;
                UpdateSelectedListSelection();
            }
        }

        public int SelectedIndex {
            get { return lbList.SelectedIndex; }
            set {
                lbList.SelectedIndex = value;
                UpdateSelectedListSelection();
            }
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

        private WindowStateWatcher window_watcher;

        public SetDetailsEditable? CallbackSetDetailsEditable { get; set; } = null;
        public ElementAction? CallbackSetElementFrom { get; set; } = null;
        public ElementAction? CallbackSetElementTo { get; set; } = null;
        public ElementRequest? CallbackIsElementOfType { get; set; } = null;
        public ElementRequest? CallbackCanDeleteElement { get; set; } = null;
        public ElementRequest? CallbackRequestDeleteElement { get; set; } = null;
        public NewElementRequest? CallbackRequestNewElement { get; set; } = null;

        public ListUC() {
            InitializeComponent();
            window_watcher = new WindowStateWatcher(this);
            window_watcher.RegisterListForShutdownClearing(lbList);
        }

        public void ConfigureList<T>(ObservableCollection<T>? collection, bool evaluate_licence_for_list) {
            if (collection != null) window_watcher.LinkListToCollection(lbList, collection, evaluate_licence_for_list);

            CallbackSetDetailsEditable?.Invoke(false);
            CallbackSetElementFrom?.Invoke(null);
            btnNew.IsEnabled = CreateAllowed;
            btnEdit.IsEnabled = false;
            btnDelete.IsEnabled = false;
            btnApply.IsEnabled = false;
            btnCancel.IsEnabled = false;
            lbList.SelectedIndex = 0;
        }

        public void UserRoleChanged() {
            btnNew.IsEnabled = CreateAllowed;
            lbList.IsEnabled = true;
            CallbackSetDetailsEditable?.Invoke(false);
            btnApply.IsEnabled = false;
        }

        private void New_Click(object sender, RoutedEventArgs e) {
            CallbackRequestNewElement?.Invoke();
        }

        private void Edit_Click(object sender, RoutedEventArgs e) {
            if (CellSetup.LicenceCheckLazy(true)) {
                if (lbList.SelectedItem != null) {
                    lbList.IsEnabled = false;
                    CallbackSetDetailsEditable?.Invoke(true);
                    btnNew.IsEnabled = false;
                    btnEdit.IsEnabled = false;
                    btnDelete.IsEnabled = false;
                    btnApply.IsEnabled = true;
                    btnCancel.IsEnabled = true;
                }
            }
        }

        private void Delete_Click(object sender, RoutedEventArgs e) {
            if (lbList.SelectedItem != null && (CallbackIsElementOfType == null || CallbackIsElementOfType.Invoke(lbList.SelectedItem))) {
                if (CallbackRequestDeleteElement != null && CallbackRequestDeleteElement.Invoke(lbList.SelectedItem)) {
                    lbList.SelectedIndex = 0;
                    btnEdit.IsEnabled = false;
                    btnDelete.IsEnabled = false;
                }
            }
        }

        private void Apply_Click(object sender, RoutedEventArgs e) {
            lbList.IsEnabled = true;
            CallbackSetDetailsEditable?.Invoke(false);
            if (lbList.SelectedItem != null && (CallbackIsElementOfType == null || CallbackIsElementOfType.Invoke(lbList.SelectedItem))) {
                CallbackSetElementTo?.Invoke(lbList.SelectedItem);
                CallbackSetElementFrom?.Invoke(lbList.SelectedItem);
                btnDelete.IsEnabled = DeleteAllowed && (CallbackCanDeleteElement == null || CallbackCanDeleteElement.Invoke(lbList.SelectedItem));
            }
            btnNew.IsEnabled = CreateAllowed;
            btnEdit.IsEnabled = EditAllowed;
            btnApply.IsEnabled = false;
            btnCancel.IsEnabled = false;
        }

        private void Cancel_Click(object sender, RoutedEventArgs e) {
            lbList.IsEnabled = true;
            CallbackSetDetailsEditable?.Invoke(false);
            if (lbList.SelectedItem != null && (CallbackIsElementOfType == null || CallbackIsElementOfType.Invoke(lbList.SelectedItem))) {
                CallbackSetElementFrom?.Invoke(lbList.SelectedItem);
                btnDelete.IsEnabled = DeleteAllowed && (CallbackCanDeleteElement == null || CallbackCanDeleteElement.Invoke(lbList.SelectedItem));
            }
            btnNew.IsEnabled = CreateAllowed;
            btnEdit.IsEnabled = EditAllowed;
            btnApply.IsEnabled = false;
            btnCancel.IsEnabled = false;
        }

        private void List_SelectionChanged(object sender, SelectionChangedEventArgs e) {
            UpdateSelectedListSelection();
        }

        private void UpdateSelectedListSelection() {
            if (lbList.SelectedItem != null && (CallbackIsElementOfType == null || CallbackIsElementOfType.Invoke(lbList.SelectedItem))) {
                CallbackSetElementFrom?.Invoke(lbList.SelectedItem);
                btnEdit.IsEnabled = EditAllowed;
                btnDelete.IsEnabled = DeleteAllowed && (CallbackCanDeleteElement == null || CallbackCanDeleteElement.Invoke(lbList.SelectedItem));
            } else {
                CallbackSetElementFrom?.Invoke(null);
                btnNew.IsEnabled = CreateAllowed;
                btnEdit.IsEnabled = false;
                btnDelete.IsEnabled = false;
                btnApply.IsEnabled = false;
                btnCancel.IsEnabled = false;
            }
        }
    }
}
