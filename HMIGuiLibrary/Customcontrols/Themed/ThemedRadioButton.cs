using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;

namespace HMIGuiLibrary.Customcontrols {
    public class ThemedRadioButton : RadioButton {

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

        public Brush StaticGlyph {
            get { return (Brush)GetValue(StaticGlyphProperty); }
            set { SetValue(StaticGlyphProperty, value); }
        }

        public Brush MouseOverBackground {
            get { return (Brush)GetValue(MouseOverBackgroundProperty); }
            set { SetValue(MouseOverBackgroundProperty, value); }
        }

        public Brush MouseOverForeground {
            get { return (Brush)GetValue(MouseOverForegroundProperty); }
            set { SetValue(MouseOverForegroundProperty, value); }
        }

        public Brush MouseOverBorder {
            get { return (Brush)GetValue(MouseOverBorderProperty); }
            set { SetValue(MouseOverBorderProperty, value); }
        }

        public Brush MouseOverGlyph {
            get { return (Brush)GetValue(MouseOverGlyphProperty); }
            set { SetValue(MouseOverGlyphProperty, value); }
        }

        public Brush PressedBackground {
            get { return (Brush)GetValue(PressedBackgroundProperty); }
            set { SetValue(PressedBackgroundProperty, value); }
        }

        public Brush PressedForeground {
            get { return (Brush)GetValue(PressedForegroundProperty); }
            set { SetValue(PressedForegroundProperty, value); }
        }

        public Brush PressedBorder {
            get { return (Brush)GetValue(PressedBorderProperty); }
            set { SetValue(PressedBorderProperty, value); }
        }

        public Brush PressedGlyph {
            get { return (Brush)GetValue(PressedGlyphProperty); }
            set { SetValue(PressedGlyphProperty, value); }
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

        public Brush DisabledGlyph {
            get { return (Brush)GetValue(DisabledGlyphProperty); }
            set { SetValue(DisabledGlyphProperty, value); }
        }

        static ThemedRadioButton() {
            DefaultStyleKeyProperty.OverrideMetadata(typeof(ThemedRadioButton), new FrameworkPropertyMetadata(typeof(ThemedRadioButton)));
        }

        public static readonly DependencyProperty StaticBackgroundProperty = DependencyProperty.Register("StaticBackground", typeof(Brush), typeof(ThemedRadioButton), new PropertyMetadata());
        public static readonly DependencyProperty StaticForegroundProperty = DependencyProperty.Register("StaticForeground", typeof(Brush), typeof(ThemedRadioButton), new PropertyMetadata());
        public static readonly DependencyProperty StaticBorderProperty = DependencyProperty.Register("StaticBorder", typeof(Brush), typeof(ThemedRadioButton), new PropertyMetadata());
        public static readonly DependencyProperty StaticGlyphProperty = DependencyProperty.Register("StaticGlyph", typeof(Brush), typeof(ThemedRadioButton), new PropertyMetadata());

        public static readonly DependencyProperty MouseOverBackgroundProperty = DependencyProperty.Register("MouseOverBackground", typeof(Brush), typeof(ThemedRadioButton), new PropertyMetadata());
        public static readonly DependencyProperty MouseOverForegroundProperty = DependencyProperty.Register("MouseOverForeground", typeof(Brush), typeof(ThemedRadioButton), new PropertyMetadata());
        public static readonly DependencyProperty MouseOverBorderProperty = DependencyProperty.Register("MouseOverBorder", typeof(Brush), typeof(ThemedRadioButton), new PropertyMetadata());
        public static readonly DependencyProperty MouseOverGlyphProperty = DependencyProperty.Register("MouseOverGlyph", typeof(Brush), typeof(ThemedRadioButton), new PropertyMetadata());

        public static readonly DependencyProperty PressedBackgroundProperty = DependencyProperty.Register("PressedBackground", typeof(Brush), typeof(ThemedRadioButton), new PropertyMetadata());
        public static readonly DependencyProperty PressedForegroundProperty = DependencyProperty.Register("PressedForeground", typeof(Brush), typeof(ThemedRadioButton), new PropertyMetadata());
        public static readonly DependencyProperty PressedBorderProperty = DependencyProperty.Register("PressedBorder", typeof(Brush), typeof(ThemedRadioButton), new PropertyMetadata());
        public static readonly DependencyProperty PressedGlyphProperty = DependencyProperty.Register("PressedGlyph", typeof(Brush), typeof(ThemedRadioButton), new PropertyMetadata());

        public static readonly DependencyProperty DisabledBackgroundProperty = DependencyProperty.Register("DisabledBackground", typeof(Brush), typeof(ThemedRadioButton), new PropertyMetadata());
        public static readonly DependencyProperty DisabledForegroundProperty = DependencyProperty.Register("DisabledForeground", typeof(Brush), typeof(ThemedRadioButton), new PropertyMetadata());
        public static readonly DependencyProperty DisabledBorderProperty = DependencyProperty.Register("DisabledBorder", typeof(Brush), typeof(ThemedRadioButton), new PropertyMetadata());
        public static readonly DependencyProperty DisabledGlyphProperty = DependencyProperty.Register("DisabledGlyph", typeof(Brush), typeof(ThemedRadioButton), new PropertyMetadata());
    }
}
