using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;

namespace HMIGuiLibrary.Customcontrols {
    public class ThemedCheckBox : CheckBox {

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

        public Brush StaticGlyphChecked {
            get { return (Brush)GetValue(StaticGlyphCheckedProperty); }
            set { SetValue(StaticGlyphCheckedProperty, value); }
        }

        public Brush StaticGlyphUnchecked {
            get { return (Brush)GetValue(StaticGlyphUncheckedProperty); }
            set { SetValue(StaticGlyphUncheckedProperty, value); }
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

        public Brush MouseOverGlyphChecked {
            get { return (Brush)GetValue(MouseOverGlyphCheckedProperty); }
            set { SetValue(MouseOverGlyphCheckedProperty, value); }
        }

        public Brush MouseOverGlyphUnchecked {
            get { return (Brush)GetValue(MouseOverGlyphUncheckedProperty); }
            set { SetValue(MouseOverGlyphUncheckedProperty, value); }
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

        public Brush PressedGlyphChecked {
            get { return (Brush)GetValue(PressedGlyphCheckedProperty); }
            set { SetValue(PressedGlyphCheckedProperty, value); }
        }

        public Brush PressedGlyphUnchecked {
            get { return (Brush)GetValue(PressedGlyphUncheckedProperty); }
            set { SetValue(PressedGlyphUncheckedProperty, value); }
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

        public Brush DisabledGlyphChecked {
            get { return (Brush)GetValue(DisabledGlyphCheckedProperty); }
            set { SetValue(DisabledGlyphCheckedProperty, value); }
        }

        public Brush DisabledGlyphUnchecked {
            get { return (Brush)GetValue(DisabledGlyphUncheckedProperty); }
            set { SetValue(DisabledGlyphUncheckedProperty, value); }
        }

        public CornerRadius CornerRadius {
            get { return (CornerRadius)GetValue(CornerRadiusProperty); }
            set { SetValue(CornerRadiusProperty, value); }
        }

        static ThemedCheckBox() {
            DefaultStyleKeyProperty.OverrideMetadata(typeof(ThemedCheckBox), new FrameworkPropertyMetadata(typeof(ThemedCheckBox)));
        }

        public static readonly DependencyProperty StaticBackgroundProperty = DependencyProperty.Register("StaticBackground", typeof(Brush), typeof(ThemedCheckBox), new PropertyMetadata());
        public static readonly DependencyProperty StaticForegroundProperty = DependencyProperty.Register("StaticForeground", typeof(Brush), typeof(ThemedCheckBox), new PropertyMetadata());
        public static readonly DependencyProperty StaticBorderProperty = DependencyProperty.Register("StaticBorder", typeof(Brush), typeof(ThemedCheckBox), new PropertyMetadata());
        public static readonly DependencyProperty StaticGlyphProperty = DependencyProperty.Register("StaticGlyph", typeof(Brush), typeof(ThemedCheckBox), new PropertyMetadata());
        public static readonly DependencyProperty StaticGlyphCheckedProperty = DependencyProperty.Register("StaticGlyphChecked", typeof(Brush), typeof(ThemedCheckBox), new PropertyMetadata());
        public static readonly DependencyProperty StaticGlyphUncheckedProperty = DependencyProperty.Register("StaticGlyphUnchecked", typeof(Brush), typeof(ThemedCheckBox), new PropertyMetadata());

        public static readonly DependencyProperty MouseOverBackgroundProperty = DependencyProperty.Register("MouseOverBackground", typeof(Brush), typeof(ThemedCheckBox), new PropertyMetadata());
        public static readonly DependencyProperty MouseOverForegroundProperty = DependencyProperty.Register("MouseOverForeground", typeof(Brush), typeof(ThemedCheckBox), new PropertyMetadata());
        public static readonly DependencyProperty MouseOverBorderProperty = DependencyProperty.Register("MouseOverBorder", typeof(Brush), typeof(ThemedCheckBox), new PropertyMetadata());
        public static readonly DependencyProperty MouseOverGlyphProperty = DependencyProperty.Register("MouseOverGlyph", typeof(Brush), typeof(ThemedCheckBox), new PropertyMetadata());
        public static readonly DependencyProperty MouseOverGlyphCheckedProperty = DependencyProperty.Register("MouseOverGlyphChecked", typeof(Brush), typeof(ThemedCheckBox), new PropertyMetadata());
        public static readonly DependencyProperty MouseOverGlyphUncheckedProperty = DependencyProperty.Register("MouseOverGlyphUnchecked", typeof(Brush), typeof(ThemedCheckBox), new PropertyMetadata());

        public static readonly DependencyProperty PressedBackgroundProperty = DependencyProperty.Register("PressedBackground", typeof(Brush), typeof(ThemedCheckBox), new PropertyMetadata());
        public static readonly DependencyProperty PressedForegroundProperty = DependencyProperty.Register("PressedForeground", typeof(Brush), typeof(ThemedCheckBox), new PropertyMetadata());
        public static readonly DependencyProperty PressedBorderProperty = DependencyProperty.Register("PressedBorder", typeof(Brush), typeof(ThemedCheckBox), new PropertyMetadata());
        public static readonly DependencyProperty PressedGlyphProperty = DependencyProperty.Register("PressedGlyph", typeof(Brush), typeof(ThemedCheckBox), new PropertyMetadata());
        public static readonly DependencyProperty PressedGlyphCheckedProperty = DependencyProperty.Register("PressedGlyphChecked", typeof(Brush), typeof(ThemedCheckBox), new PropertyMetadata());
        public static readonly DependencyProperty PressedGlyphUncheckedProperty = DependencyProperty.Register("PressedGlyphUnchecked", typeof(Brush), typeof(ThemedCheckBox), new PropertyMetadata());

        public static readonly DependencyProperty DisabledBackgroundProperty = DependencyProperty.Register("DisabledBackground", typeof(Brush), typeof(ThemedCheckBox), new PropertyMetadata());
        public static readonly DependencyProperty DisabledForegroundProperty = DependencyProperty.Register("DisabledForeground", typeof(Brush), typeof(ThemedCheckBox), new PropertyMetadata());
        public static readonly DependencyProperty DisabledBorderProperty = DependencyProperty.Register("DisabledBorder", typeof(Brush), typeof(ThemedCheckBox), new PropertyMetadata());
        public static readonly DependencyProperty DisabledGlyphProperty = DependencyProperty.Register("DisabledGlyph", typeof(Brush), typeof(ThemedCheckBox), new PropertyMetadata());
        public static readonly DependencyProperty DisabledGlyphCheckedProperty = DependencyProperty.Register("DisabledGlyphChecked", typeof(Brush), typeof(ThemedCheckBox), new PropertyMetadata());
        public static readonly DependencyProperty DisabledGlyphUncheckedProperty = DependencyProperty.Register("DisabledGlyphUnchecked", typeof(Brush), typeof(ThemedCheckBox), new PropertyMetadata());

        public static readonly DependencyProperty CornerRadiusProperty = DependencyProperty.Register("CornerRadius", typeof(CornerRadius), typeof(ThemedCheckBox), new PropertyMetadata());
    }
}
