using HMIUtilLibrary.Application;
using HMIUtilLibrary.Datatypes.Basic;
using System.ComponentModel;
using System.Windows;
using System.Windows.Controls;
using Translate = HMIUtilLibrary.Application.CellTranslation;

namespace HMIGuiLibrary.Usercontrols.Subelements {

    public partial class ConfigDataUC : UserControl {

        private IDictionary<string, ConfigState> str_to_enum = new Dictionary<string, ConfigState>();
        private IDictionary<ConfigState, string> shoulder_enum_to_str = new Dictionary<ConfigState, string>();
        private IDictionary<ConfigState, string> ellbow_enum_to_str = new Dictionary<ConfigState, string>();
        private IDictionary<ConfigState, string> wrist_enum_to_str = new Dictionary<ConfigState, string>();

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

            AddKey(cbShoulder, ConfigState.Keep, Translate.ApplyCore("CONFIG_KEEP_CURRENT"), shoulder_enum_to_str);
            AddKey(cbShoulder, ConfigState.First, Translate.ApplyCore("CONFIG_LEFTY"), shoulder_enum_to_str);
            AddKey(cbShoulder, ConfigState.Second, Translate.ApplyCore("CONFIG_RIGHTY"), shoulder_enum_to_str);
            AddKey(cbShoulder, ConfigState.Both, Translate.ApplyCore("CONFIG_BOTH"), shoulder_enum_to_str);

            AddKey(cbEllbow, ConfigState.Keep, Translate.ApplyCore("CONFIG_KEEP_CURRENT"), ellbow_enum_to_str);
            AddKey(cbEllbow, ConfigState.First, Translate.ApplyCore("CONFIG_UP"), ellbow_enum_to_str);
            AddKey(cbEllbow, ConfigState.Second, Translate.ApplyCore("CONFIG_DOWN"), ellbow_enum_to_str);
            AddKey(cbEllbow, ConfigState.Both, Translate.ApplyCore("CONFIG_BOTH"), ellbow_enum_to_str);

            AddKey(cbWrist, ConfigState.Keep, Translate.ApplyCore("CONFIG_KEEP_CURRENT"), wrist_enum_to_str);
            AddKey(cbWrist, ConfigState.First, Translate.ApplyCore("CONFIG_FLIP"), wrist_enum_to_str);
            AddKey(cbWrist, ConfigState.Second, Translate.ApplyCore("CONFIG_NO_FLIP"), wrist_enum_to_str);
            AddKey(cbWrist, ConfigState.Both, Translate.ApplyCore("CONFIG_BOTH"), wrist_enum_to_str);

            lblShoulder.Content = Translate.ApplyCore("CONFIG_TYPE_SHOULDER") + ":";
            lblEllbow.Content = Translate.ApplyCore("CONFIG_TYPE_ELLBOW") + ":";
            lblWrist.Content = Translate.ApplyCore("CONFIG_TYPE_WRIST") + ":";
        }

        private void OnLoaded(object sender, RoutedEventArgs e) {
            if (Window.GetWindow(this) != null) Window.GetWindow(this).Closing += OnClosing;
        }

        private void AddKey(ComboBox combo, ConfigState key, string value, IDictionary<ConfigState, string> map) {
            combo.Items.Add(value);
            map.Add(key, value);

            if (!str_to_enum.ContainsKey(value)) {
                str_to_enum.Add(value, key);
            }
        }

        public void SetFrom(Config? c) {
            if (c != null) {
                cbShoulder.SelectedValue = shoulder_enum_to_str[c.Shoulder_Lefty_Righty];
                cbEllbow.SelectedValue = ellbow_enum_to_str[c.Ellbow_Up_Down];
                cbWrist.SelectedValue = wrist_enum_to_str[c.Wrist_Flip_NoFlip];
            } else {
                cbShoulder.SelectedValue = shoulder_enum_to_str[ConfigState.Keep];
                cbEllbow.SelectedValue = ellbow_enum_to_str[ConfigState.Keep];
                cbWrist.SelectedValue = wrist_enum_to_str[ConfigState.Keep];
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
                    c.Shoulder_Lefty_Righty = str_to_enum[(string)cbShoulder.SelectedValue];
                }

                if (cbEllbow.SelectedValue != null && cbEllbow.SelectedValue is string) {
                    c.Ellbow_Up_Down = str_to_enum[(string)cbEllbow.SelectedValue];
                }

                if (cbWrist.SelectedValue != null && cbWrist.SelectedValue is string) {
                    c.Wrist_Flip_NoFlip = str_to_enum[(string)cbWrist.SelectedValue];
                }
            }
        }

        private void OnClosing(object? sender, CancelEventArgs e) {
            CellSetup.LanguageChangedEvent -= LoadTranslation;
        }
    }
}
