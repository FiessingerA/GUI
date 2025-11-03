using HMIUtilLibrary.Datatypes.Cell;
using HMIUtilLibrary.Datatypes.Enums;
using System.Windows;
using System.Windows.Controls;

namespace HMIGuiLibrary.Customcontrols {
    internal class NotificationCustomControl : UserControl {

        static NotificationCustomControl() {
            DefaultStyleKeyProperty.OverrideMetadata(typeof(NotificationCustomControl), new FrameworkPropertyMetadata(typeof(NotificationCustomControl)));
        }

        public ENotificationSeverity Severity {
            get { return (ENotificationSeverity)GetValue(SeverityProperty); }
            set { SetValue(SeverityProperty, value); }
        }

        public string TranslationKeySeverity {
            get { return (string)GetValue(TranslationKeySeverityProperty); }
            set { SetValue(TranslationKeySeverityProperty, value); }
        }

        public string TranslationKeyDisplayName {
            get { return (string)GetValue(TranslationKeyDisplayNameProperty); }
            set { SetValue(TranslationKeyDisplayNameProperty, value); }
        }

        public string TranslationKeyDescription {
            get { return (string)GetValue(TranslationKeyDescriptionProperty); }
            set { SetValue(TranslationKeyDescriptionProperty, value); }
        }

        public string NotificationId {
            get { return (string)GetValue(NotificationIdProperty); }
            set { SetValue(NotificationIdProperty, value); }
        }

        public event RoutedPropertyChangedEventHandler<object> AcknowledgeClick {
            add { AddHandler(AcknowledgeButtonClickEvent, value); }
            remove { RemoveHandler(AcknowledgeButtonClickEvent, value); }
        }

        private void AcknowledgeButton_Click(object sender, RoutedEventArgs e) {
            RaiseEvent(new RoutedEventArgs(AcknowledgeButtonClickEvent, sender));
        }

        public override void OnApplyTemplate() {
            if (GetTemplateChild("acknowledge") is Button btn) {
                btn.Click += new RoutedEventHandler(AcknowledgeButton_Click);
            }

            base.OnApplyTemplate();
        }

        public static readonly DependencyProperty TranslationKeySeverityProperty = DependencyProperty.Register("TranslationKeySeverity", typeof(string), typeof(NotificationCustomControl), new PropertyMetadata(""));
        public static readonly DependencyProperty TranslationKeyDisplayNameProperty = DependencyProperty.Register("TranslationKeyDisplayName", typeof(string), typeof(NotificationCustomControl), new PropertyMetadata(""));
        public static readonly DependencyProperty TranslationKeyDescriptionProperty = DependencyProperty.Register("TranslationKeyDescription", typeof(string), typeof(NotificationCustomControl), new PropertyMetadata(""));

        public static readonly DependencyProperty SeverityProperty = DependencyProperty.Register("Severity", typeof(ENotificationSeverity), typeof(NotificationCustomControl), new PropertyMetadata(ENotificationSeverity.Information));

        public static readonly DependencyProperty NotificationIdProperty = DependencyProperty.Register("NotificationId", typeof(string), typeof(NotificationCustomControl), new PropertyMetadata());

        public static readonly RoutedEvent AcknowledgeButtonClickEvent = EventManager.RegisterRoutedEvent("AcknowledgeClick", RoutingStrategy.Bubble, typeof(RoutedEventHandler), typeof(NotificationCustomControl));
    }
}
