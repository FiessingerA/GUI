using HMIUtilLibrary.Application;
using HMIUtilLibrary.Datatypes.Enums;
using HMIUtilLibrary.Datatypes.Interfaces;
using HMIUtilLibrary.Robots;
using System.ComponentModel;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Threading;
using Translate = HMIUtilLibrary.Application.CellTranslation;

namespace HMIGuiLibrary.Usercontrols.Subpanels {

    public delegate void TeachCurrentPosition(IRobotController controller);
    public delegate IGoal? GetMoveToPositionGoal(IRobotController controller);

    public partial class RobotInteractionUC : UserControl {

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

            CellSetup.LanguageChangedEvent += LoadTranslation;
            CellSetup.UserRoleChangedEvent += ConfigureUserRole;
            CellSetup.CellTaskStartingEvent += CellSetup_CellTaskStartingEvent;
            CellSetup.CellTaskEndedEvent += CellSetup_CellTaskEndedEvent;
            CellSetup.CellRunConditionChanged += CellSetup_CellRunConditionChanged;

            btnMoveToGoal.CallbackGetMoveToPositionGoal += TriggerGetMoveToPositionGoal;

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
            btnMoveToGoal.Content = Translate.ApplyCore("MOVE_TO_POSITION");
            rbMoveToPositionLin.Content = Translate.ApplyCore("LINEAR");
            rbMoveToPositionPtP.Content = Translate.ApplyCore("POINT_TO_POINT");
            lblSpeedSliderHeader.Content = Translate.ApplyCore("SPEED") + " (%):";
        }

        private IGoal? TriggerGetMoveToPositionGoal(IRobotController controller) {
            if (callback_get_move_to_position_goal != null) {
                return callback_get_move_to_position_goal(controller);
            } else {
                return null;
            }
        }

        private void ConfigureUserRole(object? sender, UserRoleChangedEventArgs e) {
            MovingAllowed = e.NewRole != null && e.NewRole.CheckGranted(EPermission.MoveRobots);
            btnMoveToGoal.MovingAllowed = MovingAllowed;
            SetMoveToButtonEnabled();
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
