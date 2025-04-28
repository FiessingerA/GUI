using HMIUtilLibrary.Application;
using HMIUtilLibrary.Datatypes.Cell;
using HMIUtilLibrary.Robots;
using HMIUtilLibrary.Exceptions;
using System.ComponentModel;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Threading;
using Translate = HMIUtilLibrary.Application.CellTranslation;
using HMIGuiLibrary.Customcontrols;
using System.Windows.Data;

namespace HMIGuiLibrary.Usercontrols.Subelements {

    public delegate void TeachCurrentPosition(IRobotController controller);
    public delegate Goal? GetMoveToPositionGoal(IRobotController controller);

    public partial class RobotInteractionUC : UserControl {

        public TeachCurrentPosition? CallbackTeachCurrentPosition;
        public GetMoveToPositionGoal? CallbackGetMoveToPositionGoal;

        private bool moving = false;
        private bool stop_requested = false;
        private bool moving_failed = false;

        public RobotInteractionUC() {
            InitializeComponent();

            CellSetup.LanguageChangedEvent += LoadTranslation;
            CellSetup.CellTaskStartingEvent += CellSetup_CellTaskStartingEvent;
            CellSetup.CellTaskEndedEvent += CellSetup_CellTaskEndedEvent;
            CellSetup.CellRunConditionChanged += CellSetup_CellRunConditionChanged;

            LoadTranslation(null, EventArgs.Empty);
            Load();
        }

        private void Load() {
            cbTakeFromSource.ItemsSource = CellSetup.RobotControllers;
            rbMoveToPositionPtP.IsChecked = true;
            if (cbTakeFromSource.Items.Count > 0) cbTakeFromSource.SelectedIndex = 0;
        }

        private void LoadTranslation(object? sender, EventArgs e) {
            btnTakeCurrentPosition.Content = Translate.ApplyCore("TEACH_CURRENT_TCP");
            btnMoveToPosition.Content = Translate.ApplyCore("MOVE_TO_POSITION");
            rbMoveToPositionLin.Content = Translate.ApplyCore("LINEAR");
            rbMoveToPositionPtP.Content = Translate.ApplyCore("POINT_TO_POINT");
            lblSpeedSliderHeader.Content = Translate.ApplyCore("SPEED") + " (%):";
        }

        private void OnLoaded(object sender, RoutedEventArgs e) {
            if (Window.GetWindow(this) != null) Window.GetWindow(this).Closing += OnClosing;
        }

        public void SetEditable(bool editable) {
            btnTakeCurrentPosition.IsEnabled = editable;
        }

        private void OnClosing(object? sender, CancelEventArgs e) {
            CellSetup.LanguageChangedEvent -= LoadTranslation;
            CellSetup.CellTaskStartingEvent -= CellSetup_CellTaskStartingEvent;
            CellSetup.CellTaskEndedEvent -= CellSetup_CellTaskEndedEvent;
            CellSetup.CellRunConditionChanged -= CellSetup_CellRunConditionChanged;
            BindingOperations.ClearBinding(sldSpeed, Slider.ValueProperty);
        }

        private void CellSetup_CellTaskEndedEvent(object? sender, CellTaskEndedEventArgs e) {
            SetButtonEnabled(btnMoveToPosition);
        }

        private void CellSetup_CellTaskStartingEvent(object? sender, CellTaskStartingEventArgs e) {
            SetButtonEnabled(btnMoveToPosition);
        }

        private void CellSetup_CellRunConditionChanged(object? sender, RunConditionsChangedEventArgs e) {
            SetButtonEnabled(btnMoveToPosition);
        }

        private void btnTeachCurrentTCP_Click(object sender, RoutedEventArgs e) {
            if (cbTakeFromSource.SelectedItem != null && cbTakeFromSource.SelectedItem is IRobotController && CallbackTeachCurrentPosition != null) {
                CallbackTeachCurrentPosition((IRobotController)cbTakeFromSource.SelectedItem);
            }
        }

        private void btnMoveTCPToPosition_Start(object sender, MouseButtonEventArgs e) {
            bool lin = rbMoveToPositionLin.IsChecked == true;
            bool ptp = rbMoveToPositionPtP.IsChecked == true;
            if (cbTakeFromSource.SelectedItem != null && cbTakeFromSource.SelectedItem is IRobotController && CallbackGetMoveToPositionGoal != null) {
                IRobotController controller = (IRobotController)cbTakeFromSource.SelectedItem;
                Goal? goal = CallbackGetMoveToPositionGoal(controller);
                stop_requested = false;
                SetButtonState(btnMoveToPosition, EMoveToButtonState.NEUTRAL);
                if (goal != null && controller.MoveToDynamic != null) {
                    Task task = Task.Factory.StartNew(() => {
                        SetButtonState(btnMoveToPosition, EMoveToButtonState.PREPARING);
                        for (int i = 0; i < 15; i++) {
                            Thread.Sleep(100);
                            if (stop_requested) {
                                SetButtonState(btnMoveToPosition, EMoveToButtonState.NEUTRAL);
                                return;
                            }
                        }
                        SetButtonState(btnMoveToPosition, EMoveToButtonState.MOVING);
                        try {
                            moving = true;
                            moving_failed = false;
                            if (lin) {
                                controller.MoveLin(goal, controller.MoveToDynamic, false);
                            } else if (ptp) {
                                controller.MovePtP(goal, controller.MoveToDynamic, false);
                            }
                            moving = false;
                        } catch (CellExecutionException) {
                            moving = false;
                            moving_failed = true;
                        }
                        SetButtonState(btnMoveToPosition, moving_failed ? EMoveToButtonState.FAILED : (stop_requested ? EMoveToButtonState.ABORTED : EMoveToButtonState.SUCCEEDED));

                        Thread.Sleep(1500);
                        SetButtonState(btnMoveToPosition, EMoveToButtonState.NEUTRAL);
                    });
                }
            }
        }

        private void SetButtonState(MoveToButtonControl btn, EMoveToButtonState state) {
            this.Dispatcher.Invoke(new Action(() => {
                btn.State = state;
            }), DispatcherPriority.Normal);
        }

        private void SetButtonEnabled(MoveToButtonControl btn) {
            this.Dispatcher.Invoke(new Action(() => {
                if (cbTakeFromSource.SelectedItem != null && cbTakeFromSource.SelectedItem is IRobotController && CallbackTeachCurrentPosition != null) {
                    btn.IsEnabled = CellSetup.CurrentTask == null && ((IRobotController)cbTakeFromSource.SelectedItem).RunCondition;
                }
            }), DispatcherPriority.Normal);
        }

        private void btnMoveTCPToPosition_Stop(object sender, MouseButtonEventArgs e) {
            stop_requested = true;
            if (cbTakeFromSource.SelectedItem != null && cbTakeFromSource.SelectedItem is IRobotController && moving) {
                IRobotController controller = (IRobotController)cbTakeFromSource.SelectedItem;
                controller.StopRobot();
            }
        }

        private void cmbRobotController_SelectionChanged(object sender, SelectionChangedEventArgs e) {
            if (cbTakeFromSource.SelectedItem != null && cbTakeFromSource.SelectedItem is IRobotController) {
                IRobotController controller = (IRobotController)cbTakeFromSource.SelectedItem;
                BindingOperations.SetBinding(sldSpeed, Slider.ValueProperty, new Binding() { Source = controller, Path = new PropertyPath("SpeedScalePercent"), Mode = BindingMode.TwoWay });
            } else {
                BindingOperations.ClearBinding(sldSpeed, Slider.ValueProperty);
            }
        }
    }
}
