using System.Windows.Data;

namespace HMIGuiLibrary.Elements {
    public class ExplicitlyUntranslatedConverter : IValueConverter {

        public object Convert(object value, Type targetType, object parameter, System.Globalization.CultureInfo culture) {
            if (value is string s) {
                return string.IsNullOrEmpty(s) ? s : "~" + s;
            } else {
                if (value == null || value.ToString() == null) {
                    s = "";
                } else {
                    s = value.ToString()!;
                }
                return string.IsNullOrEmpty(s) ? s : "~" + s;
            }
        }

        public object ConvertBack(object value, Type targetType, object parameter, System.Globalization.CultureInfo culture) {
            throw new NotImplementedException();
        }
    }
}
