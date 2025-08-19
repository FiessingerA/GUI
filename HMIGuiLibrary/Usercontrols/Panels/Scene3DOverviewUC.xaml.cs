using HelixToolkit.Wpf;
using HMIGuiLibrary.Elements;
using HMIUtilLibrary.Application;
using HMIUtilLibrary.Datatypes.Basic;
using HMIUtilLibrary.Datatypes.Cell;
using HMIUtilLibrary.Robots;
using System.ComponentModel;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Media;
using System.Windows.Media.Media3D;
using Frame = HMIUtilLibrary.Datatypes.Cell.Frame;

namespace HMIGuiLibrary.Usercontrols.Panels {
    public partial class Scene3DOverviewUC : UserControl, INotifyPropertyChanged {

        public event PropertyChangedEventHandler? PropertyChanged;

        private bool frame_cosys_visible = true;
        private bool frame_arrows_visible = true;
        private bool goals_cosys_visible = true;
        private bool goals_arrows_visible = true;
        private bool grid_cosys_visible = true;
        private bool cuboid_zones_visible = true;
        private bool traces_visible = true;

        public bool FrameCosysVisible {

            get {
                return frame_cosys_visible;
            }

            private set {
                frame_cosys_visible = value;
                OnPropertyChanged(nameof(FrameCosysVisible));
            }
        }

        public bool FrameArrowsVisible {

            get {
                return frame_arrows_visible;
            }

            private set {
                frame_arrows_visible = value;
                OnPropertyChanged(nameof(FrameArrowsVisible));
            }
        }

        public bool GoalCosysVisible {

            get {
                return goals_cosys_visible;
            }

            private set {
                goals_cosys_visible = value;
                OnPropertyChanged(nameof(GoalCosysVisible));
            }
        }

        public bool GoalArrowsVisible {

            get {
                return goals_arrows_visible;
            }

            private set {
                goals_arrows_visible = value;
                OnPropertyChanged(nameof(GoalArrowsVisible));
            }
        }

        public bool GridCosysVisible {

            get {
                return grid_cosys_visible;
            }

            private set {
                grid_cosys_visible = value;
                OnPropertyChanged(nameof(GridCosysVisible));
            }
        }

        public bool CuboidZonesVisible {

            get {
                return cuboid_zones_visible;
            }

            private set {
                cuboid_zones_visible = value;
                OnPropertyChanged(nameof(CuboidZonesVisible));
            }
        }

        public bool TracesVisible {

            get {
                return traces_visible;
            }

            private set {
                traces_visible = value;
                OnPropertyChanged(nameof(TracesVisible));
            }
        }

        private IDictionary<Frame, CoordinateSystem3D> frame_cosys = new Dictionary<Frame, CoordinateSystem3D>();
        private IDictionary<CartesianCellGoal, CoordinateSystem3D> goal_cosys = new Dictionary<CartesianCellGoal, CoordinateSystem3D>();

        private IDictionary<Frame, BaseArrow3D> frame_arrows = new Dictionary<Frame, BaseArrow3D>();
        private IDictionary<CartesianCellGoal, BaseArrow3D> goal_arrows = new Dictionary<CartesianCellGoal, BaseArrow3D>();

        private IDictionary<HMIUtilLibrary.Datatypes.Cell.Grid, Grid3D> grids_3d = new Dictionary<HMIUtilLibrary.Datatypes.Cell.Grid, Grid3D>();
        private IDictionary<CuboidZone, Cuboid3D> cuboid_boxes = new Dictionary<CuboidZone, Cuboid3D>();
        private IDictionary<IRobotController, Trace3D> traces = new Dictionary<IRobotController, Trace3D>();

        public Scene3DOverviewUC() {
            InitializeComponent();

            CellSetup.LicenceCheckLazy(false);

            Load();
        }

