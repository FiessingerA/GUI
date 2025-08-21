using HMIGuiLibrary.Elements;
using HMIUtilLibrary.Application;
using HMIUtilLibrary.Datatypes.Basic;
using HMIUtilLibrary.Datatypes.Cell;
using HMIUtilLibrary.Datatypes.Enums;
using System.Windows.Controls;

namespace HMIGuiLibrary.Usercontrols.Subpanels {

    public partial class ConfigDataUC : UserControl {

        public ConfigDataUC() {
            InitializeComponent();

            CellSetup.LicenceCheckLazy(false);

            Load();
            SetFrom(null);
        }

        public void Load() {
            WindowStateWatcher window_watcher = new WindowStateWatcher(this);
            window_watcher.LinkListToCollection(cbShoulder, JointConfigState.ShoulderConfigs.Values, false);
            window_watcher.LinkListToCollection(cbEllbow, JointConfigState.EllbowConfigs.Values, false);
            window_watcher.LinkListToCollection(cbWrist, JointConfigState.WristConfigs.Values, false);
        }

        public void SetFrom(Config? c) {
            if (c != null) {
                cbShoulder.SelectedValue = JointConfigState.ShoulderConfigs[c.ShoulderLeftyRighty];
                cbEllbow.SelectedValue = JointConfigState.EllbowConfigs[c.EllbowUpDown];
                cbWrist.SelectedValue = JointConfigState.WristConfigs[c.WristFlipNoFlip];
            } else {
                cbShoulder.SelectedValue = JointConfigState.ShoulderConfigs[EConfigState.Keep];
                cbEllbow.SelectedValue = JointConfigState.EllbowConfigs[EConfigState.Keep];
                cbWrist.SelectedValue = JointConfigState.WristConfigs[EConfigState.Keep];
            }
        }

        public void SetEditable(bool editable) {
            cbShoulder.IsEnabled = editable;
            cbEllbow.IsEnabled = editable;
            cbWrist.IsEnabled = editable;
        }

        public void SetTo(Config? c) {
            if (c != null) {
                if (cbShoulder.SelectedValue is JointConfigState jcs_shoulder) {
                    c.ShoulderLeftyRighty = jcs_shoulder.ConfigState;
                }

                if (cbEllbow.SelectedValue is JointConfigState jcs_ellbow) {
                    c.EllbowUpDown = jcs_ellbow.ConfigState;
                }

                if (cbWrist.SelectedValue is JointConfigState jcs_wrist) {
                    c.WristFlipNoFlip = jcs_wrist.ConfigState;
                }
            }
        }
    }
}
