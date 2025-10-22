using System.Windows;
using System.Windows.Controls.Primitives;
using System.Windows.Media;

namespace HMIGuiLibrary.Customcontrols {
    public class ThemedComboBoxToggleButton : ToggleButton {

        public Brush StaticBackground {
            get { return (Brush)GetValue(StaticBackgroundProperty); }
            set { SetValue(StaticBackgroundProperty, value); }
        }

        public Brush StaticBorder {
            get { return (Brush)GetValue(StaticBorderProperty); }
            set { SetValue(StaticBorderProperty, value); }
        }

        public Brush StaticGlyph {
            get { return (Brush)GetValue(StaticGlyphProperty); }
            set { SetValue(StaticGlyphProperty, value); }
        }

        public Brush StaticEditableBackground {
            get { return (Brush)GetValue(StaticEditableBackgroundProperty); }
            set { SetValue(StaticEditableBackgroundProperty, value); }
        }

        public Brush StaticEditableBorder {
            get { return (Brush)GetValue(StaticEditableBorderProperty); }
            set { SetValue(StaticEditableBorderProperty, value); }
        }

        public Brush StaticEditableButtonBackground {
            get { return (Brush)GetValue(StaticEditableButtonBackgroundProperty); }
            set { SetValue(StaticEditableButtonBackgroundProperty, value); }
        }

        public Brush StaticEditableButtonBorder {
            get { return (Brush)GetValue(StaticEditableButtonBorderProperty); }
            set { SetValue(StaticEditableButtonBorderProperty, value); }
        }

        public Brush MouseOverBackground {
            get { return (Brush)GetValue(MouseOverBackgroundProperty); }
            set { SetValue(MouseOverBackgroundProperty, value); }
        }

        public Brush MouseOverBorder {
            get { return (Brush)GetValue(MouseOverBorderProperty); }
            set { SetValue(MouseOverBorderProperty, value); }
        }

        public Brush MouseOverGlyph {
            get { return (Brush)GetValue(MouseOverGlyphProperty); }
            set { SetValue(MouseOverGlyphProperty, value); }
        }

        public Brush MouseOverEditableBackground {
            get { return (Brush)GetValue(MouseOverEditableBackgroundProperty); }
            set { SetValue(MouseOverEditableBackgroundProperty, value); }
        }

        public Brush MouseOverEditableBorder {
            get { return (Brush)GetValue(MouseOverEditableBorderProperty); }
            set { SetValue(MouseOverEditableBorderProperty, value); }
        }

        public Brush MouseOverEditableButtonBackground {
            get { return (Brush)GetValue(MouseOverEditableButtonBackgroundProperty); }
            set { SetValue(MouseOverEditableButtonBackgroundProperty, value); }
        }

        public Brush MouseOverEditableButtonBorder {
            get { return (Brush)GetValue(MouseOverEditableButtonBorderProperty); }
            set { SetValue(MouseOverEditableButtonBorderProperty, value); }
        }

        public Brush PressedBackground {
            get { return (Brush)GetValue(PressedBackgroundProperty); }
            set { SetValue(PressedBackgroundProperty, value); }
        }

        public Brush PressedBorder {
            get { return (Brush)GetValue(PressedBorderProperty); }
            set { SetValue(PressedBorderProperty, value); }
        }

        public Brush PressedGlyph {
            get { return (Brush)GetValue(PressedGlyphProperty); }
            set { SetValue(PressedGlyphProperty, value); }
        }

        public Brush PressedEditableBackground {
            get { return (Brush)GetValue(PressedEditableBackgroundProperty); }
            set { SetValue(PressedEditableBackgroundProperty, value); }
        }

        public Brush PressedEditableBorder {
            get { return (Brush)GetValue(PressedEditableBorderProperty); }
            set { SetValue(PressedEditableBorderProperty, value); }
        }

        public Brush PressedEditableButtonBackground {
            get { return (Brush)GetValue(PressedEditableButtonBackgroundProperty); }
            set { SetValue(PressedEditableButtonBackgroundProperty, value); }
        }

