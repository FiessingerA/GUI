using System.Windows;

namespace HMIGuiLibrary.Themes
{
    public static class ThemeProperties {
        public static CornerRadius GetCornerRadius(DependencyObject obj) {
            return (CornerRadius)obj.GetValue(CornerRadiusProperty);
        }

        public static void SetCornerRadius(DependencyObject obj, CornerRadius value) {
            obj.SetValue(CornerRadiusProperty, value);
        }

        public static readonly DependencyProperty CornerRadiusProperty = DependencyProperty.RegisterAttached("CornerRadius", typeof(CornerRadius), typeof(ThemeProperties), new FrameworkPropertyMetadata());
    }
}
