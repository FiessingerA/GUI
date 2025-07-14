using HelixToolkit.Wpf;
using HMIUtilLibrary.Datatypes.Basic;
using HMIUtilLibrary.Logging;
using System.Windows;
using System.Windows.Media;
using System.Windows.Media.Media3D;
using Xceed.Wpf.Toolkit.Core.Converters;

namespace HMIGuiLibrary.Elements {
    public class Cuboid3d : ModelVisual3D {

        
        public static readonly DependencyProperty Boxcenter = DependencyProperty.Register(
            "Boxcenter",
            typeof(Position),
            typeof(Cuboid3d),
            new UIPropertyMetadata(new Position (0.0,0.0,0.0), GeometryChanged));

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
            new UIPropertyMetadata(Color.FromArgb(128, 128, 128, 128), GeometryChanged));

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
        
        public Position Center {
            get {
                return (Position)GetValue(Boxcenter);
            }

            set {
                SetValue(Boxcenter, value);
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

            Color color_box = Color;
            double cuboid_height = Height;
            double cuboid_width = Width;
            double cuboid_length = Length;
            Position cuboid_center = Center;
            Material material = new DiffuseMaterial(new SolidColorBrush(color_box));

            Logger.LogWarn($"{Name}");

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
            

            Logger.LogWarn($"{cuboid.Center}");
            //cuboid.Material = new DiffuseMaterial(new SolidColorBrush(Colors.Black));
            cuboid.Material = material;
            cuboid.Height = cuboid_height/1000;
            cuboid.Width = cuboid_width / 1000;
            cuboid.Length = cuboid_length / 1000;
            Logger.LogWarn($"{cuboid.Center}");
            Logger.LogWarn($"{cuboid.Height}");
            Logger.LogWarn($"{cuboid_length}");
            Logger.LogWarn($"{material}");
            Children.Add(cuboid);

        }

        protected virtual void OnVisibilityChanged() {
            if (text != null) text.Text = IsVisible ? Name : "";
            if (cuboid != null) cuboid.Visible = IsVisible;
        }
    }
}


