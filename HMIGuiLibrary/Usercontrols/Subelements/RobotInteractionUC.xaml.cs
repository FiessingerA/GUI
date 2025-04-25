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
        }

        private void OnLoaded(object sender, RoutedEventArgs e) {
            if (Window.GetWindow(this) != null) Window.GetWindow(this).Closing += OnClosing;
        }

        public void SetEditable(bool editable) {
            btnTakeCurrentPosition.IsEnabled = editable;
            cbTakeFromSource.IsEnabled = editable;
        }

        private void OnClosing(object? sender, CancelEventArgs e) {
            CellSetup.LanguageChangedEvent -= LoadTranslation;
            CellSetup.CellTaskStartingEvent -= CellSetup_CellTaskStartingEvent;
            CellSetup.CellTaskEndedEvent -= CellSetup_CellTaskEndedEvent;
        }

        private void CellSetup_CellTaskEndedEvent(object? sender, CellTaskEndedEventArgs e) {
            this.Dispatcher.Invoke(new Action(() => {
                btnMoveToPosition.IsEnabled = true;
            }), DispatcherPriority.Normal);
        }

        private void CellSetup_CellTaskStartingEvent(object? sender, CellTaskStartingEventArgs e) {
            this.Dispatcher.Invoke(new Action(() => {
                btnMoveToPosition.IsEnabled = false;
            }), DispatcherPriority.Normal);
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
                if (goal != null) {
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
                            if (lin) {
                                controller.MoveLin(goal, 10, 10, 0, false);
                            } else if (ptp) {
                                controller.MovePtP(goal, 10, 10, 0, false);
                            }
                            moving = false;
                            moving_failed = false;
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

        private void btnMoveTCPToPosition_Stop(object sender, MouseButtonEventArgs e) {
            stop_requested = true;
            if (cbTakeFromSource.SelectedItem != null && cbTakeFromSource.SelectedItem is IRobotController && moving) {
                IRobotController controller = (IRobotController)cbTakeFromSource.SelectedItem;
                controller.StopRobot();
            }
        }
    }
}
