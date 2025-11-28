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

        public string TranslationKeyReason {
            get { return (string)GetValue(TranslationKeyReasonProperty); }
            set {
                SetValue(TranslationKeyReasonProperty, value);
                SetValue(TranslationKeyAdditionalInfoProperty, UpdateTranslationKeyAdditionalInfo());
            }
        }

        public string TranslationKeyAdditionalInfo {
            get { return (string)GetValue(TranslationKeyAdditionalInfoProperty); }
            set { SetValue(TranslationKeyAdditionalInfoProperty, value); }
        }

        public string ConditionPath {
            get { return (string)GetValue(ConditionPathProperty); }
            set { SetValue(ConditionPathProperty, value); }
        }

        public bool? ConditionState {
            get { return (bool?)GetValue(ConditionStateProperty); }
            set {
                SetValue(ConditionStateProperty, value);
                SetValue(TranslationKeyAdditionalInfoProperty, UpdateTranslationKeyAdditionalInfo());
            }
        }

        public int Level {
            get { return (int)GetValue(LevelProperty); }
            set {
                SetValue(LevelProperty, value);
                SetValue(LevelWidthProperty, value * SingleLevelWidth);
            }
        }

        public int SingleLevelWidth {
            get { return (int)GetValue(SingleLevelWidthProperty); }
            set {
                SetValue(SingleLevelWidthProperty, value);
                SetValue(LevelWidthProperty, Level * value);
            }
        }

        public GridLength LevelWidth {
            get { return (GridLength)GetValue(LevelWidthProperty); }
            set { SetValue(LevelWidthProperty, value); }
        }

        public static readonly DependencyProperty TranslationKeyProperty = DependencyProperty.Register("TranslationKey", typeof(string), typeof(RunConditionCustomControl), new PropertyMetadata(""));
        public static readonly DependencyProperty TranslationKeyReasonProperty = DependencyProperty.Register("TranslationKeyReason", typeof(string), typeof(RunConditionCustomControl), new PropertyMetadata("", AdditionalInfoChanged));
        public static readonly DependencyProperty TranslationKeyAdditionalInfoProperty = DependencyProperty.Register("TranslationKeyAdditionalInfo", typeof(string), typeof(RunConditionCustomControl), new PropertyMetadata(""));
        public static readonly DependencyProperty ConditionPathProperty = DependencyProperty.Register("ConditionPath", typeof(string), typeof(RunConditionCustomControl), new PropertyMetadata(""));
        public static readonly DependencyProperty ConditionStateProperty = DependencyProperty.Register("ConditionState", typeof(bool?), typeof(RunConditionCustomControl), new PropertyMetadata(null, AdditionalInfoChanged));
        public static readonly DependencyProperty LevelProperty = DependencyProperty.Register("Level", typeof(int), typeof(RunConditionCustomControl), new PropertyMetadata(0, LevelWidthChanged));
        public static readonly DependencyProperty SingleLevelWidthProperty = DependencyProperty.Register("SingleLevelWidth", typeof(int), typeof(RunConditionCustomControl), new PropertyMetadata(30, LevelWidthChanged));
        public static readonly DependencyProperty LevelWidthProperty = DependencyProperty.Register("LevelWidth", typeof(GridLength), typeof(RunConditionCustomControl), new PropertyMetadata(new GridLength(0, GridUnitType.Pixel)));

        private static void LevelWidthChanged(DependencyObject d, DependencyPropertyChangedEventArgs e) {
            if (d is RunConditionCustomControl t) t.SetValue(LevelWidthProperty, new GridLength(t.Level * t.SingleLevelWidth, GridUnitType.Pixel));
        }

        private static void AdditionalInfoChanged(DependencyObject d, DependencyPropertyChangedEventArgs e) {
            if (d is RunConditionCustomControl t) t.SetValue(TranslationKeyAdditionalInfoProperty, t.UpdateTranslationKeyAdditionalInfo());
        }

        private string UpdateTranslationKeyAdditionalInfo() {
            return ((ConditionState == false) ? ((TranslationKeyReason.Contains("[") ? "" : "~") + ConditionPath + "\n" + TranslationKeyReason) : "~" + ConditionPath);
        }
    }
}
