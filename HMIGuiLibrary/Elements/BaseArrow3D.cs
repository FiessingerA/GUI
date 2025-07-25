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

        private LinesVisual3D? arrow;

        protected virtual void OnGeometryChanged() {
            Children.Clear();

            arrow = new LinesVisual3D();
            arrow.Points.Add(new Point3D(0, 0, 0));
            arrow.Points.Add(ArrowGoal);
            arrow.Color = Color;
            arrow.Thickness = IsVisible ? 2.0 : 0.0;
            Children.Add(arrow);
        }

        protected virtual void OnVisibilityChanged() {
            if (arrow != null) arrow.Thickness = IsVisible ? 2.0 : 0.0;
        }
    }
}