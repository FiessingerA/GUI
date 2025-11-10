using HMIUtilLibrary.Application;
using HMIUtilLibrary.Datatypes.Interfaces;
using HMIUtilLibrary.Exceptions;
using HMIUtilLibrary.Robots;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Threading;

namespace HMIGuiLibrary.Customcontrols {

    public delegate IGoal? GetMoveToPositionGoal(IRobotController controller);

    public enum EMoveToButtonState {
        NEUTRAL,
        PREPARING,
        MOVING,
        SUCCEEDED,
        ABORTED,
        FAILED
    }

    public class MoveToButtonControl : TranslatedButton {
        static MoveToButtonControl() {
            DefaultStyleKeyProperty.OverrideMetadata(typeof(MoveToButtonControl), new FrameworkPropertyMetadata(typeof(MoveToButtonControl)));
        }

        public EMoveToButtonState State {
            get { return (EMoveToButtonState)GetValue(StateProperty); }
            set { SetValue(StateProperty, value); }
        }

        public Brush PendingBackground {
            get { return (Brush)GetValue(PendingBackgroundProperty); }
            set { SetValue(PendingBackgroundProperty, value); }
        }

        public Brush PendingForeground {
            get { return (Brush)GetValue(PendingForegroundProperty); }
            set { SetValue(PendingForegroundProperty, value); }
        }

        public Brush SucceededBackground {
            get { return (Brush)GetValue(SucceededBackgroundProperty); }
            set { SetValue(SucceededBackgroundProperty, value); }
        }

        public Brush SucceededForeground {
            get { return (Brush)GetValue(SucceededForegroundProperty); }
            set { SetValue(SucceededForegroundProperty, value); }
        }

        public Brush AbortedBackground {
            get { return (Brush)GetValue(AbortedBackgroundProperty); }
            set { SetValue(AbortedBackgroundProperty, value); }
        }

        public Brush AbortedForeground {
            get { return (Brush)GetValue(AbortedForegroundProperty); }
            set { SetValue(AbortedForegroundProperty, value); }
        }

        public Brush FailedBackground {
            get { return (Brush)GetValue(FailedBackgroundProperty); }
            set { SetValue(FailedBackgroundProperty, value); }
        }

        public Brush FailedForeground {
            get { return (Brush)GetValue(FailedForegroundProperty); }
            set { SetValue(FailedForegroundProperty, value); }
        }

        public static readonly DependencyProperty StateProperty = DependencyProperty.Register("State", typeof(EMoveToButtonState), typeof(MoveToButtonControl), new PropertyMetadata(EMoveToButtonState.NEUTRAL));

        public static readonly DependencyProperty PendingBackgroundProperty = DependencyProperty.Register("PendingBackground", typeof(Brush), typeof(MoveToButtonControl), new PropertyMetadata());
        public static readonly DependencyProperty PendingForegroundProperty = DependencyProperty.Register("PendingForeground", typeof(Brush), typeof(MoveToButtonControl), new PropertyMetadata());

        public static readonly DependencyProperty SucceededBackgroundProperty = DependencyProperty.Register("SucceededBackground", typeof(Brush), typeof(MoveToButtonControl), new PropertyMetadata());
        public static readonly DependencyProperty SucceededForegroundProperty = DependencyProperty.Register("SucceededForeground", typeof(Brush), typeof(MoveToButtonControl), new PropertyMetadata());

        public static readonly DependencyProperty AbortedBackgroundProperty = DependencyProperty.Register("AbortedBackground", typeof(Brush), typeof(MoveToButtonControl), new PropertyMetadata());
        public static readonly DependencyProperty AbortedForegroundProperty = DependencyProperty.Register("AbortedForeground", typeof(Brush), typeof(MoveToButtonControl), new PropertyMetadata());

        public static readonly DependencyProperty FailedBackgroundProperty = DependencyProperty.Register("FailedBackground", typeof(Brush), typeof(MoveToButtonControl), new PropertyMetadata());
        public static readonly DependencyProperty FailedForegroundProperty = DependencyProperty.Register("FailedForeground", typeof(Brush), typeof(MoveToButtonControl), new PropertyMetadata());

        private GetMoveToPositionGoal? callback_get_move_to_position_goal = null;
        public GetMoveToPositionGoal? CallbackGetMoveToPositionGoal {
            get { return callback_get_move_to_position_goal; }

            set {
                callback_get_move_to_position_goal = value;
                SetMoveToButtonEnabled();
            }
        }

