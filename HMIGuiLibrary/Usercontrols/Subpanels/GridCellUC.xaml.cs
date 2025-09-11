using HMIGuiLibrary.Elements;
using HMIGuiLibrary.Themes;
using HMIGuiLibrary.Windows;
using HMIUtilLibrary.Application;
using HMIUtilLibrary.Datatypes.Cell;
using HMIUtilLibrary.Datatypes.Enums;
using System.Collections;
using System.ComponentModel;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using System.Windows.Threading;

namespace HMIGuiLibrary.Usercontrols.Subpanels {

    public static class GridCellColoring {
        public static IDictionary<EGridCellState, Brush> BackgroundBrush { get; private set; } = new Dictionary<EGridCellState, Brush>();
        public static IDictionary<EGridCellState, Brush> ForegroundBrush { get; private set; } = new Dictionary<EGridCellState, Brush>();

        static GridCellColoring() {
            BackgroundBrush.Add(EGridCellState.Empty, StylingHelper.GetBrush("Brushes.Empty"));
            BackgroundBrush.Add(EGridCellState.Raw, StylingHelper.GetBrush("Brushes.Raw"));
            BackgroundBrush.Add(EGridCellState.Processed, StylingHelper.GetBrush("Brushes.Good"));
            BackgroundBrush.Add(EGridCellState.Good, StylingHelper.GetBrush("Brushes.Good"));
            BackgroundBrush.Add(EGridCellState.Bad, StylingHelper.GetBrush("Brushes.Bad"));
            BackgroundBrush.Add(EGridCellState.Deactivated, StylingHelper.GetBrush("Brushes.Deactivated"));
            BackgroundBrush.Add(EGridCellState.Custom, StylingHelper.GetBrush("Brushes.Raw"));

            ForegroundBrush.Add(EGridCellState.Empty, StylingHelper.GetBrush("Brushes.Empty.Foreground"));
            ForegroundBrush.Add(EGridCellState.Raw, StylingHelper.GetBrush("Brushes.Raw.Foreground"));
            ForegroundBrush.Add(EGridCellState.Processed, StylingHelper.GetBrush("Brushes.Good.Foreground"));
            ForegroundBrush.Add(EGridCellState.Good, StylingHelper.GetBrush("Brushes.Good.Foreground"));
            ForegroundBrush.Add(EGridCellState.Bad, StylingHelper.GetBrush("Brushes.Bad.Foreground"));
            ForegroundBrush.Add(EGridCellState.Deactivated, StylingHelper.GetBrush("Brushes.Deactivated.Foreground"));
            ForegroundBrush.Add(EGridCellState.Custom, StylingHelper.GetBrush("Brushes.Raw.Foreground"));
        }
    }

    public partial class GridCellUC : UserControl, IDisposable {

        public GridCell Cell { get; private set; }

        private WindowStateWatcher? window_watcher;

        public GridCellUC(GridCell cell_) {
            Cell = cell_;

            InitializeComponent();
            Update();

            window_watcher = new WindowStateWatcher(this);
            window_watcher.SubscribeToCellUserRoleChangedEvent(OnUserRoleChanged);
            window_watcher.SubscribeToWindowClosedEvent(OnWindowClosed);

            Cell.PropertyChanged += Cell_PropertyChanged;
            Cell.GridCellDisposed += Cell_GridCellDisposed;
        }

        private void OnUserRoleChanged(UserRoleChangedEventArgs e) {
            bool enabled = CellSetup.CheckGranted(e.NewRole, EPermission.ChangeGrids);
            btnChange.IsEnabled = enabled;
            btnChange.Visibility = enabled ? Visibility.Visible : Visibility.Collapsed;
        }

        private void Update() {
            this.Dispatcher.InvokeAsync(new Action(() => {
                lblGridCellId.Content = Cell.Id;
                lblGridCellState.TranslationKey = Cell.CellState.GetTranslationKey();
                lblGridCellContent.Content = Cell.CellContent;
                Background = GridCellColoring.BackgroundBrush[Cell.CellState];
                Foreground = GridCellColoring.ForegroundBrush[Cell.CellState];
            }), DispatcherPriority.Normal);
        }

        private void Cell_PropertyChanged(object? sender, PropertyChangedEventArgs e) {
            Update();
        }

        private void Cell_GridCellDisposed(object? sender, EventArgs e) {
            Dispose();
        }

        private void btnChange_Click(object sender, RoutedEventArgs e) {
            ChangeGridCellWindow cgc_w = new ChangeGridCellWindow(Cell);
            cgc_w.ShowDialog();
        }

        private void OnWindowClosed() {
            Cell.PropertyChanged -= Cell_PropertyChanged;
        }

        public void Dispose() {
            Cell.PropertyChanged -= Cell_PropertyChanged;
            Cell.GridCellDisposed -= Cell_GridCellDisposed;

            foreach (Control child in GetLogicalChildCollection<Control>(this)) {
                if (child is IDisposable disposable) disposable.Dispose();
            }

            window_watcher?.Dispose();
            window_watcher = null;
        }

        private static List<T> GetLogicalChildCollection<T>(DependencyObject parent) where T : DependencyObject {
            List<T> logicalCollection = new List<T>();
            GetLogicalChildCollection(parent, logicalCollection);
            return logicalCollection;
        }

        private static void GetLogicalChildCollection<T>(DependencyObject parent, List<T> logicalCollection) where T : DependencyObject {
            IEnumerable children = LogicalTreeHelper.GetChildren(parent);
            foreach (object child in children) {
                if (child is DependencyObject depChild) {
                    if (child is T tchild) logicalCollection.Add(tchild);
                    GetLogicalChildCollection(depChild, logicalCollection);
                }
            }
        }
    }
}
