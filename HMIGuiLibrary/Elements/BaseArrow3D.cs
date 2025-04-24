using HelixToolkit.Wpf;
using System.Windows;
using System.Windows.Media;
using System.Windows.Media.Media3D;

namespace HMIGuiLibrary.Elements {

    public class BaseArrow3D : ModelVisual3D {

        public static readonly DependencyProperty ArrowGoalProperty = DependencyProperty.Register(
            "ArrowGoal",
            typeof(Point3D),
            typeof(BaseArrow3D),
            new UIPropertyMetadata(new Point3D(), GeometryChanged));

        public static readonly DependencyProperty ArrowDiameterProperty = DependencyProperty.Register(
            "ArrowDiameter",
            typeof(double),
            typeof(BaseArrow3D),
            new UIPropertyMetadata(1.0, GeometryChanged));

        public static readonly DependencyProperty ArrowHeadLengthProperty = DependencyProperty.Register(
            "ArrowHeadLength",
            typeof(double),
            typeof(BaseArrow3D),
            new UIPropertyMetadata(1.0, GeometryChanged));

        public static readonly DependencyProperty ColorProperty = DependencyProperty.Register(
            "Color",
            typeof(Color),
            typeof(BaseArrow3D),
            new UIPropertyMetadata(Color.FromRgb(93, 51, 93)));

        public static readonly DependencyProperty IsIndividualVisibleProperty = DependencyProperty.Register(
            "IsIndividualVisible",
            typeof(bool),
            typeof(BaseArrow3D),
            new UIPropertyMetadata(true, VisibilityChanged));

        public static readonly DependencyProperty AreAllVisibleProperty = DependencyProperty.Register(
            "AreAllVisibleProperty",
            typeof(bool),
            typeof(BaseArrow3D),
            new UIPropertyMetadata(true, VisibilityChanged));

        public BaseArrow3D() {
            OnGeometryChanged();
        }

        public Point3D ArrowGoal {
            get {
                return (Point3D)GetValue(ArrowGoalProperty);
            }

            set {
                SetValue(ArrowGoalProperty, value);
            }
        }

        public double ArrowDiameter {
            get {
                return (double)GetValue(ArrowDiameterProperty);
            }

            set {
                SetValue(ArrowDiameterProperty, value);
            }
        }

        public double ArrowHeadLength {
            get {
                return (double)GetValue(ArrowHeadLengthProperty);
            }

            set {
                SetValue(ArrowHeadLengthProperty, value);
            }
        }

        public Color Color {
            get {
                return (Color)GetValue(ColorProperty);
            }

            set {
                SetValue(ColorProperty, value);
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

        protected static void GeometryChanged(DependencyObject obj, DependencyPropertyChangedEventArgs args) {
            ((BaseArrow3D)obj).OnGeometryChanged();
        }

        protected static void VisibilityChanged(DependencyObject obj, DependencyPropertyChangedEventArgs args) {
            ((BaseArrow3D)obj).OnVisibilityChanged();
        }

        private ArrowVisual3D? arrow;

        protected virtual void OnGeometryChanged() {
            Children.Clear();

            double hl = ArrowHeadLength;
            double d = ArrowDiameter;

            arrow = new ArrowVisual3D();
            arrow.BeginEdit();
            arrow.Point1 = new Point3D(0, 0, 0);
            arrow.Point2 = ArrowGoal;
            arrow.Diameter = d;
            arrow.HeadLength = hl;
            arrow.Fill = new SolidColorBrush(Color);
            arrow.EndEdit();
            Children.Add(arrow);
        }

        protected virtual void OnVisibilityChanged() {
            if (arrow != null) arrow.Visible = IsVisible;
        }
    }
}