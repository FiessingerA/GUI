using HMIUtilLibrary.Application;
using HMIUtilLibrary.Datatypes.Basic;
using HMIUtilLibrary.Datatypes.Enums;
using System.ComponentModel;
using System.Windows;
using System.Windows.Controls;
using Translate = HMIUtilLibrary.Application.CellTranslation;

namespace HMIGuiLibrary.Usercontrols.Subpanels {

    public partial class ConfigDataUC : UserControl {

        private IDictionary<string, EConfigState> str_to_enum = new Dictionary<string, EConfigState>();
        private IDictionary<EConfigState, string> shoulder_enum_to_str = new Dictionary<EConfigState, string>();
        private IDictionary<EConfigState, string> ellbow_enum_to_str = new Dictionary<EConfigState, string>();
        private IDictionary<EConfigState, string> wrist_enum_to_str = new Dictionary<EConfigState, string>();

        public ConfigDataUC() {
            InitializeComponent();

            CellSetup.LicenceCheckLazy(false);

            CellSetup.LanguageChangedEvent += LoadTranslation;

            LoadTranslation(null, EventArgs.Empty);
            SetFrom(null);
        }

        private void LoadTranslation(object? sender, EventArgs e) {
            int selected_index_shoulder = cbShoulder.SelectedIndex;
            int selected_index_ellbow = cbEllbow.SelectedIndex;
            int selected_index_wrist = cbWrist.SelectedIndex;

            str_to_enum.Clear();
            shoulder_enum_to_str.Clear();
            ellbow_enum_to_str.Clear();
            wrist_enum_to_str.Clear();

            cbShoulder.Items.Clear();
            cbEllbow.Items.Clear();
            cbWrist.Items.Clear();

            AddKey(cbShoulder, EConfigState.Keep, 0, shoulder_enum_to_str);
            AddKey(cbShoulder, EConfigState.First, 0, shoulder_enum_to_str);
            AddKey(cbShoulder, EConfigState.Second, 0, shoulder_enum_to_str);
            AddKey(cbShoulder, EConfigState.Both, 0, shoulder_enum_to_str);

            AddKey(cbEllbow, EConfigState.Keep, 1, ellbow_enum_to_str);
            AddKey(cbEllbow, EConfigState.First, 1, ellbow_enum_to_str);
            AddKey(cbEllbow, EConfigState.Second, 1, ellbow_enum_to_str);
            AddKey(cbEllbow, EConfigState.Both, 1, ellbow_enum_to_str);

            AddKey(cbWrist, EConfigState.Keep, 2, wrist_enum_to_str);
            AddKey(cbWrist, EConfigState.First, 2, wrist_enum_to_str);
            AddKey(cbWrist, EConfigState.Second, 2, wrist_enum_to_str);
            AddKey(cbWrist, EConfigState.Both, 2, wrist_enum_to_str);

            cbShoulder.SelectedIndex = selected_index_shoulder;
            cbEllbow.SelectedIndex = selected_index_ellbow;
            cbWrist.SelectedIndex = selected_index_wrist;
        }

        private void OnLoaded(object sender, RoutedEventArgs e) {
            if (Window.GetWindow(this) != null) Window.GetWindow(this).Closing += OnClosing;
        }

        private void AddKey(ComboBox combo, EConfigState key, int axis, IDictionary<EConfigState, string> map) {
            string value = Translate.Instance.Apply(key.GetTranslationKey(axis));
            combo.Items.Add(value);
            map.Add(key, value);

            if (!str_to_enum.ContainsKey(value)) {
                str_to_enum.Add(value, key);
            }
        }

        public void SetFrom(Config? c) {
            if (c != null) {
                cbShoulder.SelectedValue = shoulder_enum_to_str[c.ShoulderLeftyRighty];
                cbEllbow.SelectedValue = ellbow_enum_to_str[c.EllbowUpDown];
                cbWrist.SelectedValue = wrist_enum_to_str[c.WristFlipNoFlip];
            } else {
                cbShoulder.SelectedValue = shoulder_enum_to_str[EConfigState.Keep];
                cbEllbow.SelectedValue = ellbow_enum_to_str[EConfigState.Keep];
                cbWrist.SelectedValue = wrist_enum_to_str[EConfigState.Keep];
            }
        }

        public void SetEditable(bool editable) {
            cbShoulder.IsEnabled = editable;
            cbEllbow.IsEnabled = editable;
            cbWrist.IsEnabled = editable;
        }

        public void SetTo(Config? c) {
            if (c != null) {
                if (cbShoulder.SelectedValue != null && cbShoulder.SelectedValue is string) {
                    c.ShoulderLeftyRighty = str_to_enum[(string)cbShoulder.SelectedValue];
                }

                if (cbEllbow.SelectedValue != null && cbEllbow.SelectedValue is string) {
                    c.EllbowUpDown = str_to_enum[(string)cbEllbow.SelectedValue];
                }

                if (cbWrist.SelectedValue != null && cbWrist.SelectedValue is string) {
                    c.WristFlipNoFlip = str_to_enum[(string)cbWrist.SelectedValue];
                }
            }
        }

        private void OnClosing(object? sender, CancelEventArgs e) {
            CellSetup.LanguageChangedEvent -= LoadTranslation;
        }
    }
}
