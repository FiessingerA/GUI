using HMIGuiLibrary.Elements;
using HMIUtilLibrary.Application;
using HMIUtilLibrary.Datatypes.Cell;
using HMIUtilLibrary.Datatypes.Enums;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;

namespace HMIGuiLibrary.Usercontrols.Panels {
    public partial class GoalsOverviewUC : UserControl {

        public bool EditAllowed { get; private set; } = false;

        public GoalsOverviewUC() {
            InitializeComponent();
            Load();
        }

        private void Load() {
            if (CellSetup.LicenceCheckLazy(false)) {
                WindowStateWatcher window_watcher = new WindowStateWatcher(this);
                window_watcher.SubscribeToCellUserRoleChangedEvent(OnUserRoleChanged);
                window_watcher.LinkListToCollection(cbList, CellSetup.Goals, true);
            }
            ucDetails.SetEditable(false);
            ucDetails.SetFrom(null);
            btnEdit.IsEnabled = false;
            svgbtnEdit.Fill = Brushes.Gray;
            btnApply.IsEnabled = false;
            svgbtnApply.Fill = Brushes.Gray;
            btnCancel.IsEnabled = false;
            svgbtnCancel.Fill = Brushes.Gray;
            cbList.SelectedIndex = -1;
        }

        private void OnUserRoleChanged(UserRoleChangedEventArgs e) {
            EditAllowed = CellSetup.CheckGranted(e.NewRole, EPermission.ModifyGoals);
            cbList.IsEnabled = true;
            ucDetails.SetEditable(false);
            btnApply.IsEnabled = false;
            svgbtnApply.Fill = Brushes.Gray;
            cbList.SelectedIndex = 0;
        }

        private void Edit_Click(object sender, RoutedEventArgs e) {
            if (cbList.SelectedItem != null) {
                cbList.IsEnabled = false;
                ucDetails.SetEditable(true);
                btnEdit.IsEnabled = false;
                svgbtnEdit.Fill = Brushes.Gray;
                btnApply.IsEnabled = true;
                svgbtnApply.Fill = Brushes.Black;
                btnCancel.IsEnabled = true;
                svgbtnCancel.Fill = Brushes.Black;
            }
        }

        private void Apply_Click(object sender, RoutedEventArgs e) {
            cbList.IsEnabled = true;
            ucDetails.SetEditable(false);
            if (cbList.SelectedItem is CellGoal goal) {
                ucDetails.SetTo(goal);
                ucDetails.SetFrom(goal);
                CellSetup.SaveGoals();
            }
            btnEdit.IsEnabled = true;
            svgbtnEdit.Fill = Brushes.Black;
            btnApply.IsEnabled = false;
            svgbtnApply.Fill = Brushes.Gray;
            btnCancel.IsEnabled = false;
            svgbtnCancel.Fill = Brushes.Gray;
        }

        private void Cancel_Click(object sender, RoutedEventArgs e) {
            cbList.IsEnabled = true;
            ucDetails.SetEditable(false);
            if (cbList.SelectedItem is CellGoal goal) {
                ucDetails.SetFrom(goal);
            }
            btnEdit.IsEnabled = true;
            svgbtnEdit.Fill = Brushes.Black;
            btnApply.IsEnabled = false;
            svgbtnApply.Fill = Brushes.Gray;
            btnCancel.IsEnabled = false;
            svgbtnCancel.Fill = Brushes.Gray;
        }

        private void List_SelectionChanged(object sender, SelectionChangedEventArgs e) {
            if (cbList.SelectedItem is CellGoal goal) {
                ucDetails.SetFrom(goal);
                btnEdit.IsEnabled = EditAllowed;
                svgbtnEdit.Fill = EditAllowed ? Brushes.Black : Brushes.Gray;
            } else {
                ucDetails.SetFrom(null);
                btnEdit.IsEnabled = false;
                svgbtnEdit.Fill = Brushes.Gray;
                btnApply.IsEnabled = false;
                svgbtnApply.Fill = Brushes.Gray;
                btnCancel.IsEnabled = false;
                svgbtnCancel.Fill = Brushes.Gray;
            }
        }
    }
}
