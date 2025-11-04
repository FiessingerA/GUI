using System.Windows;
using System.Windows.Controls;

namespace HMIGuiLibrary.Customcontrols {
    internal class RunConditionCustomControl : UserControl {

        static RunConditionCustomControl() {
            DefaultStyleKeyProperty.OverrideMetadata(typeof(RunConditionCustomControl), new FrameworkPropertyMetadata(typeof(RunConditionCustomControl)));
        }

        public string TranslationKey {
            get { return (string)GetValue(TranslationKeyProperty); }
            set { SetValue(TranslationKeyProperty, value); }
        }

        public string ConditionPath {
            get { return (string)GetValue(ConditionPathProperty); }
            set { SetValue(ConditionPathProperty, value); }
        }

        public bool ConditionState {
            get { return (bool)GetValue(ConditionStateProperty); }
            set { SetValue(ConditionStateProperty, value); }
        }

        public static readonly DependencyProperty TranslationKeyProperty = DependencyProperty.Register("TranslationKey", typeof(string), typeof(RunConditionCustomControl), new PropertyMetadata(""));
        public static readonly DependencyProperty ConditionPathProperty = DependencyProperty.Register("ConditionPath", typeof(string), typeof(RunConditionCustomControl), new PropertyMetadata(""));
        public static readonly DependencyProperty ConditionStateProperty = DependencyProperty.Register("ConditionState", typeof(bool), typeof(RunConditionCustomControl), new PropertyMetadata(false));
    }
}