        private void Load() {
            FillViewport();
            chkShowFrames.IsChecked = true;
            chkShowGoals.IsChecked = true;
            chkShowGrids.IsChecked = true;
            chkShowCuboidZones.IsChecked = true;
            chkShowTraces.IsChecked = true;
            chkShowParentArrows.IsChecked = true;

            WindowStateWatcher window_watcher = new WindowStateWatcher(this);
            window_watcher.SubscribeToCellGridStructureModifiedEvent(OnGridStructureModified);
            window_watcher.SubscribeToWindowClosedEvent(OnWindowClosed);
        }

        private void FillViewport() {
            vpViewport.Children.Clear();
            frame_cosys.Clear();
            goal_cosys.Clear();
            frame_arrows.Clear();
            goal_arrows.Clear();
            grids_3d.Clear();
            cuboid_boxes.Clear();

            if (!CellSetup.LicenceCheckLazy(false)) return;

            vpViewport.Children.Add(new DefaultLights());
            GridLinesVisual3D grid3d = new GridLinesVisual3D() {
                Width = 5,
                Normal = new Vector3D(0, 0, 1),
                Length = 5,
                MinorDistance = 0.1,
                MajorDistance = 1.0,
                Fill = Brushes.Gray,
                Thickness = 0.005
            };
            vpViewport.Children.Add(grid3d);

            foreach (Frame f in CellSetup.Frames) {
                CoordinateSystem3D cs3d = CreateCoordinateSystem(f.Pose, f.DisplayName);
                BindingOperations.SetBinding(cs3d, CoordinateSystem3D.AreAllVisibleProperty, new Binding() { Source = this, Path = new PropertyPath("FrameCosysVisible"), Mode = BindingMode.OneWay });
                BindingOperations.SetBinding(cs3d, CoordinateSystem3D.IsIndividualVisibleProperty, new Binding() { Source = f, Path = new PropertyPath("Visible"), Mode = BindingMode.OneWay });

                if (f.ParentFrame != null && frame_cosys.ContainsKey(f.ParentFrame)) {
                    BaseArrow3D ba3d = CreatePoseParentArrow(f.Pose);
                    BindingOperations.SetBinding(ba3d, BaseArrow3D.AreAllVisibleProperty, new Binding() { Source = this, Path = new PropertyPath("FrameArrowsVisible"), Mode = BindingMode.OneWay });
                    BindingOperations.SetBinding(ba3d, BaseArrow3D.IsIndividualVisibleProperty, new Binding() { Source = f, Path = new PropertyPath("Visible"), Mode = BindingMode.OneWay });
                    frame_cosys[f.ParentFrame].Children.Add(cs3d);
                    frame_cosys[f.ParentFrame].Children.Add(ba3d);
                    frame_arrows.Add(f, ba3d);
                } else {
                    vpViewport.Children.Add(cs3d);
                }

                frame_cosys.Add(f, cs3d);
            }

            foreach (CellGoal g in CellSetup.Goals) {
                if ((g is CartesianCellGoal cg) && frame_cosys.ContainsKey(cg.ParentFrame)) {
                    CoordinateSystem3D cs3d = CreateCoordinateSystem(cg.Pose, g.DisplayName);
                    BindingOperations.SetBinding(cs3d, CoordinateSystem3D.AreAllVisibleProperty, new Binding() { Source = this, Path = new PropertyPath("GoalCosysVisible"), Mode = BindingMode.OneWay });
                    BindingOperations.SetBinding(cs3d, CoordinateSystem3D.IsIndividualVisibleProperty, new Binding() { Source = g, Path = new PropertyPath("Visible"), Mode = BindingMode.OneWay });
                    BaseArrow3D ba3d = CreatePoseParentArrow(cg.Pose);
                    BindingOperations.SetBinding(ba3d, BaseArrow3D.AreAllVisibleProperty, new Binding() { Source = this, Path = new PropertyPath("GoalArrowsVisible"), Mode = BindingMode.OneWay });
                    BindingOperations.SetBinding(ba3d, BaseArrow3D.IsIndividualVisibleProperty, new Binding() { Source = g, Path = new PropertyPath("Visible"), Mode = BindingMode.OneWay });
                    frame_cosys[cg.ParentFrame].Children.Add(cs3d);
                    frame_cosys[cg.ParentFrame].Children.Add(ba3d);
                    goal_cosys.Add(cg, cs3d);
                    goal_arrows.Add(cg, ba3d);
                }
            }

            foreach (HMIUtilLibrary.Datatypes.Cell.Grid g in CellSetup.Grids) {
                if (g != null && g.GridFrame != null && frame_cosys.ContainsKey(g.GridFrame)) {
                    if (g.CreateCellMarkers) {
                        Grid3D grid_3d = CreateGrid3D(g);
                        frame_cosys[g.GridFrame].Children.Add(grid_3d);
                        grids_3d.Add(g, grid_3d);
                    }
                }
            }

            foreach (CuboidZone c in CellSetup.CuboidZones) {
                if (c != null && c.CuboidZoneFrame != null && frame_cosys.ContainsKey(c.CuboidZoneFrame)) {
                    Cuboid3D cuboid_3d = CreatCuboid3D(c);
                    frame_cosys[c.CuboidZoneFrame].Children.Add(cuboid_3d);
                    cuboid_boxes.Add(c, cuboid_3d);
                }
            }

            chkShowGrids.Visibility = grids_3d.Count > 0 ? Visibility.Visible : Visibility.Collapsed;
            chkShowCuboidZones.Visibility = cuboid_boxes.Count > 0 ? Visibility.Visible : Visibility.Collapsed;
            chkShowTraces.Visibility = traces.Count > 0 ? Visibility.Visible : Visibility.Collapsed;
        }

