using HMIUtilLibrary.Application;
using HMIUtilLibrary.Datatypes.Cell;
using HMIUtilLibrary.Datatypes.Interfaces;
using HMIUtilLibrary.Exceptions;
using HMIUtilLibrary.Robots;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Input;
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

    public class MoveToButtonControl : Button {
        static MoveToButtonControl() {
            DefaultStyleKeyProperty.OverrideMetadata(typeof(MoveToButtonControl), new FrameworkPropertyMetadata(typeof(MoveToButtonControl)));
        }

        public static readonly DependencyProperty StateProperty = DependencyProperty.Register("State", typeof(EMoveToButtonState), typeof(MoveToButtonControl), new PropertyMetadata(EMoveToButtonState.NEUTRAL));

        public EMoveToButtonState State {
            get { return (EMoveToButtonState)GetValue(StateProperty); }
            set { SetValue(StateProperty, value); }
        }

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
                                if (goal is CartesianGoal cg) Controller.MoveLin(cg, Controller.MoveToDynamic, false);
                                if (goal is JointsGoal jg) Controller.MoveLin(jg, Controller.MoveToDynamic, false);
                            } else if (ptp_movement) {
                                if (goal is CartesianGoal cg) Controller.MovePtP(cg, Controller.MoveToDynamic, false);
                                if (goal is JointsGoal jg) Controller.MovePtP(jg, Controller.MoveToDynamic, false);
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
                IsEnabled = CellSetup.CurrentTask == null && Controller != null && Controller.RunCondition && MovingAllowed;
            }), DispatcherPriority.Normal);
        }
    }
}
