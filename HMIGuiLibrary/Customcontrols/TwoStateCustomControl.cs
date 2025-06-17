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

        public string OnText {
            get { return (string)GetValue(OnTextProperty); }
            set { SetValue(OnTextProperty, value); }
        }

        public string OffText {
            get { return (string)GetValue(OffTextProperty); }
            set { SetValue(OffTextProperty, value); }
        }

        public static readonly DependencyProperty DisplayNameProperty = DependencyProperty.Register("DisplayName", typeof(string), typeof(TwoStateCustomControl), new PropertyMetadata(""));
        public static readonly DependencyProperty OnTextProperty = DependencyProperty.Register("OnText", typeof(string), typeof(TwoStateCustomControl), new PropertyMetadata("On"));
        public static readonly DependencyProperty OffTextProperty = DependencyProperty.Register("OffText", typeof(string), typeof(TwoStateCustomControl), new PropertyMetadata("Off"));
    }
}
