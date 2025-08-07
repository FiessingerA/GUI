using HMIUtilLibrary.Application;
using HMIUtilLibrary.Datatypes.Basic;
using HMIUtilLibrary.Datatypes.Cell;
using HMIUtilLibrary.Datatypes.Enums;
using HMIUtilLibrary.Logging;
using Translate = HMIUtilLibrary.Application.CellTranslation;
using Frame = HMIUtilLibrary.Datatypes.Cell.Frame;
using Grid = HMIUtilLibrary.Datatypes.Cell.Grid;

namespace HMIExampleProject1 {
    public class ApplicationProgram {

        public static ApplicationProgram Instance { get; private set; }

        public ApplicationProperties Properties { get; private set; }

        static ApplicationProgram() {
            Instance = new ApplicationProgram();
        }

        public ApplicationProgram() {
            Properties = new ApplicationProperties();
        }

        public void Setup() {
            Logger.StartNewLogSession();

            // ToDo: Remove loading of custom translation file, if not needed.
            Translate.CustomTranslationFile = "TranslationCustom.csv";
            Translate.LoadLanguageCodes();

            if (!CellSetup.LoadGeneral()) {
                Translate.LoadTranslation("en");
            } else {
                Translate.LoadTranslation(Translate.CurrentLanguageCode);
            }

            if (!CellSetup.LoadAccessData(CellSetup.SkipFileLoading)) {
                CellSetup.Roles.Clear();
                CellSetup.Roles.Add(new Role("<ROLE_ADMIN>", "admin", PermissionExtensions.AllPermissions()));
                // ToDo: Add new user roles, e.g.:
                // CellSetup.Roles.Add(new Role("<ROLE_TECHNICIAN>", "technician", [EPermission.StartTasks, EPermission.SeeRobots, EPermission.MoveRobots, EPermission.SeeIOs, EPermission.ToggleIOs, EPermission.SeeGrids, EPermission.ChangeGrids, EPermission.SeeGoals, EPermission.SeeNotifications, EPermission.SeeLogs], false));
                // CellSetup.Roles.Add(new Role("<ROLE_OPERATOR>", "operator", [EPermission.StartTasks, EPermission.SeeRobots, EPermission.MoveRobots, EPermission.SeeIOs, EPermission.ToggleIOs, EPermission.SeeGrids, EPermission.ChangeGrids, EPermission.SeeNotifications, EPermission.SeeLogs], false));

                CellSetup.ClearUsers();
                CellSetup.AddUser(new User("Admin", "admin_pw", "admin"));
                // ToDo: Add new initial users
                CellSetup.SaveAccessData();
            }

            if (!CellSetup.LoadFrames(CellSetup.SkipFileLoading)) {
                CellSetup.Frames.Clear();
                CellSetup.Frames.Add(new Frame("<FRAME_WORLD>", "world", null, new Pose(0, 0, 0, 0, 0, 0), false));
                // ToDo: Add new frames, e.g.:
                // CellSetup.Frames.Add(new Frame("<FRAME_ROBOT_BASE>", "robot_base", CellSetup.GetFrame("world"), new Pose(...), true));
                // CellSetup.Frames.Add(new Frame("<FRAME_FLANGE>", "flange", CellSetup.GetFrame("robot_base"), new Pose(...), false));
                // CellSetup.Frames.Add(new Frame("<FRAME_TCP>", "tcp", CellSetup.GetFrame("flange"), new Pose(...), true));
                CellSetup.SaveFrames();
            }

            if (!CellSetup.LoadGoals(CellSetup.SkipFileLoading)) {
                CellSetup.Goals.Clear();
                // ToDo: Add new goals, e.g.:
                // CellSetup.Goals.Add(new JointsCellGoal("<GOAL_HOME>", "home", new Joints6R(...)));
                // CellSetup.Goals.Add(new CartesianCellGoal("<SOME_CARTESIAN_GOAL>", "some_cartesian_goal", CellSetup.GetFrame("world"), new Pose(...)));
                CellSetup.SaveGoals();
            }

            if (!CellSetup.LoadDynamics(CellSetup.SkipFileLoading)) {
                CellSetup.MovementDynamics.Clear();
                // ToDo: Add new movement dynamics, e.g.:
                // CellSetup.MovementDynamics.Add(new MovementDynamics("<DYNAMICS_STANDARD>", "standard", ...));
                // CellSetup.MovementDynamics.Add(new MovementDynamics("<DYNAMICS_FAST>", "fast", ...));
                // CellSetup.MovementDynamics.Add(new MovementDynamics("<DYNAMICS_SLOW>", "slow", ...));
                CellSetup.SaveDynamics();
            }

            CellSetup.CellTasks.Clear();
            CellSetup.CellTasks.Add(new CellTask("<TASK_EXAMPLE>", "example_task", ExampleTask));
            // ToDo: Add new cell tasks

            CellSetup.RobotControllers.Clear();
            // ToDo: Add robots to the setup and configure it, e.g.:
            // UniversalRobotsController robot = new UniversalRobotsController("<ROBOT_ROBOT>", "robot", CellSetup.GetFrame("world"), CellSetup.GetFrame("robot_base"), CellSetup.GetFrame("flange"), CellSetup.GetFrame("tcp"));
            // robot.MoveToDynamic = CellSetup.GetMovementDynamics("slow");
            // CellSetup.RobotControllers.Add(robot);
            // CellSetup.AddRunConditionSource(robot)
            // robot1.Connect("192.168.0.15");

            CellSetup.IOControllers.Clear();
            // ToDo: Add io controllers to the setup and configure it, e.g.:
            // CellSetup.IOControllers.Add(CellSetup.GetRobotController("robot").IOs);
            // IOManager robot_ios = CellSetup.GetRobotController("robot").IOs;
            // IOGroup robot_di_group = robot_ios.Database.GetIOGroup("DI");
            // robot_di_group.GetIO(0).ApplicationName.Key = "<MY_INPUT>";
            // IOGroup robot_do_group = robot_ios.Database.GetIOGroup("DO");
            // robot_do_group.GetIO(0).ApplicationName.Key = "<MY_OUTPUT>";
        }

        private void ExampleTask(CancellationToken cancel_token) {
            // ToDo: Define task, e.g.:
            // CellTask.Wait(2000, cancel_token);
            // Reminder: Don't forget to configure the tasks cancel token for devices, which might have to be interrupted during the task execution, like robots:
            // CellSetup.GetRobotController("robot").CancelToken = cancel_token;
        }
    }
}
