using HelixToolkit.Wpf;
using System.Windows;
using System.Windows.Media;
using System.Windows.Media.Media3D;

namespace HMIGuiLibrary.Elements {
    public class Cuboid3D : ModelVisual3D {

        public static readonly DependencyProperty PositionCenterOffsetXProperty = DependencyProperty.Register(
            "PositionCenterOffsetXProperty",
            typeof(double),
            typeof(Cuboid3D),
            new UIPropertyMetadata(1.0, GeometryChanged));

        public static readonly DependencyProperty PositionCenterOffsetYProperty = DependencyProperty.Register(
            "PositionCenterOffsetYProperty",
            typeof(double),
            typeof(Cuboid3D),
            new UIPropertyMetadata(1.0, GeometryChanged));

        public static readonly DependencyProperty PositionCenterOffsetZProperty = DependencyProperty.Register(
            "PositionCenterOffsetZProperty",
            typeof(double),
            typeof(Cuboid3D),
            new UIPropertyMetadata(1.0, GeometryChanged));

        public static readonly DependencyProperty CuboidHeightProperty = DependencyProperty.Register(
            "CuboidHeightProperty",
            typeof(double),
            typeof(Cuboid3D),
            new UIPropertyMetadata(1.0, GeometryChanged));

        public static readonly DependencyProperty CuboidWidthProperty = DependencyProperty.Register(
            "CuboidWidthProperty",
            typeof(double),
            typeof(Cuboid3D),
            new UIPropertyMetadata(1.0, GeometryChanged));

        public static readonly DependencyProperty CuboidLengthProperty = DependencyProperty.Register(
            "CuboidLengthProperty",
            typeof(double),
            typeof(Cuboid3D),
            new UIPropertyMetadata(1.0, GeometryChanged));

        public static readonly DependencyProperty NameProperty = DependencyProperty.Register(
            "Name",
            typeof(string),
            typeof(Cuboid3D),
            new UIPropertyMetadata("", VisibilityChanged));


        public static readonly DependencyProperty IsIndividualVisibleProperty = DependencyProperty.Register(
            "IsIndividualVisible",
            typeof(bool),
            typeof(Cuboid3D),
            new UIPropertyMetadata(true, VisibilityChanged));

        public static readonly DependencyProperty AreAllVisibleProperty = DependencyProperty.Register(
            "AreAllVisibleProperty",
            typeof(bool),
            typeof(Cuboid3D),
            new UIPropertyMetadata(true, VisibilityChanged));

        public Cuboid3D() {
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
            ((Cuboid3D)obj).OnGeometryChanged();
        }

        protected static void VisibilityChanged(DependencyObject obj, DependencyPropertyChangedEventArgs args) {
            ((Cuboid3D)obj).OnVisibilityChanged();
        }

        private BillboardTextVisual3D? text;

        private LinesVisual3D? edge_a;
        private LinesVisual3D? edge_b;
        private LinesVisual3D? edge_c;
        private LinesVisual3D? edge_d;
        private LinesVisual3D? edge_e;
        private LinesVisual3D? edge_f;
        private LinesVisual3D? edge_g;
        private LinesVisual3D? edge_h;
        private LinesVisual3D? edge_i;
        private LinesVisual3D? edge_j;
        private LinesVisual3D? edge_k;
        private LinesVisual3D? edge_l;

