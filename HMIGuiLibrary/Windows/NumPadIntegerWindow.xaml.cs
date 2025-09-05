using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;

namespace HMIGuiLibrary.Windows {
    public partial class NumPadIntegerWindow : Window {

        public bool Applied { get; private set; } = false;
        public int ResultValue { get; private set; }

        private int? Minimum = null;
        private int? Maximum = null;

        public NumPadIntegerWindow(string display_name_translation_key, int default_value, int? min, int? max) {
            InitializeComponent();
            tbDisplayName.TranslationKey = display_name_translation_key;

            tbValue.Text = default_value.ToString();
            Minimum = min;
            Maximum = max;

            tbMin.TranslationKey = "[$MIN]: " + (Minimum != null ? (Minimum == int.MinValue ? "-∞" : Minimum?.ToString()!) : "---");
            tbMax.TranslationKey = "[$MAX]: " + (Maximum != null ? (Maximum == int.MaxValue ? "∞" : Maximum?.ToString()!) : "---");

            tbValue.Focus();
            tbValue.Select(tbValue.Text.Length, 0);
        }

        private void btnNumber_Click(object sender, RoutedEventArgs e) {
            if (sender is Button btn) {
                string number = btn.Content.ToString()!;

                if (tbValue.Text == "0") {
                    tbValue.Text = number;
                } else {
                    tbValue.Text += number;
                }
            }
        }

        private void btnDeleteDigit_Click(object sender, RoutedEventArgs e) {
            if (!string.IsNullOrEmpty(tbValue.Text)) {
                string tmp = tbValue.Text.Substring(0, tbValue.Text.Length - 1);
                if (string.IsNullOrEmpty(tmp) || tmp == "-") {
                    tbValue.Text = "0";
                } else {
                    tbValue.Text = tmp;
                }
            }
        }

        private void btnPlusMinus_Click(object sender, RoutedEventArgs e) {
            if (int.TryParse(tbValue.Text, out int value)) {
                value *= -1;
                tbValue.Text = value.ToString();
            }
        }

        private void btnCancel_Click(object sender, RoutedEventArgs e) {
            Close();
        }

        private void btnApply_Click(object sender, RoutedEventArgs e) {
            if (int.TryParse(tbValue.Text, out int value)) {

                if (Minimum != null) {
                    value = Math.Max((int)Minimum, value);
                }

                if (Maximum != null) {
                    value = Math.Min((int)Maximum, value);
                }

                ResultValue = value;

                Applied = true;
            }

            Close();
        }

        private void tbValue_TextChanged(object sender, TextChangedEventArgs e) {
            if (!int.TryParse(tbValue.Text, out int parsed_value)) {
                Dispatcher.BeginInvoke(new Action(() => tbValue.Undo()));
            }

            if ((Minimum != null && parsed_value < Minimum) || (Maximum != null && parsed_value > Maximum)) {
                tbValue.Background = new SolidColorBrush((Color)ColorConverter.ConvertFromString("#FFAFAF"));
            } else {
                tbValue.Background = Brushes.White;
            }
        }
    }
}