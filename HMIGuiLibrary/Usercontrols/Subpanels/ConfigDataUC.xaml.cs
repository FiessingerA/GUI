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
            str_to_enum.Clear();
            shoulder_enum_to_str.Clear();
            ellbow_enum_to_str.Clear();
            wrist_enum_to_str.Clear();

            cbShoulder.Items.Clear();
            cbEllbow.Items.Clear();
            cbWrist.Items.Clear();

            AddKey(cbShoulder, EConfigState.Keep, Translate.ApplyCore("CONFIG_KEEP_CURRENT"), shoulder_enum_to_str);
            AddKey(cbShoulder, EConfigState.First, Translate.ApplyCore("CONFIG_LEFTY"), shoulder_enum_to_str);
            AddKey(cbShoulder, EConfigState.Second, Translate.ApplyCore("CONFIG_RIGHTY"), shoulder_enum_to_str);
            AddKey(cbShoulder, EConfigState.Both, Translate.ApplyCore("CONFIG_BOTH"), shoulder_enum_to_str);

            AddKey(cbEllbow, EConfigState.Keep, Translate.ApplyCore("CONFIG_KEEP_CURRENT"), ellbow_enum_to_str);
            AddKey(cbEllbow, EConfigState.First, Translate.ApplyCore("CONFIG_UP"), ellbow_enum_to_str);
            AddKey(cbEllbow, EConfigState.Second, Translate.ApplyCore("CONFIG_DOWN"), ellbow_enum_to_str);
            AddKey(cbEllbow, EConfigState.Both, Translate.ApplyCore("CONFIG_BOTH"), ellbow_enum_to_str);

            AddKey(cbWrist, EConfigState.Keep, Translate.ApplyCore("CONFIG_KEEP_CURRENT"), wrist_enum_to_str);
            AddKey(cbWrist, EConfigState.First, Translate.ApplyCore("CONFIG_FLIP"), wrist_enum_to_str);
            AddKey(cbWrist, EConfigState.Second, Translate.ApplyCore("CONFIG_NO_FLIP"), wrist_enum_to_str);
            AddKey(cbWrist, EConfigState.Both, Translate.ApplyCore("CONFIG_BOTH"), wrist_enum_to_str);

            lblShoulder.Content = Translate.ApplyCore("CONFIG_TYPE_SHOULDER") + ":";
            lblEllbow.Content = Translate.ApplyCore("CONFIG_TYPE_ELLBOW") + ":";
            lblWrist.Content = Translate.ApplyCore("CONFIG_TYPE_WRIST") + ":";
        }

        private void OnLoaded(object sender, RoutedEventArgs e) {
            if (Window.GetWindow(this) != null) Window.GetWindow(this).Closing += OnClosing;
        }

        private void AddKey(ComboBox combo, EConfigState key, string value, IDictionary<EConfigState, string> map) {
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
