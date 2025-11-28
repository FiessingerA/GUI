using HMIUtilLibrary.Application;
using HMIUtilLibrary.Datatypes.Cell;
using System.ComponentModel;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Threading;

namespace HMIGuiLibrary.Elements {

    public delegate void EmptyCallback();
    public delegate void UserRoleChangedChallback(UserRoleChangedEventArgs e);
    public delegate void TaskStartingCallback(CellTaskStartingEventArgs e);
    public delegate void TaskEndedCallback(CellTaskEndedEventArgs e);
    public delegate void RunConditionObserverStateChangedCallback(RunConditionObserverStateChangedEventArgs e);
    public delegate void GridStructureModifiedCallback(GridStructureModifiedEventArgs e);
    public delegate void NotificationLevelChangedCallback(NotificationLevelChangedEventArgs e);

    public class WindowStateWatcher : IDisposable {

        private Window? parent_window;
        private UserControl? user_control;

        private IList<ItemsControl> ui_list_elements = new List<ItemsControl>();

        private EmptyCallback? window_closing_callback;
        private EmptyCallback? window_closed_callback;
        private UserRoleChangedChallback? userrole_changed_callback;
        private EmptyCallback? language_changed_callback;
        private TaskStartingCallback? task_starting_callback_with_params;
        private EmptyCallback? task_starting_callback_without_params;
        private TaskEndedCallback? task_ended_callback_with_params;
        private EmptyCallback? task_ended_callback_without_params;
        private IDictionary<RunConditionObserver, List<RunConditionObserverStateChangedCallback>> run_condition_observers_with_params = new Dictionary<RunConditionObserver, List<RunConditionObserverStateChangedCallback>>();
        private IDictionary<RunConditionObserver, List<EmptyCallback>> run_condition_observers_without_params = new Dictionary<RunConditionObserver, List<EmptyCallback>>();
        private GridStructureModifiedCallback? grid_structure_modified_callback;
        private NotificationLevelChangedCallback? notfication_level_changed_callback;

        public WindowStateWatcher(UserControl user_control_) {
            user_control = user_control_;
            user_control.Loaded += UserControl_OnLoaded;
        }

        public WindowStateWatcher(Window window_) {
            parent_window = window_;
            parent_window.Closed += Window_OnClosed;
        }

        public void LinkListToCollection<T>(ItemsControl list_element, ICollection<T> collection, bool evaluate_licence_for_linking) {
            if (!evaluate_licence_for_linking || CellSetup.LicenceCheckLazy(false)) list_element.ItemsSource = collection;
            RegisterListForShutdownClearing(list_element);
        }

        public void RegisterListForShutdownClearing(ItemsControl list_element) {
            if (!ui_list_elements.Contains(list_element)) ui_list_elements.Add(list_element);
        }

        public void SubscribeToWindowClosingEvent(EmptyCallback window_closing_callback_) {
            window_closing_callback = window_closing_callback_;
            if (parent_window != null) parent_window.Closing += Window_OnClosing;
        }

        public void SubscribeToWindowClosedEvent(EmptyCallback window_closed_callback_) {
            window_closed_callback = window_closed_callback_;
            if (parent_window != null) parent_window.Closed += Window_OnClosed;
        }

        public void SubscribeToCellUserRoleChangedEvent(UserRoleChangedChallback userrole_changed_callback_) {
            userrole_changed_callback = userrole_changed_callback_;
            CellSetup.UserRoleChangedEvent += CellSetup_UserRoleChangedEvent;
            userrole_changed_callback.Invoke(new UserRoleChangedEventArgs(CellSetup.CurrentUserRole));
        }

        public void SubscribeToCellLanguageChangedEvent(EmptyCallback language_changed_callback_) {
            language_changed_callback = language_changed_callback_;
            CellSetup.LanguageChangedEvent += CellSetup_LanguageChangedEvent;
            language_changed_callback.Invoke();
        }

