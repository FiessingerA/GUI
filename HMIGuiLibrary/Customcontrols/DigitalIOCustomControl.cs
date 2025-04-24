using System.Windows;
using System.Windows.Controls;

namespace HMIGuiLibrary.Customcontrols {
    public class DigitalIOCustomControl : CheckBox {
        static DigitalIOCustomControl() {
            DefaultStyleKeyProperty.OverrideMetadata(typeof(DigitalIOCustomControl), new FrameworkPropertyMetadata(typeof(DigitalIOCustomControl)));
        }

        public bool IsSimulated {
            get { return (bool)GetValue(IsSimulatedProperty); }
            set { SetValue(IsSimulatedProperty, value); }
        }

        public bool IsOutput {
            get { return (bool)GetValue(IsOutputProperty); }
            set { SetValue(IsOutputProperty, value); }
        }

        public string DisplayName {
            get { return (string)GetValue(DisplayNameProperty); }
            set { SetValue(DisplayNameProperty, value); }
        }

        public string ApplicationName {
            get { return (string)GetValue(ApplicationNameProperty); }
            set { SetValue(ApplicationNameProperty, value); }
        }

        public string TranslatedOn {
            get { return (string)GetValue(TranslatedOnProperty); }
            set { SetValue(TranslatedOnProperty, value); }
        }

        public string TranslatedOff {
            get { return (string)GetValue(TranslatedOffProperty); }
            set { SetValue(TranslatedOffProperty, value); }
        }

        public string TranslatedSimulated {
            get { return (string)GetValue(TranslatedSimulatedProperty); }
            set { SetValue(TranslatedSimulatedProperty, value); }
        }

        public static readonly DependencyProperty IsSimulatedProperty = DependencyProperty.Register("IsSimulated", typeof(bool), typeof(DigitalIOCustomControl), new PropertyMetadata(false));
        public static readonly DependencyProperty IsOutputProperty = DependencyProperty.Register("IsOutput", typeof(bool), typeof(DigitalIOCustomControl), new PropertyMetadata(false));
        public static readonly DependencyProperty DisplayNameProperty = DependencyProperty.Register("DisplayName", typeof(string), typeof(DigitalIOCustomControl), new PropertyMetadata(""));
        public static readonly DependencyProperty ApplicationNameProperty = DependencyProperty.Register("ApplicationName", typeof(string), typeof(DigitalIOCustomControl), new PropertyMetadata(""));
        public static readonly DependencyProperty TranslatedOnProperty = DependencyProperty.Register("TranslatedOn", typeof(string), typeof(DigitalIOCustomControl), new PropertyMetadata("On"));
        public static readonly DependencyProperty TranslatedOffProperty = DependencyProperty.Register("TranslatedOff", typeof(string), typeof(DigitalIOCustomControl), new PropertyMetadata("Off"));
        public static readonly DependencyProperty TranslatedSimulatedProperty = DependencyProperty.Register("TranslatedSimulated", typeof(string), typeof(DigitalIOCustomControl), new PropertyMetadata("Simulated"));
    }
}
