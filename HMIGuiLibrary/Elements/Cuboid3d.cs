using HelixToolkit.Wpf;
using HMIUtilLibrary.Datatypes.Basic;
using HMIUtilLibrary.Logging;
using System.Windows;
using System.Windows.Media;
using System.Windows.Media.Media3D;
using Xceed.Wpf.Toolkit.Core.Converters;

namespace HMIGuiLibrary.Elements {
    public class Cuboid3d : ModelVisual3D {

        public static readonly DependencyProperty PositionCenterOffsetX = DependencyProperty.Register(
            "PositionCenterOffsetX",
            typeof(double),
            typeof(Cuboid3d),
            new UIPropertyMetadata(1.0, GeometryChanged));

        public static readonly DependencyProperty PositionCenterOffsetY = DependencyProperty.Register(
            "PositionCenterOffsetY",
            typeof(double),
            typeof(Cuboid3d),
            new UIPropertyMetadata(1.0, GeometryChanged));

        public static readonly DependencyProperty PositionCenterOffsetZ = DependencyProperty.Register(
            "PositionCenterOffsetZ",
            typeof(double),
            typeof(Cuboid3d),
            new UIPropertyMetadata(1.0, GeometryChanged));

        public static readonly DependencyProperty Boxheight = DependencyProperty.Register(
            "Boxheight",
            typeof(double),
            typeof(Cuboid3d),
            new UIPropertyMetadata(1.0, GeometryChanged));
        
        public static readonly DependencyProperty Boxwidth = DependencyProperty.Register(
            "Boxwidth",
            typeof(double),
            typeof(Cuboid3d),
            new UIPropertyMetadata(1.0, GeometryChanged));

        public static readonly DependencyProperty Boxlength = DependencyProperty.Register(
            "Boxlength",
            typeof(double),
            typeof(Cuboid3d),
            new UIPropertyMetadata(1.0, GeometryChanged));

        public static readonly DependencyProperty ColorBox = DependencyProperty.Register(
            "ColorBox",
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

        public double CenterOffsetX {
            get {
                return (double)GetValue(PositionCenterOffsetX);
            }

            set {
                SetValue(PositionCenterOffsetX, value);
            }
        }

        public double CenterOffsetY {
            get {
                return (double)GetValue(PositionCenterOffsetY);
            }

            set {
                SetValue(PositionCenterOffsetY, value);
            }
        }

        public double CenterOffsetZ {
            get {
                return (double)GetValue(PositionCenterOffsetZ);
            }

            set {
                SetValue(PositionCenterOffsetZ, value);
            }
        }

        public double Height {
            get {
                return (double)GetValue(Boxheight);
            }

            set {
                SetValue(Boxheight, value);
            }
        }

        public double Width {
            get {
                return (double)GetValue(Boxwidth);
            }

            set {
                SetValue(Boxwidth, value);
            }
        }
        public double Length {
            get {
                return (double)GetValue(Boxlength);
            }

            set {
                SetValue(Boxlength, value);
            }
        }

        public Color Color {
            get {
                return (Color)GetValue(ColorBox);
            }

            set {
                SetValue(ColorBox, value);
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
            Point3D positioncenter = new Point3D(CenterOffsetX /1000, CenterOffsetY / 1000, CenterOffsetZ / 1000);
            Color color_box = Color;
            double cuboid_height = Height;
            double cuboid_width = Width;
            double cuboid_length = Length;
            Material material = new DiffuseMaterial(new SolidColorBrush(color_box));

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
            cuboid.Material = material;
            cuboid.Center = positioncenter;
            cuboid.Height = cuboid_height/1000;
            cuboid.Width = cuboid_width / 1000;
            cuboid.Length = cuboid_length / 1000;
            Children.Add(cuboid);
        }

        protected virtual void OnVisibilityChanged() {
            if (text != null) text.Text = IsVisible ? Name : "";
            if (cuboid != null) cuboid.Visible = IsVisible;
        }
    }
}


