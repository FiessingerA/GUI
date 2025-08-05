using HelixToolkit.Wpf;
using HMIUtilLibrary.Datatypes.Basic;
using HMIUtilLibrary.Datatypes.Cell;
using System.Diagnostics;
using System.Windows;
using System.Windows.Media;
using System.Windows.Media.Media3D;
using System.Windows.Threading;

namespace HMIGuiLibrary.Elements {
    public class Trace3D : ModelVisual3D {
        public static readonly DependencyProperty MaxSizeProperty = DependencyProperty.Register(
            "MaxSize",
            typeof(int),
            typeof(Trace3D),
            new UIPropertyMetadata(1000, SizeChanged));

        public static readonly DependencyProperty TraceColorProperty = DependencyProperty.Register(
            "TraceColor",
            typeof(Color),
            typeof(Trace3D),
            new UIPropertyMetadata(Colors.Magenta, ColorChanged));

        public static readonly DependencyProperty IsIndividualVisibleProperty = DependencyProperty.Register(
            "IsIndividualVisible",
            typeof(bool),
            typeof(Trace3D),
            new UIPropertyMetadata(true, VisibilityChanged));

        public static readonly DependencyProperty AreAllVisibleProperty = DependencyProperty.Register(
            "AreAllVisibleProperty",
            typeof(bool),
            typeof(Trace3D),
            new UIPropertyMetadata(true, VisibilityChanged));

        public Trace3D(Frame reference_frame, Frame acting_frame) {
            ReferenceFrame = reference_frame;
            ActingFrame = acting_frame;
            OnSizeChanged();
        }

        public int MaxSize {
            get {
                return (int)GetValue(MaxSizeProperty);
            }

            set {
                SetValue(MaxSizeProperty, value);
            }
        }

        public Color TraceColor {
            get {
                return (Color)GetValue(TraceColorProperty);
            }

            set {
                SetValue(TraceColorProperty, value);
            }
        }

        public bool IsIndividualVisible {
            get {
                return (bool)GetValue(IsIndividualVisibleProperty);
            }

            set {
                SetValue(IsIndividualVisibleProperty, value);
            }
        }

        public bool AreAllVisible {
            get {
                return (bool)GetValue(AreAllVisibleProperty);
            }

            set {
                SetValue(AreAllVisibleProperty, value);
            }
        }

        public bool IsVisible {
            get {
                return (bool)GetValue(IsIndividualVisibleProperty) && (bool)GetValue(AreAllVisibleProperty);
            }
        }

        public Frame ReferenceFrame { get; private set; }
        public Frame ActingFrame { get; private set; }

        public void AppendPoint(Position position) {
            this.Dispatcher.Invoke(new Action(() => {
                Point3D p2 = new Point3D(position.X / 1000.0, position.Y / 1000.0, position.Z / 1000.0);
                points.Add(p2);
                if (points.Count > 1) {
                    Point3D p1 = points[points.Count - 2];
                    LinesVisual3D line = new LinesVisual3D();
                    line.Points.Add(p1);
                    line.Points.Add(p2);
                    line.Color = TraceColor;
                    line.Thickness = IsVisible ? 2.0 : 0.0;
                    lines.Add(line);
                    Children.Add(line);
                    IsIndividualVisible = true;
                }

                if (points.Count > MaxSize) {
                    Children.Remove(lines[0]);
                    points.RemoveAt(0);
                    lines.RemoveAt(0);
                }
            }), DispatcherPriority.Normal);
        }

        public Position? GetLastPoint() {
            if (points.Count > 0) {
                Point3D p = points[points.Count - 1];
                return new Position(p.X * 1000.0, p.Y * 1000.0, p.Z * 1000.0);
            } else {
                return null;
            }
        }

        public void Clear() {
            points.Clear();
            lines.Clear();
            Children.Clear();
        }

        protected static void SizeChanged(DependencyObject obj, DependencyPropertyChangedEventArgs args) {
            ((Trace3D)obj).OnSizeChanged();
        }

        protected static void VisibilityChanged(DependencyObject obj, DependencyPropertyChangedEventArgs args) {
            ((Trace3D)obj).OnVisibilityChanged();
        }

        protected static void ColorChanged(DependencyObject obj, DependencyPropertyChangedEventArgs args) {
            ((Trace3D)obj).OnColorChanged();
        }

        private IList<Point3D> points = new List<Point3D>();
        private IList<LinesVisual3D> lines = new List<LinesVisual3D>();

        protected virtual void OnSizeChanged() {
            while (points.Count > MaxSize) {
                Children.Remove(lines[0]);
                points.RemoveAt(0);
                lines.RemoveAt(0);
            }
        }

        protected virtual void OnVisibilityChanged() {
            bool visible = IsVisible;
            foreach (LinesVisual3D line in lines) {
                line.Thickness = visible ? 2.0 : 0.0;
            }
        }

        protected virtual void OnColorChanged() {
            foreach (LinesVisual3D line in lines) {
                line.Color = TraceColor;
            }
        }
    }
}


