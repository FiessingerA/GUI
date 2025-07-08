using HMIGuiLibrary.Customcontrols;
using HMIUtilLibrary.Application;
using HMIUtilLibrary.Datatypes.Cell;
using HMIUtilLibrary.Datatypes.Enums;
using HMIUtilLibrary.Datatypes.Interfaces;
using HMIUtilLibrary.Exceptions;
using HMIUtilLibrary.Robots;
using System.ComponentModel;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Input;
using System.Windows.Threading;
using Translate = HMIUtilLibrary.Application.CellTranslation;

namespace HMIGuiLibrary.Usercontrols.Subpanels {

    public delegate void TeachCurrentPosition(IRobotController controller);
    public delegate IGoal? GetMoveToPositionGoal(IRobotController controller);

    public partial class RobotInteractionUC : UserControl {

        public bool MovingAllowed { get; private set; } = false;

        private GetMoveToPositionGoal? callback_get_move_to_position_goal = null;
        private bool moving = false;
        private bool stop_requested = false;
        private bool moving_failed = false;

        public TeachCurrentPosition? CallbackTeachCurrentPosition { get; set; } = null;
        public GetMoveToPositionGoal? CallbackGetMoveToPositionGoal {
            get { return callback_get_move_to_position_goal; }

            set {
                callback_get_move_to_position_goal = value;
                SetMoveToButtonEnabled();
            }
        }

        public RobotInteractionUC() {
            InitializeComponent();

            CellSetup.LicenceCheckLazy(false);

            CellSetup.LanguageChangedEvent += LoadTranslation;
            CellSetup.UserRoleChangedEvent += ConfigureUserRole;
            CellSetup.CellTaskStartingEvent += CellSetup_CellTaskStartingEvent;
            CellSetup.CellTaskEndedEvent += CellSetup_CellTaskEndedEvent;
            CellSetup.CellRunConditionChanged += CellSetup_CellRunConditionChanged;

            LoadTranslation(null, EventArgs.Empty);
            ConfigureUserRole(null, new UserRoleChangedEventArgs(CellSetup.CurrentUserRole));
            Load();
        }

        private void Load() {
            cbRobotController.ItemsSource = CellSetup.RobotControllers;
            rbMoveToPositionPtP.IsChecked = true;
            if (cbRobotController.Items.Count > 0) cbRobotController.SelectedIndex = 0;

            SetMoveToButtonEnabled();
        }

        private void LoadTranslation(object? sender, EventArgs e) {
            btnTakeCurrentPosition.Content = Translate.ApplyCore("TEACH_CURRENT_TCP");
            btnMoveToPosition.Content = Translate.ApplyCore("MOVE_TO_POSITION");
            rbMoveToPositionLin.Content = Translate.ApplyCore("LINEAR");
            rbMoveToPositionPtP.Content = Translate.ApplyCore("POINT_TO_POINT");
            lblSpeedSliderHeader.Content = Translate.ApplyCore("SPEED") + " (%):";
        }

        private void ConfigureUserRole(object? sender, UserRoleChangedEventArgs e) {
            MovingAllowed = e.NewRole != null && e.NewRole.CheckGranted(EPermission.MoveRobots);
        }

        private void OnLoaded(object sender, RoutedEventArgs e) {
            if (Window.GetWindow(this) != null) Window.GetWindow(this).Closing += OnClosing;
        }

        public void SetEditable(bool editable) {
            btnTakeCurrentPosition.IsEnabled = editable;
        }

        private void OnClosing(object? sender, CancelEventArgs e) {
            CellSetup.LanguageChangedEvent -= LoadTranslation;
            CellSetup.UserRoleChangedEvent -= ConfigureUserRole;
            CellSetup.CellTaskStartingEvent -= CellSetup_CellTaskStartingEvent;
            CellSetup.CellTaskEndedEvent -= CellSetup_CellTaskEndedEvent;
            CellSetup.CellRunConditionChanged -= CellSetup_CellRunConditionChanged;
            BindingOperations.ClearBinding(sldSpeed, Slider.ValueProperty);
        }

        private void CellSetup_CellTaskEndedEvent(object? sender, CellTaskEndedEventArgs e) {
            SetMoveToButtonEnabled();
        }

