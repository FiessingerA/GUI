using HelixToolkit.Wpf;
using System.Windows;
using System.Windows.Media;
using System.Windows.Media.Media3D;

namespace HMIGuiLibrary.Elements {
    public class Cuboid3d : ModelVisual3D {

        public static readonly DependencyProperty MaterialBoxVisual3d = DependencyProperty.Register(
            "MaterialBox",
            typeof(DiffuseMaterial),
            typeof(Cuboid3d),
            new UIPropertyMetadata(DiffuseMaterial(transparentGray));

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

        private ArrowVisual3D? xaxis;
        private ArrowVisual3D? yaxis;
        private ArrowVisual3D? zaxis;
        private BillboardTextVisual3D? text;
        private BoxVisual3D Cuboid;



        protected virtual void OnGeometryChanged() {
            Children.Clear();

            double x = XAxisLength;
            double y = YAxisLength;
            double z = ZAxisLength;
            Material material = material_box;


            Cuboid = new BoxVisual3D();
            Cuboid.Center = ();
            Cuboid.Length = x;
            Cuboid.Width = y;
            Cuboid.Height = z;
            Cuboid.Materia = material;
            Children.Add(Cuboid);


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
            if (xaxis != null) xaxis.Visible = IsVisible;
            if (yaxis != null) yaxis.Visible = IsVisible;
            if (zaxis != null) zaxis.Visible = IsVisible;
            if (text != null) text.Text = IsVisible ? Name : "";
            if (Cuboid != null) Cuboid.Visible = IsVisible;
        }
    }
}




/*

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

        Cuboid = new BoxVisual3D {Center(1,2,3),Material=material};
        Children.Add(Cuboid);

*/