        public Brush PressedEditableButtonBorder {
            get { return (Brush)GetValue(PressedEditableButtonBorderProperty); }
            set { SetValue(PressedEditableButtonBorderProperty, value); }
        }

        public Brush DisabledBackground {
            get { return (Brush)GetValue(DisabledBackgroundProperty); }
            set { SetValue(DisabledBackgroundProperty, value); }
        }

        public Brush DisabledBorder {
            get { return (Brush)GetValue(DisabledBorderProperty); }
            set { SetValue(DisabledBorderProperty, value); }
        }
        public Brush DisabledGlyph {
            get { return (Brush)GetValue(DisabledGlyphProperty); }
            set { SetValue(DisabledGlyphProperty, value); }
        }

        public Brush DisabledEditableBackground {
            get { return (Brush)GetValue(DisabledEditableBackgroundProperty); }
            set { SetValue(DisabledEditableBackgroundProperty, value); }
        }

        public Brush DisabledEditableBorder {
            get { return (Brush)GetValue(DisabledEditableBorderProperty); }
            set { SetValue(DisabledEditableBorderProperty, value); }
        }

        public Brush DisabledEditableButtonBackground {
            get { return (Brush)GetValue(DisabledEditableButtonBackgroundProperty); }
            set { SetValue(DisabledEditableButtonBackgroundProperty, value); }
        }

        public Brush DisabledEditableButtonBorder {
            get { return (Brush)GetValue(DisabledEditableButtonBorderProperty); }
            set { SetValue(DisabledEditableButtonBorderProperty, value); }
        }

        public CornerRadius CornerRadius {
            get { return (CornerRadius)GetValue(CornerRadiusProperty); }
            set { SetValue(CornerRadiusProperty, value); }
        }

        static ThemedComboBoxToggleButton() {
            DefaultStyleKeyProperty.OverrideMetadata(typeof(ThemedComboBoxToggleButton), new FrameworkPropertyMetadata(typeof(ThemedComboBoxToggleButton)));
        }

        public static readonly DependencyProperty StaticBackgroundProperty = DependencyProperty.Register("StaticBackground", typeof(Brush), typeof(ThemedComboBoxToggleButton), new PropertyMetadata());
        public static readonly DependencyProperty StaticBorderProperty = DependencyProperty.Register("StaticBorder", typeof(Brush), typeof(ThemedComboBoxToggleButton), new PropertyMetadata());
        public static readonly DependencyProperty StaticGlyphProperty = DependencyProperty.Register("StaticGlyph", typeof(Brush), typeof(ThemedComboBoxToggleButton), new PropertyMetadata());
        public static readonly DependencyProperty StaticEditableBackgroundProperty = DependencyProperty.Register("StaticEditableBackground", typeof(Brush), typeof(ThemedComboBoxToggleButton), new PropertyMetadata());
        public static readonly DependencyProperty StaticEditableBorderProperty = DependencyProperty.Register("StaticEditableBorder", typeof(Brush), typeof(ThemedComboBoxToggleButton), new PropertyMetadata());
        public static readonly DependencyProperty StaticEditableButtonBackgroundProperty = DependencyProperty.Register("StaticEditableButtonBackground", typeof(Brush), typeof(ThemedComboBoxToggleButton), new PropertyMetadata());
        public static readonly DependencyProperty StaticEditableButtonBorderProperty = DependencyProperty.Register("StaticEditableButtonBorder", typeof(Brush), typeof(ThemedComboBoxToggleButton), new PropertyMetadata());

