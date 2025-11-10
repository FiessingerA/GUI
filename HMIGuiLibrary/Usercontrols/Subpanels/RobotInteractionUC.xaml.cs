using HMIGuiLibrary.Elements;
using HMIUtilLibrary.Application;
using HMIUtilLibrary.Datatypes.Enums;
using HMIUtilLibrary.Datatypes.Interfaces;
using HMIUtilLibrary.Robots;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Threading;

namespace HMIGuiLibrary.Usercontrols.Subpanels {

    public delegate void TeachCurrentPosition(IRobotController controller);
    public delegate IGoal? GetMoveToPositionGoal(IRobotController controller);

    public partial class RobotInteractionUC : UserControl {

        private WindowStateWatcher? window_watcher;
        public bool MovingAllowed { get; private set; } = false;

        private GetMoveToPositionGoal? callback_get_move_to_position_goal = null;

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

            btnMoveToGoal.CallbackGetMoveToPositionGoal += TriggerGetMoveToPositionGoal;

            Load();
        }

        private void Load() {
            window_watcher = new WindowStateWatcher(this);
            window_watcher.SubscribeToWindowClosedEvent(OnWindowClosed);
            window_watcher.SubscribeToCellUserRoleChangedEvent(OnUserRoleChanged);
            window_watcher.SubscribeToCellTaskStartingEvent(SetMoveToButtonEnabled);
            window_watcher.SubscribeToCellTaskEndedEvent(SetMoveToButtonEnabled);
            window_watcher.LinkListToCollection(cbRobotController, CellSetup.RobotControllers, false);
            rbMoveToPositionPtP.IsChecked = true;
            if (cbRobotController.Items.Count > 0) cbRobotController.SelectedIndex = 0;

            SetMoveToButtonEnabled();
        }

        private IGoal? TriggerGetMoveToPositionGoal(IRobotController controller) {
            if (callback_get_move_to_position_goal != null) {
                return callback_get_move_to_position_goal(controller);
            } else {
                return null;
            }
        }

        private void OnUserRoleChanged(UserRoleChangedEventArgs e) {
            MovingAllowed = CellSetup.CheckGranted(e.NewRole, EPermission.MoveRobots);
            btnMoveToGoal.MovingAllowed = MovingAllowed;
            SetMoveToButtonEnabled();
        }

        public void SetEditable(bool editable) {
            btnTakeCurrentPosition.IsEnabled = editable;
        }

        private void OnWindowClosed() {
            BindingOperations.ClearBinding(sldSpeed, Slider.ValueProperty);
        }

        private void btnTeachCurrentTCP_Click(object sender, RoutedEventArgs e) {
            if (cbRobotController.SelectedItem is IRobotController controller && CallbackTeachCurrentPosition != null && CellSetup.LicenceCheckLazy(true)) {
                CallbackTeachCurrentPosition(controller);
            }
        }

        private void SetMoveToButtonEnabled() {
            this.Dispatcher.InvokeAsync(new Action(() => {
                ConfigureMovement();

                if (cbRobotController.SelectedItem is IRobotController controller && CallbackGetMoveToPositionGoal != null && MovingAllowed) {
                    sldSpeed.IsEnabled = true;
                    rbMoveToPositionLin.IsEnabled = true;
                    rbMoveToPositionPtP.IsEnabled = true;
                } else {
                    sldSpeed.IsEnabled = false;
                    rbMoveToPositionLin.IsEnabled = false;
                    rbMoveToPositionPtP.IsEnabled = false;
                }
            }), DispatcherPriority.Normal);
        }

        private void cmbRobotController_SelectionChanged(object sender, SelectionChangedEventArgs e) {
            if (cbRobotController.SelectedItem is IRobotController controller) {
                foreach (object? unselected in e.RemovedItems) {
                    if (unselected is IRobotController unselected_controller) {
                        window_watcher?.UnsubscribeFromRunConditionObserverStateChangedEvent(unselected_controller.RobotReadyObserver);
                    }
                }

                window_watcher?.SubscribeToRunConditionObserverStateChangedEvent(controller.RobotReadyObserver, SetMoveToButtonEnabled);

                BindingOperations.SetBinding(sldSpeed, Slider.ValueProperty, new Binding() { Source = controller, Path = new PropertyPath("SpeedScalePercent"), Mode = BindingMode.TwoWay });
            } else {
                BindingOperations.ClearBinding(sldSpeed, Slider.ValueProperty);
            }

            ConfigureMovement();
            SetMoveToButtonEnabled();
        }

        private void MovementType_Changed(object sender, RoutedEventArgs e) {
            ConfigureMovement();
        }

        private void ConfigureMovement() {
            if (cbRobotController.SelectedItem is IRobotController controller) {
                btnMoveToGoal.Configure(controller, rbMoveToPositionLin.IsChecked == true, rbMoveToPositionPtP.IsChecked == true);
            } else {
                btnMoveToGoal.Configure(null, rbMoveToPositionLin.IsChecked == true, rbMoveToPositionPtP.IsChecked == true);
            }
        }

    }
}