        public bool MovingAllowed {
            get { return moving_allowed; }

            set {
                moving_allowed = value;
                SetMoveToButtonEnabled();
            }
        }

        private IGoal? MovementGoal;
        private IRobotController? Controller;
        private bool lin_movement = false;
        private bool ptp_movement = false;

        private bool moving = false;
        private bool stop_requested = false;
        private bool moving_failed = false;
        private bool moving_allowed = false;

        public MoveToButtonControl() {
            PreviewMouseDown += btnMoveTCPToPosition_Start;
            PreviewMouseUp += btnMoveTCPToPosition_Stop;
            SetMoveToButtonEnabled();
        }

        public void Configure(IGoal goal, IRobotController controller, bool lin, bool ptp) {
            // fixed goal
            // button text shown from the configured goal
            MovementGoal = goal;
            Controller = controller;
            lin_movement = lin;
            ptp_movement = ptp;

            BindingOperations.SetBinding(this, ContentProperty, new Binding() { Source = MovementGoal, Path = new PropertyPath("DisplayName.Text") });

            SetMoveToButtonEnabled();
        }

        public void Configure(IRobotController? controller, bool lin, bool ptp) {
            // dynamic goal, feeded by the callback function
            // fixed button text, configured in the parent user control

            MovementGoal = null;
            Controller = controller;
            lin_movement = lin;
            ptp_movement = ptp;

            SetMoveToButtonEnabled();
        }

        private void btnMoveTCPToPosition_Start(object sender, MouseButtonEventArgs e) {

            if (Controller == null) return;

            IGoal? goal = MovementGoal;

            if (goal == null && CallbackGetMoveToPositionGoal != null) goal = CallbackGetMoveToPositionGoal(Controller);

            if (Controller != null && goal != null && CellSetup.LicenceCheckLazy(true)) {
                stop_requested = false;
                SetMoveToButtonState(EMoveToButtonState.NEUTRAL);
                if (Controller.MoveToDynamic != null) {
                    Task task = Task.Factory.StartNew(() => {
                        SetMoveToButtonState(EMoveToButtonState.PREPARING);
                        for (int i = 0; i < 10; i++) {
                            Thread.Sleep(100);
                            if (stop_requested) {
                                SetMoveToButtonState(EMoveToButtonState.NEUTRAL);
                                return;
                            }
                        }
                        SetMoveToButtonState(EMoveToButtonState.MOVING);
                        try {
                            moving = true;
                            moving_failed = false;
                            if (lin_movement) {
                                if (goal is ICartesianGoal cg) Controller.MoveLin(cg, Controller.MoveToDynamic, false);
                                if (goal is IJointsGoal jg) Controller.MoveLin(jg, Controller.MoveToDynamic, false);
                            } else if (ptp_movement) {
                                if (goal is ICartesianGoal cg) Controller.MovePtP(cg, Controller.MoveToDynamic, false);
                                if (goal is IJointsGoal jg) Controller.MovePtP(jg, Controller.MoveToDynamic, false);
                            }
                            moving = false;
                        } catch (CellExecutionException) {
                            moving = false;
                            moving_failed = true;
                        }
                        SetMoveToButtonState(moving_failed ? EMoveToButtonState.FAILED : (stop_requested ? EMoveToButtonState.ABORTED : EMoveToButtonState.SUCCEEDED));

                        Thread.Sleep(1500);
                        SetMoveToButtonState(EMoveToButtonState.NEUTRAL);
                    });
                }
            }
        }

        private void btnMoveTCPToPosition_Stop(object sender, MouseButtonEventArgs e) {
            stop_requested = true;
            if (Controller != null && moving) {
                Controller.StopRobot();
            }
        }

        private void SetMoveToButtonState(EMoveToButtonState state) {
            this.Dispatcher.InvokeAsync(new Action(() => {
                State = state;
            }), DispatcherPriority.Normal);
        }

        public void SetMoveToButtonEnabled() {
            this.Dispatcher.InvokeAsync(new Action(() => {
                IsEnabled = CellSetup.CurrentTask == null && Controller != null && Controller.RobotRunCondition.Evaluate() == true && MovingAllowed;
                TranslationKeyToolTip = (Controller != null && Controller.RobotReadyObserver != null) ? Controller.RobotReadyObserver.GetTranslationKeyPathsState() : "";
            }), DispatcherPriority.Normal);
        }
    }
}