        protected virtual void OnGeometryChanged() {

            Children.Clear();

            double ch2 = CuboidHeight / 1000 / 2;
            double cw2 = CuboidWidth / 1000 / 2;
            double cl2 = CuboidLength / 1000 / 2;
            double cx = PositionCenterOffsetX / 1000;
            double cy = PositionCenterOffsetY / 1000;
            double cz = PositionCenterOffsetZ / 1000;

            text = new BillboardTextVisual3D();
            text.Foreground = Brushes.Black;
            text.Height = 2;
            text.Padding = new Thickness(2);
            text.Position = new Point3D(-0.02, -0.02, -0.1);
            text.FontFamily = new FontFamily("Arial");
            text.FontWeight = FontWeights.Normal;
            text.HorizontalAlignment = HorizontalAlignment.Left;
            text.VerticalAlignment = VerticalAlignment.Bottom;
            text.Text = Name;
            Children.Add(text);

            edge_a = new LinesVisual3D();
            edge_a.Points.Add(new Point3D(cx - cl2, cy - cw2, cz - ch2));
            edge_a.Points.Add(new Point3D(cx + cl2, cy - cw2, cz - ch2));
            edge_a.Color = Colors.Black;
            edge_a.Thickness = IsVisible ? 1.0 : 0.0;
            Children.Add(edge_a);

            edge_b = new LinesVisual3D();
            edge_b.Points.Add(new Point3D(cx + cl2, cy - cw2, cz - ch2));
            edge_b.Points.Add(new Point3D(cx + cl2, cy + cw2, cz - ch2));
            edge_b.Color = Colors.Black;
            edge_b.Thickness = IsVisible ? 1.0 : 0.0;
            Children.Add(edge_b);

            edge_c = new LinesVisual3D();
            edge_c.Points.Add(new Point3D(cx + cl2, cy + cw2, cz - ch2));
            edge_c.Points.Add(new Point3D(cx - cl2, cy + cw2, cz - ch2));
            edge_c.Color = Colors.Black;
            edge_c.Thickness = IsVisible ? 1.0 : 0.0;
            Children.Add(edge_c);

            edge_d = new LinesVisual3D();
            edge_d.Points.Add(new Point3D(cx - cl2, cy + cw2, cz - ch2));
            edge_d.Points.Add(new Point3D(cx - cl2, cy - cw2, cz - ch2));
            edge_d.Color = Colors.Black;
            edge_d.Thickness = IsVisible ? 1.0 : 0.0;
            Children.Add(edge_d);

            edge_e = new LinesVisual3D();
            edge_e.Points.Add(new Point3D(cx - cl2, cy - cw2, cz + ch2));
            edge_e.Points.Add(new Point3D(cx + cl2, cy - cw2, cz + ch2));
            edge_e.Color = Colors.Black;
            edge_e.Thickness = IsVisible ? 1.0 : 0.0;
            Children.Add(edge_e);

            edge_f = new LinesVisual3D();
            edge_f.Points.Add(new Point3D(cx + cl2, cy - cw2, cz + ch2));
            edge_f.Points.Add(new Point3D(cx + cl2, cy + cw2, cz + ch2));
            edge_f.Color = Colors.Black;
            edge_f.Thickness = IsVisible ? 1.0 : 0.0;
            Children.Add(edge_f);

            edge_g = new LinesVisual3D();
            edge_g.Points.Add(new Point3D(cx + cl2, cy + cw2, cz + ch2));
            edge_g.Points.Add(new Point3D(cx - cl2, cy + cw2, cz + ch2));
            edge_g.Color = Colors.Black;
            edge_g.Thickness = IsVisible ? 1.0 : 0.0;
            Children.Add(edge_g);

            edge_h = new LinesVisual3D();
            edge_h.Points.Add(new Point3D(cx - cl2, cy + cw2, cz + ch2));
            edge_h.Points.Add(new Point3D(cx - cl2, cy - cw2, cz + ch2));
            edge_h.Color = Colors.Black;
            edge_h.Thickness = IsVisible ? 1.0 : 0.0;
            Children.Add(edge_h);

            edge_i = new LinesVisual3D();
            edge_i.Points.Add(new Point3D(cx - cl2, cy - cw2, cz - ch2));
            edge_i.Points.Add(new Point3D(cx - cl2, cy - cw2, cz + ch2));
            edge_i.Color = Colors.Black;
            edge_i.Thickness = IsVisible ? 1.0 : 0.0;
            Children.Add(edge_i);

            edge_j = new LinesVisual3D();
            edge_j.Points.Add(new Point3D(cx + cl2, cy - cw2, cz - ch2));
            edge_j.Points.Add(new Point3D(cx + cl2, cy - cw2, cz + ch2));
            edge_j.Color = Colors.Black;
            edge_j.Thickness = IsVisible ? 1.0 : 0.0;
            Children.Add(edge_j);

            edge_k = new LinesVisual3D();
            edge_k.Points.Add(new Point3D(cx + cl2, cy + cw2, cz - ch2));
            edge_k.Points.Add(new Point3D(cx + cl2, cy + cw2, cz + ch2));
            edge_k.Color = Colors.Black;
            edge_k.Thickness = IsVisible ? 1.0 : 0.0;
            Children.Add(edge_k);

            edge_l = new LinesVisual3D();
            edge_l.Points.Add(new Point3D(cx - cl2, cy + cw2, cz - ch2));
            edge_l.Points.Add(new Point3D(cx - cl2, cy + cw2, cz + ch2));
            edge_l.Color = Colors.Black;
            edge_l.Thickness = IsVisible ? 1.0 : 0.0;
            Children.Add(edge_l);
        }

        protected virtual void OnVisibilityChanged() {
            if (text != null) text.Text = IsVisible ? Name : "";
            if (edge_a != null) edge_a.Thickness = IsVisible ? 1.0 : 0.0;
            if (edge_b != null) edge_b.Thickness = IsVisible ? 1.0 : 0.0;
            if (edge_c != null) edge_c.Thickness = IsVisible ? 1.0 : 0.0;
            if (edge_d != null) edge_d.Thickness = IsVisible ? 1.0 : 0.0;
            if (edge_e != null) edge_e.Thickness = IsVisible ? 1.0 : 0.0;
            if (edge_f != null) edge_f.Thickness = IsVisible ? 1.0 : 0.0;
            if (edge_g != null) edge_g.Thickness = IsVisible ? 1.0 : 0.0;
            if (edge_h != null) edge_h.Thickness = IsVisible ? 1.0 : 0.0;
            if (edge_i != null) edge_i.Thickness = IsVisible ? 1.0 : 0.0;
            if (edge_j != null) edge_j.Thickness = IsVisible ? 1.0 : 0.0;
            if (edge_k != null) edge_k.Thickness = IsVisible ? 1.0 : 0.0;
            if (edge_l != null) edge_l.Thickness = IsVisible ? 1.0 : 0.0;
        }
    }
}


