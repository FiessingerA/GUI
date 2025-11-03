using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;

namespace HMIGuiLibrary.Customcontrols {
    public class ThemedItemsControl : ItemsControl {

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

        public CornerRadius CornerRadius {
            get { return (CornerRadius)GetValue(CornerRadiusProperty); }
            set { SetValue(CornerRadiusProperty, value); }
        }

        public string TranslationKeyEmptyList {
            get { return (string)GetValue(TranslationKeyEmptyListProperty); }
            set {
                SetValue(TranslationKeyEmptyListProperty, value);
            }
        }

        static ThemedItemsControl() {
            DefaultStyleKeyProperty.OverrideMetadata(typeof(ThemedItemsControl), new FrameworkPropertyMetadata(typeof(ThemedItemsControl)));
        }

        public static readonly DependencyProperty TranslationKeyEmptyListProperty = DependencyProperty.Register("TranslationKeyEmptyList", typeof(string), typeof(ThemedItemsControl), new PropertyMetadata(""));

        public static readonly DependencyProperty StaticBackgroundProperty = DependencyProperty.Register("StaticBackground", typeof(Brush), typeof(ThemedItemsControl), new PropertyMetadata());
        public static readonly DependencyProperty StaticForegroundProperty = DependencyProperty.Register("StaticForeground", typeof(Brush), typeof(ThemedItemsControl), new PropertyMetadata());
        public static readonly DependencyProperty StaticBorderProperty = DependencyProperty.Register("StaticBorder", typeof(Brush), typeof(ThemedItemsControl), new PropertyMetadata());

        public static readonly DependencyProperty CornerRadiusProperty = DependencyProperty.Register("CornerRadius", typeof(CornerRadius), typeof(ThemedItemsControl), new PropertyMetadata());
    }
}
