using HelixToolkit.Wpf;
using System.Windows;
using System.Windows.Media;
using System.Windows.Media.Media3D;

namespace HMIGuiLibrary.Elements {

    public class CoordinateSystem3D : ModelVisual3D {

        public static readonly DependencyProperty ArrowLengthProperty = DependencyProperty.Register(
            "ArrowLength",
            typeof(double),
            typeof(CoordinateSystem3D),
            new UIPropertyMetadata(1.0, GeometryChanged));

        public static readonly DependencyProperty XAxisColorProperty = DependencyProperty.Register(
            "XAxisColor",
            typeof(Color),
            typeof(CoordinateSystem3D),
            new UIPropertyMetadata(Color.FromRgb(150, 75, 75)));

        public static readonly DependencyProperty YAxisColorProperty = DependencyProperty.Register(
            "YAxisColor",
            typeof(Color),
            typeof(CoordinateSystem3D),
            new UIPropertyMetadata(Color.FromRgb(75, 150, 75)));

        public static readonly DependencyProperty ZAxisColorProperty = DependencyProperty.Register(
            "ZAxisColor",
            typeof(Color),
            typeof(CoordinateSystem3D),
            new UIPropertyMetadata(Color.FromRgb(75, 75, 150)));

        public static readonly DependencyProperty NameProperty = DependencyProperty.Register(
            "Name",
            typeof(string),
            typeof(CoordinateSystem3D),
            new UIPropertyMetadata("", VisibilityChanged));

        public static readonly DependencyProperty IsIndividualVisibleProperty = DependencyProperty.Register(
            "IsIndividualVisible",
            typeof(bool),
            typeof(CoordinateSystem3D),
            new UIPropertyMetadata(true, VisibilityChanged));

        public static readonly DependencyProperty AreAllVisibleProperty = DependencyProperty.Register(
            "AreAllVisibleProperty",
            typeof(bool),
            typeof(CoordinateSystem3D),
            new UIPropertyMetadata(true, VisibilityChanged));

        public CoordinateSystem3D() {
            OnGeometryChanged();
        }

        public double ArrowLength {
            get {
                return (double)GetValue(ArrowLengthProperty);
            }

            set {
                SetValue(ArrowLengthProperty, value);
            }
        }

        public Color XAxisColor {
            get {
                return (Color)GetValue(XAxisColorProperty);
            }

            set {
                SetValue(XAxisColorProperty, value);
            }
        }

        public Color YAxisColor {
            get {
                return (Color)GetValue(YAxisColorProperty);
            }

            set {
                SetValue(YAxisColorProperty, value);
            }
        }

        public Color ZAxisColor {
            get {
                return (Color)GetValue(ZAxisColorProperty);
            }

            set {
                SetValue(ZAxisColorProperty, value);
            }
        }

        public string Name {
            get {
                return (string)GetValue(NameProperty);
            }

            set {
                SetValue(NameProperty, value);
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
            ((CoordinateSystem3D)obj).OnGeometryChanged();
        }

        protected static void VisibilityChanged(DependencyObject obj, DependencyPropertyChangedEventArgs args) {
            ((CoordinateSystem3D)obj).OnVisibilityChanged();
        }

        private BillboardTextVisual3D? text;
        private LinesVisual3D? edge_x;
        private LinesVisual3D? edge_y;
        private LinesVisual3D? edge_z;

        protected virtual void OnGeometryChanged() {
            Children.Clear();

            double l = ArrowLength;

            edge_x = new LinesVisual3D();
            edge_x.Points.Add(new Point3D(0, 0, 0));
            edge_x.Points.Add(new Point3D(l, 0, 0));
            edge_x.Color = XAxisColor;
            edge_x.Thickness = IsVisible ? 2.0 : 0.0;
            Children.Add(edge_x);

            edge_y = new LinesVisual3D();
            edge_y.Points.Add(new Point3D(0, 0, 0));
            edge_y.Points.Add(new Point3D(0, l, 0));
            edge_y.Color = YAxisColor;
            edge_y.Thickness = IsVisible ? 2.0 : 0.0;
            Children.Add(edge_y);

            edge_z = new LinesVisual3D();
            edge_z.Points.Add(new Point3D(0, 0, 0));
            edge_z.Points.Add(new Point3D(0, 0, l));
            edge_z.Color = ZAxisColor;
            edge_z.Thickness = IsVisible ? 2.0 : 0.0;
            Children.Add(edge_z);

            text = new BillboardTextVisual3D();
            text.Foreground = Brushes.Black;
            text.Height = 2;
            text.Padding = new Thickness(2);
            text.Position = new Point3D(-0.02, -0.02, 0);
            text.FontFamily = new FontFamily("Arial");
            text.FontWeight = FontWeights.Normal;
            text.HorizontalAlignment = HorizontalAlignment.Left;
            text.VerticalAlignment = VerticalAlignment.Bottom;
            text.Text = Name;
            Children.Add(text);
        }

        protected virtual void OnVisibilityChanged() {
            if (text != null) text.Text = IsVisible ? Name : "";
            if (edge_x != null) edge_x.Thickness = IsVisible ? 2.0 : 0.0;
            if (edge_y != null) edge_y.Thickness = IsVisible ? 2.0 : 0.0;
            if (edge_z != null) edge_z.Thickness = IsVisible ? 2.0 : 0.0;
        }
    }
}