        public void AddRobotTrace(IRobotController controller, Frame reference_frame, Frame acting_frame, Color color) {
            if (controller.RobotBase != null) {
                Trace3D trace_3d = new Trace3D(reference_frame, acting_frame);
                trace_3d.TraceColor = color;
                frame_cosys[reference_frame].Children.Add(trace_3d);
                traces.Add(controller, trace_3d);

                BindingOperations.SetBinding(trace_3d, Trace3D.AreAllVisibleProperty, new Binding() { Source = this, Path = new PropertyPath("TracesVisible"), Mode = BindingMode.OneWay });

                controller.RobotStateUpdatedEvent += Controller_RobotStateUpdatedEvent;
                chkShowTraces.Visibility = Visibility.Visible;
            }
        }

        private void Controller_RobotStateUpdatedEvent(object? sender, EventArgs e) {

            if (sender is IRobotController controller) {
                if (traces.ContainsKey(controller)) {
                    Trace3D trace_3d = traces[controller];
                    Position p = CellSetup.CalculateTotalTransform(trace_3d.ReferenceFrame, trace_3d.ActingFrame).Position;
                    Position? last = trace_3d.GetLastPoint();

                    if (last != null) {
                        if ((p - last).Length() >= 5.0) trace_3d.AppendPoint(p);
                    } else {
                        trace_3d.AppendPoint(p);
                    }
                }
            }

        }

        private Transform3DGroup CreateTransform3DGroupWithBinding(Pose pose) {
            Transform3DGroup t3dg = new Transform3DGroup();
            TranslateTransform3D tt3d = new TranslateTransform3D(pose.Position.MediaVector);
            QuaternionRotation3D qr3d = new QuaternionRotation3D(pose.Rotation.MediaQuaternion);
            RotateTransform3D rt3d = new RotateTransform3D(qr3d);
            t3dg.Children.Add(rt3d);
            t3dg.Children.Add(tt3d);

            BindingOperations.SetBinding(tt3d, TranslateTransform3D.OffsetXProperty, new Binding() { Source = pose.Position, Path = new PropertyPath("MediaPoint.X"), Mode = BindingMode.OneWay });
            BindingOperations.SetBinding(tt3d, TranslateTransform3D.OffsetYProperty, new Binding() { Source = pose.Position, Path = new PropertyPath("MediaPoint.Y"), Mode = BindingMode.OneWay });
            BindingOperations.SetBinding(tt3d, TranslateTransform3D.OffsetZProperty, new Binding() { Source = pose.Position, Path = new PropertyPath("MediaPoint.Z"), Mode = BindingMode.OneWay });

            BindingOperations.SetBinding(qr3d, QuaternionRotation3D.QuaternionProperty, new Binding() { Source = pose.Rotation, Path = new PropertyPath("MediaQuaternion"), Mode = BindingMode.OneWay });

            return t3dg;
        }

