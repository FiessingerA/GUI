using HMIUtilLibrary.Application;
using HMIUtilLibrary.Datatypes.Cell;
using HMIUtilLibrary.Robots;
using System.ComponentModel;
using System.Diagnostics;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using Translate = HMIUtilLibrary.Application.CellTranslation;

namespace HMIGuiLibrary.Usercontrols.Subelements {

    public delegate void TeachCurrentPosition(IRobotController controller);
    public delegate Goal? GetMoveToPositionGoal(IRobotController controller);

    public partial class RobotInteractionUC : UserControl {

        public TeachCurrentPosition? CallbackTeachCurrentPosition;
        public GetMoveToPositionGoal? CallbackGetMoveToPositionGoal;

        private bool moving = false;

        public RobotInteractionUC() {
            InitializeComponent();

            CellSetup.LanguageChangedEvent += LoadTranslation;

            LoadTranslation(null, EventArgs.Empty);
            Load();
        }

        private void Load() {
            cbTakeFromSource.ItemsSource = CellSetup.RobotControllers;
            if (cbTakeFromSource.Items.Count > 0) cbTakeFromSource.SelectedIndex = 0;
        }

        private void LoadTranslation(object? sender, EventArgs e) {
            btnTakeCurrentPosition.Content = Translate.ApplyCore("TEACH_CURRENT_TCP");
            btnMoveToPositionPtP.Content = Translate.ApplyCore("MOVE_TO_POSITION_PTP");
            btnMoveToPositionLin.Content = Translate.ApplyCore("MOVE_TO_POSITION_LIN");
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
        }

        private void btnTeachCurrentTCP_Click(object sender, RoutedEventArgs e) {
            Debug.WriteLine("Teach Current Position");
            if (cbTakeFromSource.SelectedItem != null && cbTakeFromSource.SelectedItem is IRobotController && CallbackTeachCurrentPosition != null) {
                CallbackTeachCurrentPosition((IRobotController)cbTakeFromSource.SelectedItem);
            }
        }

        private void btnMoveTCPToPositionPtP_Start(object sender, MouseButtonEventArgs e) {
            Debug.WriteLine("Ptp Start Enter");
            if (cbTakeFromSource.SelectedItem != null && cbTakeFromSource.SelectedItem is IRobotController && CallbackGetMoveToPositionGoal != null) {
                IRobotController controller = (IRobotController)cbTakeFromSource.SelectedItem;
                Goal? goal = CallbackGetMoveToPositionGoal(controller);
                if (goal != null) {
                    Task task = Task.Factory.StartNew(() => {
                        moving = true;
                        Debug.WriteLine("Ptp Start");
                        controller.MovePtP(goal, 10, 10, 0, false);
                        moving = false;
                        Debug.WriteLine("Ptp Reached");
                    });
                }                
            }
            Debug.WriteLine("Ptp Start Exit");
        }

        private void btnMoveTCPToPositionLin_Start(object sender, MouseButtonEventArgs e) {
            Debug.WriteLine("Lin Start Enter");
            if (cbTakeFromSource.SelectedItem != null && cbTakeFromSource.SelectedItem is IRobotController && CallbackGetMoveToPositionGoal != null) {
                IRobotController controller = (IRobotController)cbTakeFromSource.SelectedItem;
                Goal? goal = CallbackGetMoveToPositionGoal(controller);
                if (goal != null) {
                    Task task = Task.Factory.StartNew(() => {
                        moving = true;
                        Debug.WriteLine("Lin Start");
                        controller.MoveLin(goal, 50, 50, 0, false);
                        moving = false;
                        Debug.WriteLine("Lin Reached");
                    });
                }
            }
            Debug.WriteLine("Lin Start Exit");
        }

        private void btnMoveTCPToPosition_Stop(object sender, MouseButtonEventArgs e) {
            Debug.WriteLine("Stop Enter");
            if (cbTakeFromSource.SelectedItem != null && cbTakeFromSource.SelectedItem is IRobotController && moving) {
                IRobotController controller = (IRobotController)cbTakeFromSource.SelectedItem;
                Debug.WriteLine("Requesting Stop");
                controller.StopRobot();
                Debug.WriteLine("Executed Stop");
            }
            Debug.WriteLine("Stop Exit");
        }
    }
}
