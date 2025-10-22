using System.Windows;
using System.Windows.Controls.Primitives;
using System.Windows.Media;

namespace HMIGuiLibrary.Customcontrols {
    public class ThemedRepeatButton : RepeatButton {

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

        public Brush PressedBackground {
            get { return (Brush)GetValue(PressedBackgroundProperty); }
            set { SetValue(PressedBackgroundProperty, value); }
        }

        public Brush PressedBorder {
            get { return (Brush)GetValue(PressedBorderProperty); }
            set { SetValue(PressedBorderProperty, value); }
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

        public CornerRadius CornerRadius {
            get { return (CornerRadius)GetValue(CornerRadiusProperty); }
            set { SetValue(CornerRadiusProperty, value); }
        }

        static ThemedRepeatButton() {
            DefaultStyleKeyProperty.OverrideMetadata(typeof(ThemedRepeatButton), new FrameworkPropertyMetadata(typeof(ThemedRepeatButton)));
        }

        public static readonly DependencyProperty StaticBackgroundProperty = DependencyProperty.Register("StaticBackground", typeof(Brush), typeof(ThemedRepeatButton), new PropertyMetadata());
        public static readonly DependencyProperty StaticForegroundProperty = DependencyProperty.Register("StaticForeground", typeof(Brush), typeof(ThemedRepeatButton), new PropertyMetadata());
        public static readonly DependencyProperty StaticBorderProperty = DependencyProperty.Register("StaticBorder", typeof(Brush), typeof(ThemedRepeatButton), new PropertyMetadata());

        public static readonly DependencyProperty MouseOverBackgroundProperty = DependencyProperty.Register("MouseOverBackground", typeof(Brush), typeof(ThemedRepeatButton), new PropertyMetadata());
        public static readonly DependencyProperty MouseOverBorderProperty = DependencyProperty.Register("MouseOverBorder", typeof(Brush), typeof(ThemedRepeatButton), new PropertyMetadata());

        public static readonly DependencyProperty PressedBackgroundProperty = DependencyProperty.Register("PressedBackground", typeof(Brush), typeof(ThemedRepeatButton), new PropertyMetadata());
        public static readonly DependencyProperty PressedBorderProperty = DependencyProperty.Register("PressedBorder", typeof(Brush), typeof(ThemedRepeatButton), new PropertyMetadata());

        public static readonly DependencyProperty DisabledBackgroundProperty = DependencyProperty.Register("DisabledBackground", typeof(Brush), typeof(ThemedRepeatButton), new PropertyMetadata());
        public static readonly DependencyProperty DisabledForegroundProperty = DependencyProperty.Register("DisabledForeground", typeof(Brush), typeof(ThemedRepeatButton), new PropertyMetadata());
        public static readonly DependencyProperty DisabledBorderProperty = DependencyProperty.Register("DisabledBorder", typeof(Brush), typeof(ThemedRepeatButton), new PropertyMetadata());

        public static readonly DependencyProperty CornerRadiusProperty = DependencyProperty.Register("CornerRadius", typeof(CornerRadius), typeof(ThemedRepeatButton), new PropertyMetadata());
    }
}
