using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;

namespace HMIGuiLibrary.Customcontrols {
    public class ThemedTabItem : TabItem {

        public Brush StaticBackground {
            get { return (Brush)GetValue(StaticBackgroundProperty); }
            set { SetValue(StaticBackgroundProperty, value); }
        }

        public Brush StaticForeground {
            get { return (Brush)GetValue(StaticForegroundProperty); }
            set { SetValue(StaticForegroundProperty, value); }
        }

        public Brush StaticBorder {
            get { return (Brush)GetValue(StaticBorderProperty); }
            set { SetValue(StaticBorderProperty, value); }
        }

        public Brush MouseOverBackground {
            get { return (Brush)GetValue(MouseOverBackgroundProperty); }
            set { SetValue(MouseOverBackgroundProperty, value); }
        }

        public Brush MouseOverBorder {
            get { return (Brush)GetValue(MouseOverBorderProperty); }
            set { SetValue(MouseOverBorderProperty, value); }
        }

        public Brush SelectedBackground {
            get { return (Brush)GetValue(SelectedBackgroundProperty); }
            set { SetValue(SelectedBackgroundProperty, value); }
        }

        public Brush SelectedBorder {
            get { return (Brush)GetValue(SelectedBorderProperty); }
            set { SetValue(SelectedBorderProperty, value); }
        }

        public Brush DisabledBackground {
            get { return (Brush)GetValue(DisabledBackgroundProperty); }
            set { SetValue(DisabledBackgroundProperty, value); }
        }

        public Brush DisabledForeground {
            get { return (Brush)GetValue(DisabledForegroundProperty); }
            set { SetValue(DisabledForegroundProperty, value); }
        }

        public Brush DisabledBorder {
            get { return (Brush)GetValue(DisabledBorderProperty); }
            set { SetValue(DisabledBorderProperty, value); }
        }

        public CornerRadius CornerRadiusLeft {
            get { return (CornerRadius)GetValue(CornerRadiusLeftProperty); }
            set { SetValue(CornerRadiusLeftProperty, value); }
        }

        public CornerRadius CornerRadiusBottom {
            get { return (CornerRadius)GetValue(CornerRadiusBottomProperty); }
            set { SetValue(CornerRadiusBottomProperty, value); }
        }

        public CornerRadius CornerRadiusRight {
            get { return (CornerRadius)GetValue(CornerRadiusRightProperty); }
            set { SetValue(CornerRadiusRightProperty, value); }
        }

        public CornerRadius CornerRadiusTop {
            get { return (CornerRadius)GetValue(CornerRadiusTopProperty); }
            set { SetValue(CornerRadiusTopProperty, value); }
        }

        static ThemedTabItem() {
            DefaultStyleKeyProperty.OverrideMetadata(typeof(ThemedTabItem), new FrameworkPropertyMetadata(typeof(ThemedTabItem)));
        }

        public static readonly DependencyProperty StaticBackgroundProperty = DependencyProperty.Register("StaticBackground", typeof(Brush), typeof(ThemedTabItem), new PropertyMetadata());
        public static readonly DependencyProperty StaticForegroundProperty = DependencyProperty.Register("StaticForeground", typeof(Brush), typeof(ThemedTabItem), new PropertyMetadata());
        public static readonly DependencyProperty StaticBorderProperty = DependencyProperty.Register("StaticBorder", typeof(Brush), typeof(ThemedTabItem), new PropertyMetadata());

        public static readonly DependencyProperty MouseOverBackgroundProperty = DependencyProperty.Register("MouseOverBackground", typeof(Brush), typeof(ThemedTabItem), new PropertyMetadata());
        public static readonly DependencyProperty MouseOverBorderProperty = DependencyProperty.Register("MouseOverBorder", typeof(Brush), typeof(ThemedTabItem), new PropertyMetadata());

        public static readonly DependencyProperty SelectedBackgroundProperty = DependencyProperty.Register("SelectedBackground", typeof(Brush), typeof(ThemedTabItem), new PropertyMetadata());
        public static readonly DependencyProperty SelectedBorderProperty = DependencyProperty.Register("SelectedBorder", typeof(Brush), typeof(ThemedTabItem), new PropertyMetadata());

        public static readonly DependencyProperty DisabledBackgroundProperty = DependencyProperty.Register("DisabledBackground", typeof(Brush), typeof(ThemedTabItem), new PropertyMetadata());
        public static readonly DependencyProperty DisabledForegroundProperty = DependencyProperty.Register("DisabledForeground", typeof(Brush), typeof(ThemedTabItem), new PropertyMetadata());
        public static readonly DependencyProperty DisabledBorderProperty = DependencyProperty.Register("DisabledBorder", typeof(Brush), typeof(ThemedTabItem), new PropertyMetadata());

        public static readonly DependencyProperty CornerRadiusLeftProperty = DependencyProperty.Register("CornerRadiusLeft", typeof(CornerRadius), typeof(ThemedTabItem), new PropertyMetadata());
        public static readonly DependencyProperty CornerRadiusBottomProperty = DependencyProperty.Register("CornerRadiusBottom", typeof(CornerRadius), typeof(ThemedTabItem), new PropertyMetadata());
        public static readonly DependencyProperty CornerRadiusRightProperty = DependencyProperty.Register("CornerRadiusRight", typeof(CornerRadius), typeof(ThemedTabItem), new PropertyMetadata());
        public static readonly DependencyProperty CornerRadiusTopProperty = DependencyProperty.Register("CornerRadiusTop", typeof(CornerRadius), typeof(ThemedTabItem), new PropertyMetadata());
    }
}
