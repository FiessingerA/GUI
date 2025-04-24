using HMIUtilLibrary.Datatypes.Basic;
using System.Windows.Data;

namespace HMIGuiLibrary.Elements {
    public class BoolToTranslatedStringConverter : IValueConverter {
        public TranslateableProperty FalseValue { get; set; }
        public TranslateableProperty TrueValue { get; set; }

        public BoolToTranslatedStringConverter(TranslateableProperty false_value_, TranslateableProperty true_value_) {
            FalseValue = false_value_;
            TrueValue = true_value_;
        }

        public object Convert(object value, Type targetType, object parameter, System.Globalization.CultureInfo culture) {
            if (value == null) {
                return FalseValue;
            } else {
                return (bool)value ? TrueValue : FalseValue;
            }
        }

        public object ConvertBack(object value, Type targetType, object parameter, System.Globalization.CultureInfo culture) {
            return value != null ? value.Equals(TrueValue) : false;
        }
    }
}