        private CoordinateSystem3D CreateCoordinateSystem(Pose pose, TranslateableProperty name) {
            CoordinateSystem3D cs3d = new CoordinateSystem3D();

            cs3d.Transform = CreateTransform3DGroupWithBinding(pose);
            cs3d.ArrowLength = 0.1;

            BindingOperations.SetBinding(cs3d, CoordinateSystem3D.NameProperty, new Binding() { Source = name, Path = new PropertyPath("Text"), Mode = BindingMode.OneWay });
            return cs3d;
        }

        private BaseArrow3D CreatePoseParentArrow(Pose pose) {
            BaseArrow3D ba3d = new BaseArrow3D {
                ArrowGoal = pose.Position.MediaPoint,
            };

            BindingOperations.SetBinding(ba3d, BaseArrow3D.ArrowGoalProperty, new Binding() { Source = pose.Position, Path = new PropertyPath("MediaPoint"), Mode = BindingMode.OneWay });

            return ba3d;
        }

        private Grid3D CreateGrid3D(HMIUtilLibrary.Datatypes.Cell.Grid grid) {
            Grid3D grid3d = new Grid3D();
            grid3d.ArrowLength = 0.05;

            BindingOperations.SetBinding(grid3d, Grid3D.NameProperty, new Binding() { Source = grid.DisplayName, Path = new PropertyPath("Text"), Mode = BindingMode.OneWay });
            BindingOperations.SetBinding(grid3d, Grid3D.IsIndividualVisibleProperty, new Binding() { Source = grid, Path = new PropertyPath("Visible"), Mode = BindingMode.OneWay });
            BindingOperations.SetBinding(grid3d, Grid3D.AreAllVisibleProperty, new Binding() { Source = this, Path = new PropertyPath("GridCosysVisible"), Mode = BindingMode.OneWay });

            int i = 1;
            foreach (string key in grid.GetCellOrder()) {
                GridCell? gc = grid.GetCell(key);
                if (gc != null) {
                    CoordinateSystem3D cell = new CoordinateSystem3D();
                    cell.Transform = CreateTransform3DGroupWithBinding(gc.CellPose);
                    cell.Name = i.ToString();
                    grid3d.AddCell(cell);
                    i++;
                }
            }

            return grid3d;
        }
        private Cuboid3D CreatCuboid3D(CuboidZone c) {

            Cuboid3D cuboid3d = new Cuboid3D();

            BindingOperations.SetBinding(cuboid3d, Cuboid3D.NameProperty, new Binding() { Source = c.DisplayName, Path = new PropertyPath("Text"), Mode = BindingMode.OneWay });
            BindingOperations.SetBinding(cuboid3d, Cuboid3D.IsIndividualVisibleProperty, new Binding() { Source = c, Path = new PropertyPath("Visible"), Mode = BindingMode.OneWay });
            BindingOperations.SetBinding(cuboid3d, Cuboid3D.AreAllVisibleProperty, new Binding() { Source = this, Path = new PropertyPath("CuboidZonesVisible"), Mode = BindingMode.OneWay });

            BindingOperations.SetBinding(cuboid3d, Cuboid3D.CuboidLengthProperty, new Binding() { Source = c, Path = new PropertyPath("Dimensions.X"), Mode = BindingMode.OneWay });
            BindingOperations.SetBinding(cuboid3d, Cuboid3D.CuboidWidthProperty, new Binding() { Source = c, Path = new PropertyPath("Dimensions.Y"), Mode = BindingMode.OneWay });
            BindingOperations.SetBinding(cuboid3d, Cuboid3D.CuboidHeightProperty, new Binding() { Source = c, Path = new PropertyPath("Dimensions.Z"), Mode = BindingMode.OneWay });

            BindingOperations.SetBinding(cuboid3d, Cuboid3D.PositionCenterOffsetXProperty, new Binding() { Source = c, Path = new PropertyPath("FrameCenterPointOffset.X"), Mode = BindingMode.OneWay });
            BindingOperations.SetBinding(cuboid3d, Cuboid3D.PositionCenterOffsetYProperty, new Binding() { Source = c, Path = new PropertyPath("FrameCenterPointOffset.Y"), Mode = BindingMode.OneWay });
            BindingOperations.SetBinding(cuboid3d, Cuboid3D.PositionCenterOffsetZProperty, new Binding() { Source = c, Path = new PropertyPath("FrameCenterPointOffset.Z"), Mode = BindingMode.OneWay });

            return cuboid3d;
        }

