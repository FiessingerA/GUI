using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;

namespace HMIGuiLibrary.Customcontrols {
    public class ThemedComboBox : ComboBox {

        public Brush StaticBackground {
            get { return (Brush)GetValue(StaticBackgroundProperty); }
            set { SetValue(StaticBackgroundProperty, value); }
        }

        public Brush StaticBorder {
            get { return (Brush)GetValue(StaticBorderProperty); }
            set { SetValue(StaticBorderProperty, value); }
        }

        public CornerRadius CornerRadius {
            get { return (CornerRadius)GetValue(CornerRadiusProperty); }
            set { SetValue(CornerRadiusProperty, value); }
        }

        static ThemedComboBox() {
            DefaultStyleKeyProperty.OverrideMetadata(typeof(ThemedComboBox), new FrameworkPropertyMetadata(typeof(ThemedComboBox)));
        }

        public static readonly DependencyProperty StaticBackgroundProperty = DependencyProperty.Register("StaticBackground", typeof(Brush), typeof(ThemedComboBox), new PropertyMetadata());
        public static readonly DependencyProperty StaticBorderProperty = DependencyProperty.Register("StaticBorder", typeof(Brush), typeof(ThemedComboBox), new PropertyMetadata());

        public static readonly DependencyProperty CornerRadiusProperty = DependencyProperty.Register("CornerRadius", typeof(CornerRadius), typeof(ThemedComboBox), new PropertyMetadata());
    }
}