        public void SubscribeToCellTaskStartingEvent(TaskStartingCallback task_starting_callback_) {
            task_starting_callback_with_params = task_starting_callback_;
            CellSetup.CellTaskStartingEvent += CellSetup_CellTaskStartingEvent;
        }

        public void SubscribeToCellTaskStartingEvent(EmptyCallback task_starting_callback_) {
            task_starting_callback_without_params = task_starting_callback_;
            CellSetup.CellTaskStartingEvent += CellSetup_CellTaskStartingEvent;
        }

        public void SubscribeToCellTaskEndedEvent(TaskEndedCallback task_ended_callback_) {
            task_ended_callback_with_params = task_ended_callback_;
            CellSetup.CellTaskEndedEvent += CellSetup_CellTaskEndedEvent;
        }

        public void SubscribeToCellTaskEndedEvent(EmptyCallback task_ended_callback_) {
            task_ended_callback_without_params = task_ended_callback_;
            CellSetup.CellTaskEndedEvent += CellSetup_CellTaskEndedEvent;
        }

        public void SubscribeToRunConditionObserverStateChangedEvent(RunConditionObserver? observer, RunConditionObserverStateChangedCallback run_condition_changed_callback) {
            if (observer != null) {
                observer.StateChanged += RunConditionObserver_StateChanged;
                if (run_condition_observers_with_params.ContainsKey(observer)) {
                    run_condition_observers_with_params[observer].Add(run_condition_changed_callback);
                } else {
                    List <RunConditionObserverStateChangedCallback> list = new List<RunConditionObserverStateChangedCallback>();
                    list.Add(run_condition_changed_callback);
                    run_condition_observers_with_params.Add(observer, list);
                }
            }
        }

        public void SubscribeToRunConditionObserverStateChangedEvent(RunConditionObserver? observer, EmptyCallback run_condition_changed_callback) {
            if (observer != null) {
                observer.StateChanged += RunConditionObserver_StateChanged;
                if (run_condition_observers_without_params.ContainsKey(observer)) {
                    run_condition_observers_without_params[observer].Add(run_condition_changed_callback);
                } else {
                    List<EmptyCallback> list = new List<EmptyCallback>();
                    list.Add(run_condition_changed_callback);
                    run_condition_observers_without_params.Add(observer, list);
                }
            }
        }

        public void UnsubscribeFromRunConditionObserverStateChangedEvent(RunConditionObserver? observer) {
            if (observer != null) {
                observer.StateChanged -= RunConditionObserver_StateChanged;
                if (run_condition_observers_with_params.ContainsKey(observer)) run_condition_observers_with_params.Remove(observer);
                if (run_condition_observers_without_params.ContainsKey(observer)) run_condition_observers_without_params.Remove(observer);
            }
        }

        public void SubscribeToCellGridStructureModifiedEvent(GridStructureModifiedCallback grid_structure_modified_callback_) {
            grid_structure_modified_callback = grid_structure_modified_callback_;
            CellSetup.CellGridStructureModified += CellSetup_CellGridStructureModified;
        }

        public void SubscribeToCellNotificationLevelChangedEvent(NotificationLevelChangedCallback notfication_level_changed_callback_) {
            notfication_level_changed_callback = notfication_level_changed_callback_;
            CellSetup.NotificationLevelChangedEvent += CellSetup_NotificationLevelChangedEvent;
        }

        private void UserControl_OnLoaded(object sender, RoutedEventArgs e) {
            if (Window.GetWindow(user_control) != null) {
                parent_window = Window.GetWindow(user_control);
                parent_window.Closed += Window_OnClosed;
            }
        }

        private void Window_OnClosing(object? sender, CancelEventArgs e) {
            window_closing_callback?.Invoke();
        }

        private void Window_OnClosed(object? sender, EventArgs e) {
            Dispose();
        }