        private void CellSetup_CellTaskStartingEvent(object? sender, CellTaskStartingEventArgs e) {
            SetMoveToButtonEnabled();
        }

        private void CellSetup_CellRunConditionChanged(object? sender, RunConditionsChangedEventArgs e) {
            SetMoveToButtonEnabled();
        }

        private void btnTeachCurrentTCP_Click(object sender, RoutedEventArgs e) {
            if (cbRobotController.SelectedItem != null && cbRobotController.SelectedItem is IRobotController && CallbackTeachCurrentPosition != null && CellSetup.LicenceCheckLazy(true)) {
                CallbackTeachCurrentPosition((IRobotController)cbRobotController.SelectedItem);
            }
        }

        private void btnMoveTCPToPosition_Start(object sender, MouseButtonEventArgs e) {
            bool lin = rbMoveToPositionLin.IsChecked == true;
            bool ptp = rbMoveToPositionPtP.IsChecked == true;
            if (cbRobotController.SelectedItem != null && cbRobotController.SelectedItem is IRobotController && CallbackGetMoveToPositionGoal != null && CellSetup.LicenceCheckLazy(true)) {
                IRobotController controller = (IRobotController)cbRobotController.SelectedItem;
                IGoal? goal = CallbackGetMoveToPositionGoal(controller);
                stop_requested = false;
                SetMoveToButtonState(EMoveToButtonState.NEUTRAL);
                if (goal != null && controller.MoveToDynamic != null) {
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
                            if (lin) {
                                if (goal is CartesianGoal cg) controller.MoveLin(cg, controller.MoveToDynamic, false);
                                if (goal is JointsGoal jg) controller.MoveLin(jg, controller.MoveToDynamic, false);
                            } else if (ptp) {
                                if (goal is CartesianGoal cg) controller.MovePtP(cg, controller.MoveToDynamic, false);
                                if (goal is JointsGoal jg) controller.MovePtP(jg, controller.MoveToDynamic, false);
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

        private void SetMoveToButtonState(EMoveToButtonState state) {
            this.Dispatcher.Invoke(new Action(() => {
                btnMoveToPosition.State = state;
            }), DispatcherPriority.Normal);
        }

        private void SetMoveToButtonEnabled() {
            this.Dispatcher.Invoke(new Action(() => {
                if (cbRobotController.SelectedItem != null && cbRobotController.SelectedItem is IRobotController && CallbackGetMoveToPositionGoal != null && MovingAllowed) {
                    btnMoveToPosition.IsEnabled = CellSetup.CurrentTask == null && ((IRobotController)cbRobotController.SelectedItem).RunCondition;
                    sldSpeed.IsEnabled = true;
                    rbMoveToPositionLin.IsEnabled = true;
                    rbMoveToPositionPtP.IsEnabled = true;
                } else {
                    btnMoveToPosition.IsEnabled = false;
                    sldSpeed.IsEnabled = false;
                    rbMoveToPositionLin.IsEnabled = false;
                    rbMoveToPositionPtP.IsEnabled = false;
                }
            }), DispatcherPriority.Normal);
        }

        private void btnMoveTCPToPosition_Stop(object sender, MouseButtonEventArgs e) {
            stop_requested = true;
            if (cbRobotController.SelectedItem != null && cbRobotController.SelectedItem is IRobotController && moving) {
                IRobotController controller = (IRobotController)cbRobotController.SelectedItem;
                controller.StopRobot();
            }
        }

        private void cmbRobotController_SelectionChanged(object sender, SelectionChangedEventArgs e) {
            if (cbRobotController.SelectedItem != null && cbRobotController.SelectedItem is IRobotController) {
                IRobotController controller = (IRobotController)cbRobotController.SelectedItem;
                BindingOperations.SetBinding(sldSpeed, Slider.ValueProperty, new Binding() { Source = controller, Path = new PropertyPath("SpeedScalePercent"), Mode = BindingMode.TwoWay });
            } else {
                BindingOperations.ClearBinding(sldSpeed, Slider.ValueProperty);
            }

            SetMoveToButtonEnabled();
        }
    }
}
