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

        public Style ToggelButtonStyle {
            get { return (Style)GetValue(ToggelButtonStyleProperty); }
            set { SetValue(ToggelButtonStyleProperty, value); }
        }

        public ControlTemplate ComboBoxTemplate {
            get { return (ControlTemplate)GetValue(ComboBoxTemplateProperty); }
            set { SetValue(ComboBoxTemplateProperty, value); }
        }

        public Brush DropdownStaticBackgroundColor {
            get { return (Brush)GetValue(DropdownStaticBackgroundColorProperty); }
            set { SetValue(DropdownStaticBackgroundColorProperty, value); }
        }
        




        static ThemedComboBox() {
            DefaultStyleKeyProperty.OverrideMetadata(typeof(ThemedComboBox), new FrameworkPropertyMetadata(typeof(ThemedComboBox)));
        }

        public static readonly DependencyProperty StaticBackgroundProperty = DependencyProperty.Register("StaticBackground", typeof(Brush), typeof(ThemedComboBox), new PropertyMetadata());
        public static readonly DependencyProperty StaticBorderProperty = DependencyProperty.Register("StaticBorder", typeof(Brush), typeof(ThemedComboBox), new PropertyMetadata());

        public static readonly DependencyProperty CornerRadiusProperty = DependencyProperty.Register("CornerRadius", typeof(CornerRadius), typeof(ThemedComboBox), new PropertyMetadata());

        public static readonly DependencyProperty ToggelButtonStyleProperty = DependencyProperty.Register("ToggelButtonStyle", typeof(Style), typeof(ThemedComboBox), new PropertyMetadata());
        public static readonly DependencyProperty ComboBoxTemplateProperty = DependencyProperty.Register("ComboBoxTemplate", typeof(ControlTemplate), typeof(ThemedComboBox), new PropertyMetadata());
        public static readonly DependencyProperty DropdownStaticBackgroundColorProperty = DependencyProperty.Register("DropdownStaticBackgroundColor", typeof(Brush), typeof(ThemedComboBox), new PropertyMetadata());
    }
}
