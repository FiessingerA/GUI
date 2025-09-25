using System.Windows;
using System.Windows.Media;

namespace HMIGuiLibrary.Customcontrols {
    public class IconTabItem : TranslatedTabItem {
        static IconTabItem() {
            DefaultStyleKeyProperty.OverrideMetadata(typeof(IconTabItem), new FrameworkPropertyMetadata(typeof(IconLabel)));
        }

        public string IconSource {
            get { return (string)GetValue(IconSourceProperty); }
            set { SetValue(IconSourceProperty, value); }
        }

        public Brush IconColor {
            get { return (Brush)GetValue(IconColorProperty); }
            set { SetValue(IconColorProperty, value); }
        }

        public double IconHeight {
            get { return (double)GetValue(IconHeightProperty); }
            set { SetValue(IconHeightProperty, value); }
        }

        public GridLength IconSpacing {
            get { return (GridLength)GetValue(IconSpacingProperty); }
            set { SetValue(IconSpacingProperty, value); }
        }

        public static readonly DependencyProperty IconSourceProperty = DependencyProperty.Register(nameof(IconSource), typeof(string), typeof(IconTabItem), new PropertyMetadata(null));
        public static readonly DependencyProperty IconColorProperty = DependencyProperty.Register(nameof(IconColor), typeof(Brush), typeof(IconTabItem), new PropertyMetadata(Brushes.Black));
        public static readonly DependencyProperty IconHeightProperty = DependencyProperty.Register(nameof(IconHeight), typeof(double), typeof(IconTabItem), new PropertyMetadata(30.0));
        public static readonly DependencyProperty IconSpacingProperty = DependencyProperty.Register(nameof(IconSpacing), typeof(GridLength), typeof(IconTabItem), new PropertyMetadata(GridLength.Auto));
    }
}