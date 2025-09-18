using System.Windows;
using System.Windows.Media;

namespace HMIGuiLibrary.Customcontrols {
    public class IconButton : TranslatedButton {
        static IconButton() {
            DefaultStyleKeyProperty.OverrideMetadata(typeof(IconButton), new FrameworkPropertyMetadata(typeof(IconButton)));
        }

        public string IconSource {
            get { return (string)GetValue(IconSourceProperty); }
            set { SetValue(IconSourceProperty, value); }
        }

        public Brush IconColor {
            get { return (Brush)GetValue(IconColorProperty); }
            set { SetValue(IconColorProperty, value); }
        }

        public String IconHeight {
            get { return (String)GetValue(IconHeightProperty); }
            set { SetValue(IconHeightProperty, value); }
        }

        public static readonly DependencyProperty IconSourceProperty = DependencyProperty.Register(nameof(IconSource), typeof(string), typeof(IconButton), new PropertyMetadata(null));
        public static readonly DependencyProperty IconColorProperty = DependencyProperty.Register(nameof(IconColor), typeof(Brush), typeof(IconButton), new PropertyMetadata(Brushes.Black));
        public static readonly DependencyProperty IconHeightProperty = DependencyProperty.Register(nameof(IconHeight), typeof(String), typeof(IconButton), new PropertyMetadata("30"));
    }
}