using System.Windows;
using System.Windows.Controls;

namespace HMIGuiLibrary.Customcontrols {
    public class TwoStateCustomControl : CheckBox {
        static TwoStateCustomControl() {
            DefaultStyleKeyProperty.OverrideMetadata(typeof(TwoStateCustomControl), new FrameworkPropertyMetadata(typeof(TwoStateCustomControl)));
        }

        public string DisplayName {
            get { return (string)GetValue(DisplayNameProperty); }
            set { SetValue(DisplayNameProperty, value); }
        }

        public string TranslatedOn {
            get { return (string)GetValue(TranslatedOnProperty); }
            set { SetValue(TranslatedOnProperty, value); }
        }

        public string TranslatedOff {
            get { return (string)GetValue(TranslatedOffProperty); }
            set { SetValue(TranslatedOffProperty, value); }
        }

        public static readonly DependencyProperty DisplayNameProperty = DependencyProperty.Register("DisplayName", typeof(string), typeof(TwoStateCustomControl), new PropertyMetadata(""));
        public static readonly DependencyProperty TranslatedOnProperty = DependencyProperty.Register("TranslatedOn", typeof(string), typeof(TwoStateCustomControl), new PropertyMetadata("On"));
        public static readonly DependencyProperty TranslatedOffProperty = DependencyProperty.Register("TranslatedOff", typeof(string), typeof(TwoStateCustomControl), new PropertyMetadata("Off"));
    }
}