        public static readonly DependencyProperty MouseOverBackgroundProperty = DependencyProperty.Register("MouseOverBackground", typeof(Brush), typeof(ThemedComboBoxToggleButton), new PropertyMetadata());
        public static readonly DependencyProperty MouseOverBorderProperty = DependencyProperty.Register("MouseOverBorder", typeof(Brush), typeof(ThemedComboBoxToggleButton), new PropertyMetadata());
        public static readonly DependencyProperty MouseOverGlyphProperty = DependencyProperty.Register("MouseOverGlyph", typeof(Brush), typeof(ThemedComboBoxToggleButton), new PropertyMetadata());
        public static readonly DependencyProperty MouseOverEditableBackgroundProperty = DependencyProperty.Register("MouseOverEditableBackground", typeof(Brush), typeof(ThemedComboBoxToggleButton), new PropertyMetadata());
        public static readonly DependencyProperty MouseOverEditableBorderProperty = DependencyProperty.Register("MouseOverEditableBorder", typeof(Brush), typeof(ThemedComboBoxToggleButton), new PropertyMetadata());
        public static readonly DependencyProperty MouseOverEditableButtonBackgroundProperty = DependencyProperty.Register("MouseOverEditableButtonBackground", typeof(Brush), typeof(ThemedComboBoxToggleButton), new PropertyMetadata());
        public static readonly DependencyProperty MouseOverEditableButtonBorderProperty = DependencyProperty.Register("MouseOverEditableButtonBorder", typeof(Brush), typeof(ThemedComboBoxToggleButton), new PropertyMetadata());

        public static readonly DependencyProperty PressedBackgroundProperty = DependencyProperty.Register("PressedBackground", typeof(Brush), typeof(ThemedComboBoxToggleButton), new PropertyMetadata());
        public static readonly DependencyProperty PressedBorderProperty = DependencyProperty.Register("PressedBorder", typeof(Brush), typeof(ThemedComboBoxToggleButton), new PropertyMetadata());
        public static readonly DependencyProperty PressedGlyphProperty = DependencyProperty.Register("PressedGlyph", typeof(Brush), typeof(ThemedComboBoxToggleButton), new PropertyMetadata());
        public static readonly DependencyProperty PressedEditableBackgroundProperty = DependencyProperty.Register("PressedEditableBackground", typeof(Brush), typeof(ThemedComboBoxToggleButton), new PropertyMetadata());
        public static readonly DependencyProperty PressedEditableBorderProperty = DependencyProperty.Register("PressedEditableBorder", typeof(Brush), typeof(ThemedComboBoxToggleButton), new PropertyMetadata());
        public static readonly DependencyProperty PressedEditableButtonBackgroundProperty = DependencyProperty.Register("PressedEditableButtonBackground", typeof(Brush), typeof(ThemedComboBoxToggleButton), new PropertyMetadata());
        public static readonly DependencyProperty PressedEditableButtonBorderProperty = DependencyProperty.Register("PressedEditableButtonBorder", typeof(Brush), typeof(ThemedComboBoxToggleButton), new PropertyMetadata());

        public static readonly DependencyProperty DisabledBackgroundProperty = DependencyProperty.Register("DisabledBackground", typeof(Brush), typeof(ThemedComboBoxToggleButton), new PropertyMetadata());
        public static readonly DependencyProperty DisabledBorderProperty = DependencyProperty.Register("DisabledBorder", typeof(Brush), typeof(ThemedComboBoxToggleButton), new PropertyMetadata());
        public static readonly DependencyProperty DisabledGlyphProperty = DependencyProperty.Register("DisabledGlyph", typeof(Brush), typeof(ThemedComboBoxToggleButton), new PropertyMetadata());
        public static readonly DependencyProperty DisabledEditableBackgroundProperty = DependencyProperty.Register("DisabledEditableBackground", typeof(Brush), typeof(ThemedComboBoxToggleButton), new PropertyMetadata());
        public static readonly DependencyProperty DisabledEditableBorderProperty = DependencyProperty.Register("DisabledEditableBorder", typeof(Brush), typeof(ThemedComboBoxToggleButton), new PropertyMetadata());
        public static readonly DependencyProperty DisabledEditableButtonBackgroundProperty = DependencyProperty.Register("DisabledEditableButtonBackground", typeof(Brush), typeof(ThemedComboBoxToggleButton), new PropertyMetadata());
        public static readonly DependencyProperty DisabledEditableButtonBorderProperty = DependencyProperty.Register("DisabledEditableButtonBorder", typeof(Brush), typeof(ThemedComboBoxToggleButton), new PropertyMetadata());

        public static readonly DependencyProperty CornerRadiusProperty = DependencyProperty.Register("CornerRadius", typeof(CornerRadius), typeof(ThemedComboBoxToggleButton), new PropertyMetadata());
    }
}
