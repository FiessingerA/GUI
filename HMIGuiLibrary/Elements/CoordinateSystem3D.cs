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

        public static readonly DependencyProperty ArrowDiameterProperty = DependencyProperty.Register(
            "ArrowDiameter",
            typeof(double),
            typeof(CoordinateSystem3D),
            new UIPropertyMetadata(1.0, GeometryChanged));

        public static readonly DependencyProperty ArrowHeadLengthProperty = DependencyProperty.Register(
            "ArrowHeadLength",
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
            new UIPropertyMetadata("", GeometryChanged));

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

        private ArrowVisual3D? xaxis;
        private ArrowVisual3D? yaxis;
        private ArrowVisual3D? zaxis;
        private BillboardTextVisual3D? text;
        private CubeVisual3D? cube;

        protected virtual void OnGeometryChanged() {
            Children.Clear();

            double l = ArrowLength;
            double hl = ArrowHeadLength;
            double d = ArrowDiameter;

            xaxis = new ArrowVisual3D();
            xaxis.BeginEdit();
            xaxis.Point2 = new Point3D(l, 0, 0);
            xaxis.Diameter = d;
            xaxis.HeadLength = hl;
            xaxis.Fill = new SolidColorBrush(XAxisColor);
            xaxis.EndEdit();
            Children.Add(xaxis);

            yaxis = new ArrowVisual3D();
            yaxis.BeginEdit();
            yaxis.Point2 = new Point3D(0, l, 0);
            yaxis.Diameter = d;
            yaxis.HeadLength = hl;
            yaxis.Fill = new SolidColorBrush(YAxisColor);
            yaxis.EndEdit();
            Children.Add(yaxis);

            zaxis = new ArrowVisual3D();
            zaxis.BeginEdit();
            zaxis.Point2 = new Point3D(0, 0, l);
            zaxis.Diameter = d;
            zaxis.HeadLength = hl;
            zaxis.Fill = new SolidColorBrush(ZAxisColor);
            zaxis.EndEdit();
            Children.Add(zaxis);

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

            cube = new CubeVisual3D { SideLength = d, Fill = Brushes.Black };
            Children.Add(cube);
        }

        protected virtual void OnVisibilityChanged() {
            if (xaxis != null) xaxis.Visible = IsVisible;
            if (yaxis != null) yaxis.Visible = IsVisible;
            if (zaxis != null) zaxis.Visible = IsVisible;
            if (text != null) text.Text = IsVisible ? Name : "";
            if (cube != null) cube.Visible = IsVisible;
        }
    }
}