        private void CellSetup_UserRoleChangedEvent(object? sender, UserRoleChangedEventArgs e) {
            userrole_changed_callback?.Invoke(e);
        }

        private void CellSetup_LanguageChangedEvent(object? sender, EventArgs e) {
            language_changed_callback?.Invoke();
        }

        private void CellSetup_CellTaskStartingEvent(object? sender, CellTaskStartingEventArgs e) {
            task_starting_callback_with_params?.Invoke(e);
            task_starting_callback_without_params?.Invoke();
        }

        private void CellSetup_CellTaskEndedEvent(object? sender, CellTaskEndedEventArgs e) {
            task_ended_callback_with_params?.Invoke(e);
            task_ended_callback_without_params?.Invoke();
        }

        private void RunConditionObserver_StateChanged(object? sender, RunConditionObserverStateChangedEventArgs e) {
            Application.Current.Dispatcher.InvokeAsync(new Action(() => {
                foreach (RunConditionObserver obs in run_condition_observers_with_params.Keys) {
                    foreach (RunConditionObserverStateChangedCallback callback in run_condition_observers_with_params[obs]) {
                        callback.Invoke(e);
                    }
                }

                foreach (RunConditionObserver obs in run_condition_observers_without_params.Keys) {
                    foreach (EmptyCallback callback in run_condition_observers_without_params[obs]) {
                        callback.Invoke();
                    }
                }
            }), DispatcherPriority.Normal);
        }

        private void CellSetup_CellGridStructureModified(object? sender, GridStructureModifiedEventArgs e) {
            grid_structure_modified_callback?.Invoke(e);
        }

        private void CellSetup_NotificationLevelChangedEvent(object? sender, NotificationLevelChangedEventArgs e) {
            notfication_level_changed_callback?.Invoke(e);
        }

        public void Dispose() {
            foreach (ItemsControl items_control in ui_list_elements) {
                items_control.ItemsSource = null;
            }

            ui_list_elements.Clear();

            CellSetup.UserRoleChangedEvent -= CellSetup_UserRoleChangedEvent;
            userrole_changed_callback = null;

            CellSetup.LanguageChangedEvent -= CellSetup_LanguageChangedEvent;
            language_changed_callback = null;

            CellSetup.CellTaskStartingEvent -= CellSetup_CellTaskStartingEvent;
            task_starting_callback_with_params = null;
            task_starting_callback_without_params = null;

            CellSetup.CellTaskEndedEvent -= CellSetup_CellTaskEndedEvent;
            task_ended_callback_with_params = null;
            task_ended_callback_without_params = null;

            foreach (RunConditionObserver obs in run_condition_observers_with_params.Keys) {
                obs.StateChanged -= RunConditionObserver_StateChanged;
                if(run_condition_observers_with_params.ContainsKey(obs)) run_condition_observers_with_params[obs].Clear();
            }

            foreach (RunConditionObserver obs in run_condition_observers_without_params.Keys) {
                obs.StateChanged -= RunConditionObserver_StateChanged;
                if (run_condition_observers_without_params.ContainsKey(obs)) run_condition_observers_without_params[obs].Clear();
            }

            run_condition_observers_with_params.Clear();
            run_condition_observers_without_params.Clear();

            CellSetup.CellGridStructureModified -= CellSetup_CellGridStructureModified;
            grid_structure_modified_callback = null;

            CellSetup.NotificationLevelChangedEvent -= CellSetup_NotificationLevelChangedEvent;
            notfication_level_changed_callback = null;

            window_closed_callback?.Invoke();

            window_closing_callback = null;
            window_closed_callback = null;

            if (user_control != null) user_control.Loaded -= UserControl_OnLoaded;
            user_control = null;

            if (parent_window != null) parent_window.Closing -= Window_OnClosing;
            if (parent_window != null) parent_window.Closed -= Window_OnClosed;
            parent_window = null;
        }
    }
}
