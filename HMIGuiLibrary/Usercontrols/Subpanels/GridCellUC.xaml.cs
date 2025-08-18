using HMIGuiLibrary.Windows;
using HMIUtilLibrary.Application;
using HMIUtilLibrary.Datatypes.Basic;
using HMIUtilLibrary.Datatypes.Cell;
using HMIUtilLibrary.Datatypes.Enums;
using HMIUtilLibrary.Datatypes.Interfaces;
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
            BackgroundBrush.Add(EGridCellState.Empty, new SolidColorBrush(Colors.LightGray));
            BackgroundBrush.Add(EGridCellState.Raw, new SolidColorBrush(Colors.LightBlue));
            BackgroundBrush.Add(EGridCellState.Processed, new SolidColorBrush(Colors.LightGreen));
            BackgroundBrush.Add(EGridCellState.Good, new SolidColorBrush(Colors.LightGreen));
            BackgroundBrush.Add(EGridCellState.Bad, new SolidColorBrush((Color)ColorConverter.ConvertFromString("#FFAFAF")));
            BackgroundBrush.Add(EGridCellState.Deactivated, new SolidColorBrush(Colors.DarkGray));
            BackgroundBrush.Add(EGridCellState.Custom, new SolidColorBrush(Colors.LightBlue));

            ForegroundBrush.Add(EGridCellState.Empty, new SolidColorBrush(Colors.Black));
            ForegroundBrush.Add(EGridCellState.Raw, new SolidColorBrush(Colors.Black));
            ForegroundBrush.Add(EGridCellState.Processed, new SolidColorBrush(Colors.Black));
            ForegroundBrush.Add(EGridCellState.Good, new SolidColorBrush(Colors.Black));
            ForegroundBrush.Add(EGridCellState.Bad, new SolidColorBrush(Colors.Black));
            ForegroundBrush.Add(EGridCellState.Deactivated, new SolidColorBrush(Colors.Black));
            ForegroundBrush.Add(EGridCellState.Custom, new SolidColorBrush(Colors.Black));
        }
    }

    public partial class GridCellUC : UserControl, INotifyChildPropertyChanged, IDisposable {

        public event PropertyChangedEventHandler? PropertyChanged;

        public GridCell Cell { get; private set; }

        public TranslateableProperty TranslatedGridCellState { get; set; }

        public GridCellUC(GridCell cell_) {
            Cell = cell_;
            TranslatedGridCellState = new TranslateableProperty("[$" + Cell.CellState.GetTranslationKey() + "]", this, nameof(TranslatedGridCellState));

            InitializeComponent();
            Update();

            Cell.PropertyChanged += Cell_PropertyChanged;
            CellSetup.UserRoleChangedEvent += ConfigureUserRole;

            ConfigureUserRole(null, new UserRoleChangedEventArgs(CellSetup.CurrentUserRole));
        }

        private void ConfigureUserRole(object? sender, UserRoleChangedEventArgs e) {
            bool enabled = e.NewRole != null && e.NewRole.CheckGranted(EPermission.ChangeGrids);
            btnChange.IsEnabled = enabled;
            btnChange.Visibility = enabled ? Visibility.Visible : Visibility.Collapsed;
        }

        private void Update() {
            this.Dispatcher.InvokeAsync(new Action(() => {
                TranslatedGridCellState.Key = "[$" + Cell.CellState.GetTranslationKey() + "]";
                Background = GridCellColoring.BackgroundBrush[Cell.CellState];
                Foreground = GridCellColoring.ForegroundBrush[Cell.CellState];
            }), DispatcherPriority.Normal);
        }

        private void OnLoaded(object sender, RoutedEventArgs e) {
            if (Window.GetWindow(this) != null) Window.GetWindow(this).Closing += OnClosing;
        }

        private void Cell_PropertyChanged(object? sender, PropertyChangedEventArgs e) {
            Update();
        }

        private void btnChange_Click(object sender, RoutedEventArgs e) {
            ChangeGridCellWindow cgc_w = new ChangeGridCellWindow(Cell);
            cgc_w.ShowDialog();
        }

        private void OnClosing(object? sender, CancelEventArgs e) {
            // unsubscribe from all events
            if (Window.GetWindow(this) != null) Window.GetWindow(this).Closing -= OnClosing;
            Cell.PropertyChanged -= Cell_PropertyChanged;
            CellSetup.UserRoleChangedEvent -= ConfigureUserRole;
            TranslatedGridCellState.Dispose();
        }

        public void OnPropertyChanged(string property_name) {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(property_name));
        }

        public void Dispose() {
            OnClosing(this, new CancelEventArgs());
        }
    }
}
