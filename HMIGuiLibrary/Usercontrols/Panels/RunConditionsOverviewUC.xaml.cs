using HMIGuiLibrary.Elements;
using HMIUtilLibrary.Application;
using HMIUtilLibrary.Datatypes.Cell;
using System.Windows.Controls;

namespace HMIGuiLibrary.Usercontrols.Panels {
    public partial class RunConditionsOverviewUC : UserControl {

        public RunConditionsOverviewUC() {
            InitializeComponent();
            Load();
        }

        private void Load() {
            WindowStateWatcher window_watcher = new WindowStateWatcher(this);
            IList<RunCondition> run_conditions = new List<RunCondition>();
            CellSetup.RootRunCondition.ListRunConditions(run_conditions);
            window_watcher.LinkListToCollection(lbList, run_conditions, true);
        }
    }
}