        private void Show_Changed(object sender, RoutedEventArgs e) {
            FrameCosysVisible = (chkShowFrames.IsChecked == true);
            FrameArrowsVisible = (chkShowFrames.IsChecked == true) && (chkShowParentArrows.IsChecked == true);
            GoalCosysVisible = (chkShowGoals.IsChecked == true);
            GoalArrowsVisible = (chkShowGoals.IsChecked == true) && (chkShowParentArrows.IsChecked == true);
            GridCosysVisible = (chkShowGrids.IsChecked == true);
            CuboidZonesVisible = (chkShowCuboidZones.IsChecked == true);
            TracesVisible = (chkShowTraces.IsChecked == true);
        }

        private void OnWindowClosed() {
            foreach (CoordinateSystem3D cs3d in frame_cosys.Values) {
                BindingOperations.ClearAllBindings(cs3d);
            }
            frame_cosys.Clear();

            foreach (CoordinateSystem3D cs3d in goal_cosys.Values) {
                BindingOperations.ClearAllBindings(cs3d);
            }
            goal_cosys.Clear();

            foreach (BaseArrow3D ba3d in frame_arrows.Values) {
                BindingOperations.ClearAllBindings(ba3d);
            }
            frame_arrows.Clear();

            foreach (BaseArrow3D ba3d in goal_arrows.Values) {
                BindingOperations.ClearAllBindings(ba3d);
            }
            goal_arrows.Clear();

            foreach (Grid3D grid3d in grids_3d.Values) {
                BindingOperations.ClearAllBindings(grid3d);
            }
            grids_3d.Clear();

            foreach (Cuboid3D cuboid3d in cuboid_boxes.Values) {
                BindingOperations.ClearAllBindings(cuboid3d);
            }
            cuboid_boxes.Clear();

            foreach (IRobotController controller in traces.Keys) {
                Trace3D trace3d = traces[controller];
                controller.RobotStateUpdatedEvent -= Controller_RobotStateUpdatedEvent;
                BindingOperations.ClearAllBindings(trace3d);
            }
            traces.Clear();

            vpViewport.Children.Clear();
        }


        private void OnGridStructureModified(GridStructureModifiedEventArgs e) {
            HMIUtilLibrary.Datatypes.Cell.Grid g = e.ModifiedGrid;

            // delete old grid
            if (grids_3d.ContainsKey(g)) {
                Grid3D old_grid_3d = grids_3d[g];
                BindingOperations.ClearAllBindings(old_grid_3d);
                if (g.GridFrame != null && frame_cosys.ContainsKey(g.GridFrame)) frame_cosys[g.GridFrame].Children.Remove(old_grid_3d);
                grids_3d.Remove(g);
            }

            // create new grid
            if (g.GridFrame != null && frame_cosys.ContainsKey(g.GridFrame)) {
                if (g.CreateCellMarkers) {
                    Grid3D grid_3d = CreateGrid3D(g);
                    frame_cosys[g.GridFrame].Children.Add(grid_3d);
                    grids_3d.Add(g, grid_3d);
                }
            }
        }

        private void OnPropertyChanged(string property_name) {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(property_name));
        }
    }
}
