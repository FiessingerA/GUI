using HelixToolkit.Wpf;
using HMIUtilLibrary.Datatypes.Basic;
using HMIUtilLibrary.Logging;
using System.Windows;
using System.Windows.Media;
using System.Windows.Media.Media3D;
using Xceed.Wpf.Toolkit.Core.Converters;

namespace HMIGuiLibrary.Elements {
    public class Cuboid3d : ModelVisual3D {

        public static readonly DependencyProperty PositionCenterOffsetXProperty = DependencyProperty.Register(
            "PositionCenterOffsetXProperty",
            typeof(double),
            typeof(Cuboid3d),
            new UIPropertyMetadata(1.0, GeometryChanged));

        public static readonly DependencyProperty PositionCenterOffsetYProperty = DependencyProperty.Register(
            "PositionCenterOffsetYProperty",
            typeof(double),
            typeof(Cuboid3d),
            new UIPropertyMetadata(1.0, GeometryChanged));

        public static readonly DependencyProperty PositionCenterOffsetZProperty = DependencyProperty.Register(
            "PositionCenterOffsetZProperty",
            typeof(double),
            typeof(Cuboid3d),
            new UIPropertyMetadata(1.0, GeometryChanged));

        public static readonly DependencyProperty CuboidHeightProperty = DependencyProperty.Register(
            "CuboidHeightProperty",
            typeof(double),
            typeof(Cuboid3d),
            new UIPropertyMetadata(1.0, GeometryChanged));
        
        public static readonly DependencyProperty CuboidWidthProperty = DependencyProperty.Register(
            "CuboidWidthProperty",
            typeof(double),
            typeof(Cuboid3d),
            new UIPropertyMetadata(1.0, GeometryChanged));

        public static readonly DependencyProperty CuboidLengthProperty = DependencyProperty.Register(
            "CuboidLengthProperty",
            typeof(double),
            typeof(Cuboid3d),
            new UIPropertyMetadata(1.0, GeometryChanged));

        public static readonly DependencyProperty CuboidColorProperty = DependencyProperty.Register(
            "CuboidColorProperty",
            typeof(Color),
            typeof(Cuboid3d),
            new UIPropertyMetadata(Color.FromArgb(20, 128, 128, 128), GeometryChanged));

        public static readonly DependencyProperty NameProperty = DependencyProperty.Register(
            "Name",
            typeof(string),
            typeof(Cuboid3d),
            new UIPropertyMetadata("", GeometryChanged));


        public static readonly DependencyProperty IsIndividualVisibleProperty = DependencyProperty.Register(
            "IsIndividualVisible",
            typeof(bool),
            typeof(Cuboid3d),
            new UIPropertyMetadata(true, VisibilityChanged));

        public static readonly DependencyProperty AreAllVisibleProperty = DependencyProperty.Register(
            "AreAllVisibleProperty",
            typeof(bool),
            typeof(Cuboid3d),
            new UIPropertyMetadata(true, VisibilityChanged));

        public Cuboid3d() {
            OnGeometryChanged();
        }

        public double PositionCenterOffsetX {
            get {
                return (double)GetValue(PositionCenterOffsetXProperty);
            }

            set {
                SetValue(PositionCenterOffsetXProperty, value);
            }
        }

        public double PositionCenterOffsetY {
            get {
                return (double)GetValue(PositionCenterOffsetYProperty);
            }

            set {
                SetValue(PositionCenterOffsetYProperty, value);
            }
        }

        public double PositionCenterOffsetZ {
            get {
                return (double)GetValue(PositionCenterOffsetZProperty);
            }

            set {
                SetValue(PositionCenterOffsetZProperty, value);
            }
        }

        public double CuboidHeight {
            get {
                return (double)GetValue(CuboidHeightProperty);
            }

            set {
                SetValue(CuboidHeightProperty, value);
            }
        }

        public double CuboidWidth {
            get {
                return (double)GetValue(CuboidWidthProperty);
            }

            set {
                SetValue(CuboidWidthProperty, value);
            }
        }
        public double CuboidLength {
            get {
                return (double)GetValue(CuboidLengthProperty);
            }

            set {
                SetValue(CuboidLengthProperty, value);
            }
        }

        public Color CuboidColor {
            get {
                return (Color)GetValue(CuboidColorProperty);
            }

            set {
                SetValue(CuboidColorProperty, value);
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
            ((Cuboid3d)obj).OnGeometryChanged();
        }

        protected static void VisibilityChanged(DependencyObject obj, DependencyPropertyChangedEventArgs args) {
            ((Cuboid3d)obj).OnVisibilityChanged();
        }

        private BillboardTextVisual3D? text;
        private BoxVisual3D cuboid;
       
        protected virtual void OnGeometryChanged() {
            
            Children.Clear();
       
            Color cc = CuboidColor;
            Material cm = new DiffuseMaterial(new SolidColorBrush(cc));
            double ch = CuboidHeight/1000;
            double cw = CuboidWidth/1000;
            double cl = CuboidLength/1000; 
            Point3D cpc = new Point3D(PositionCenterOffsetX / 1000, PositionCenterOffsetY / 1000, PositionCenterOffsetZ / 1000);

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

            cuboid = new BoxVisual3D();
            cuboid.Material = cm;
            cuboid.Center = cpc;
            cuboid.Height = ch;
            cuboid.Width = cw;
            cuboid.Length = cl;
            Children.Add(cuboid);
        }

        protected virtual void OnVisibilityChanged() {
            if (text != null) text.Text = IsVisible ? Name : "";
            if (cuboid != null) cuboid.Visible = IsVisible;
        }
    }
}


