using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;

namespace HMIGuiLibrary.Customcontrols {
    public class ThemedTextBox : TextBox {

        public Brush StaticBackground {
            get { return (Brush)GetValue(StaticBackgroundProperty); }
            set { SetValue(StaticBackgroundProperty, value); }
        }

        public Brush StaticBorder {
            get { return (Brush)GetValue(StaticBorderProperty); }
            set { SetValue(StaticBorderProperty, value); }
        }

        public Brush MouseOverBorder {
            get { return (Brush)GetValue(MouseOverBorderProperty); }
            set { SetValue(MouseOverBorderProperty, value); }
        }

        public Brush FocusBorder {
            get { return (Brush)GetValue(FocusBorderProperty); }
            set { SetValue(FocusBorderProperty, value); }
        }

        public CornerRadius CornerRadius {
            get { return (CornerRadius)GetValue(CornerRadiusProperty); }
            set { SetValue(CornerRadiusProperty, value); }
        }

        static ThemedTextBox() {
            DefaultStyleKeyProperty.OverrideMetadata(typeof(ThemedTextBox), new FrameworkPropertyMetadata(typeof(ThemedTextBox)));
        }

        public static readonly DependencyProperty StaticBackgroundProperty = DependencyProperty.Register("StaticBackground", typeof(Brush), typeof(ThemedTextBox), new PropertyMetadata());
        public static readonly DependencyProperty StaticBorderProperty = DependencyProperty.Register("StaticBorder", typeof(Brush), typeof(ThemedTextBox), new PropertyMetadata());
        public static readonly DependencyProperty MouseOverBorderProperty = DependencyProperty.Register("MouseOverBorder", typeof(Brush), typeof(ThemedTextBox), new PropertyMetadata());
        public static readonly DependencyProperty FocusBorderProperty = DependencyProperty.Register("FocusBorder", typeof(Brush), typeof(ThemedTextBox), new PropertyMetadata());
        public static readonly DependencyProperty CornerRadiusProperty = DependencyProperty.Register("CornerRadius", typeof(CornerRadius), typeof(ThemedTextBox), new PropertyMetadata());
    }
}
