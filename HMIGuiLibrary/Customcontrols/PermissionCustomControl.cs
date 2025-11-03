using HMIUtilLibrary.Datatypes.Enums;
using System.Windows;
using System.Windows.Media;

namespace HMIGuiLibrary.Customcontrols {
    public class PermissionCustomControl : ThemedCheckBox {

        public bool OriginalValue {
            get { return (bool)GetValue(OriginalValueProperty); }
            set {
                SetValue(OriginalValueProperty, value);
                SetValue(UnsavedStateProperty, OriginalValue != IsChecked);
            }
        }

        public bool UnsavedState {
            get { return (bool)GetValue(UnsavedStateProperty); }
            set { SetValue(UnsavedStateProperty, value); }
        }

        public EPermission Permission {
            get { return (EPermission)GetValue(PermissionProperty); }
            set { SetValue(PermissionProperty, value); }
        }

        public string RoleId {
            get { return (string)GetValue(RoleIdProperty); }
            set { SetValue(RoleIdProperty, value); }
        }

        public Brush PendingBackground {
            get { return (Brush)GetValue(PendingBackgroundProperty); }
            set { SetValue(PendingBackgroundProperty, value); }
        }

        static PermissionCustomControl() {
            DefaultStyleKeyProperty.OverrideMetadata(typeof(PermissionCustomControl), new FrameworkPropertyMetadata(typeof(PermissionCustomControl)));
            IsCheckedProperty.OverrideMetadata(typeof(PermissionCustomControl), new FrameworkPropertyMetadata(IsCheckedChanged));
        }

        private static void IsCheckedChanged(DependencyObject d, DependencyPropertyChangedEventArgs e) {
            if (d is PermissionCustomControl pcc) pcc.SetValue(UnsavedStateProperty, pcc.OriginalValue != pcc.IsChecked);
        }

        public static readonly DependencyProperty OriginalValueProperty = DependencyProperty.Register("OriginalValue", typeof(bool), typeof(PermissionCustomControl), new PropertyMetadata(false));
        public static readonly DependencyProperty UnsavedStateProperty = DependencyProperty.Register("UnsavedState", typeof(bool), typeof(PermissionCustomControl), new PropertyMetadata(false));
        public static readonly DependencyProperty PermissionProperty = DependencyProperty.Register("Permission", typeof(EPermission), typeof(PermissionCustomControl), new PropertyMetadata());
        public static readonly DependencyProperty RoleIdProperty = DependencyProperty.Register("RoleId", typeof(string), typeof(PermissionCustomControl), new PropertyMetadata(""));

        public static readonly DependencyProperty PendingBackgroundProperty = DependencyProperty.Register("PendingBackground", typeof(Brush), typeof(PermissionCustomControl), new PropertyMetadata());
    }
}
