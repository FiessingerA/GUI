using System.Windows;
using System.Windows.Controls;

namespace HMIGuiLibrary.Customcontrols {

    public enum EMoveToButtonState {
        NEUTRAL,
        PREPARING,
        MOVING,
        SUCCEEDED,
        ABORTED,
        FAILED
    }

    public class MoveToButtonControl : Button {
        static MoveToButtonControl() {
            DefaultStyleKeyProperty.OverrideMetadata(typeof(MoveToButtonControl), new FrameworkPropertyMetadata(typeof(MoveToButtonControl)));
        }

        public EMoveToButtonState State {
            get { return (EMoveToButtonState)GetValue(StateProperty); }
            set { SetValue(StateProperty, value); }
        }

        public static readonly DependencyProperty StateProperty = DependencyProperty.Register("State", typeof(EMoveToButtonState), typeof(MoveToButtonControl), new PropertyMetadata(EMoveToButtonState.NEUTRAL));
    }
}
