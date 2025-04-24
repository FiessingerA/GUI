using HelixToolkit.Wpf;
using HMIUtilLibrary.Datatypes.Basic;
using System.Windows;
using System.Windows.Media;
using System.Windows.Media.Media3D;

namespace HMIGuiLibrary.Elements {

    public class Grid3D : ModelVisual3D {

        public static readonly DependencyProperty ArrowLengthProperty = DependencyProperty.Register(
            "ArrowLength",
            typeof(double),
            typeof(Grid3D),
            new UIPropertyMetadata(1.0, GeometryChanged));

        public static readonly DependencyProperty ArrowDiameterProperty = DependencyProperty.Register(
            "ArrowDiameter",
            typeof(double),
            typeof(Grid3D),
            new UIPropertyMetadata(1.0, GeometryChanged));

        public static readonly DependencyProperty ArrowHeadLengthProperty = DependencyProperty.Register(
            "ArrowHeadLength",
            typeof(double),
            typeof(Grid3D),
            new UIPropertyMetadata(1.0, GeometryChanged));

        public static readonly DependencyProperty XAxisColorProperty = DependencyProperty.Register(
            "XAxisColor",
            typeof(Color),
            typeof(Grid3D),
            new UIPropertyMetadata(Color.FromRgb(150, 75, 75)));

        public static readonly DependencyProperty YAxisColorProperty = DependencyProperty.Register(
            "YAxisColor",
            typeof(Color),
            typeof(Grid3D),
            new UIPropertyMetadata(Color.FromRgb(75, 150, 75)));

        public static readonly DependencyProperty ZAxisColorProperty = DependencyProperty.Register(
            "ZAxisColor",
            typeof(Color),
            typeof(Grid3D),
            new UIPropertyMetadata(Color.FromRgb(75, 75, 150)));

        public static readonly DependencyProperty NameProperty = DependencyProperty.Register(
            "Name",
            typeof(string),
            typeof(Grid3D),
            new UIPropertyMetadata("", GeometryChanged));

        public static readonly DependencyProperty IsIndividualVisibleProperty = DependencyProperty.Register(
            "IsIndividualVisible",
            typeof(bool),
            typeof(Grid3D),
            new UIPropertyMetadata(true, VisibilityChanged));

        public static readonly DependencyProperty AreAllVisibleProperty = DependencyProperty.Register(
            "AreAllVisibleProperty",
            typeof(bool),
            typeof(Grid3D),
            new UIPropertyMetadata(true, VisibilityChanged));

        public Grid3D() {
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
            ((Grid3D)obj).OnGeometryChanged();
        }

        protected static void VisibilityChanged(DependencyObject obj, DependencyPropertyChangedEventArgs args) {
            ((Grid3D)obj).OnVisibilityChanged();
        }

        private BillboardTextVisual3D? text;
        private IList<CoordinateSystem3D> cells_cosys = new List<CoordinateSystem3D>();

        public void AddCell(CoordinateSystem3D cell) {
            cells_cosys.Add(cell);
            OnGeometryChanged();
        }

        protected virtual void OnGeometryChanged() {
            Children.Clear();

            double l = ArrowLength;
            double hl = ArrowHeadLength;
            double d = ArrowDiameter;

            text = new BillboardTextVisual3D();
            text.Foreground = Brushes.Black;
            text.Height = 2;
            text.Padding = new Thickness(2);
            text.Position = new Point3D(-0.04, -0.04, 0);
            text.FontFamily = new FontFamily("Arial");
            text.FontWeight = FontWeights.Normal;
            text.HorizontalAlignment = HorizontalAlignment.Left;
            text.VerticalAlignment = VerticalAlignment.Bottom;
            text.Text = Name;
            Children.Add(text);

            foreach (CoordinateSystem3D cell in cells_cosys) {
                cell.ArrowLength = l;
                cell.ArrowHeadLength = hl;
                cell.ArrowDiameter = d;
                Children.Add(cell);
            }
        }

        protected virtual void OnVisibilityChanged() {
            if (text != null) text.Text = IsVisible ? Name : "";
            foreach (CoordinateSystem3D c in cells_cosys) {
                c.AreAllVisible = IsVisible;
                c.IsIndividualVisible = IsVisible;
            }
        }

        private Transform3DGroup CreateTransform3DGroup(Pose pose) {
            Transform3DGroup t3dg = new Transform3DGroup();
            TranslateTransform3D tt3d = new TranslateTransform3D(pose.Position.MediaVector);
            QuaternionRotation3D qr3d = new QuaternionRotation3D(pose.Rotation.MediaQuaternion);
            RotateTransform3D rt3d = new RotateTransform3D(qr3d);
            t3dg.Children.Add(rt3d);
            t3dg.Children.Add(tt3d);

            return t3dg;
        }
    }
}