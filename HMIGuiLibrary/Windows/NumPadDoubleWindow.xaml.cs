using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;

namespace HMIGuiLibrary.Windows {
    public partial class NumPadDoubleWindow : Window {

        public bool Applied { get; private set; } = false;
        public double ResultValue { get; private set; }

        private string FormatString;
        private double? Minimum = null;
        private double? Maximum = null;

        public NumPadDoubleWindow(string display_name_translation_key, double default_value, string format_string, double? min, double? max) {
            InitializeComponent();
            tbDisplayName.TranslationKey = display_name_translation_key;

            FormatString = format_string;

            if (FormatString.StartsWith('F')) {
                tbValue.Text = default_value.ToString();
                Minimum = min;
                Maximum = max;
            } else if (FormatString.StartsWith('P')) {
                tbValue.Text = (default_value * 100.0).ToString();
                Minimum = min != null ? min * 100 : null;
                Maximum = max != null ? max * 100 : null;
            } else {
                throw new NotImplementedException("FormatString " + FormatString + " is not implemented.");
            }

            tbMin.TranslationKey = "[$MIN]: " + (Minimum != null ? Minimum?.ToString()! : "---");
            tbMax.TranslationKey = "[$MAX]: " + (Maximum != null ? Maximum?.ToString()! : "---");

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

        private void btnComma_Click(object sender, RoutedEventArgs e) {
            if (!tbValue.Text.Contains(",")) {
                tbValue.Text += ",";
            }
        }

        private void btnPlusMinus_Click(object sender, RoutedEventArgs e) {
            if (double.TryParse(tbValue.Text, out double value)) {
                value *= -1;
                tbValue.Text = value.ToString();
            }
        }

        private void btnCancel_Click(object sender, RoutedEventArgs e) {
            Close();
        }

        private void btnApply_Click(object sender, RoutedEventArgs e) {
            if (double.TryParse(tbValue.Text, out double value)) {

                if (Minimum != null) {
                    value = Math.Max((double)Minimum, value);
                }

                if (Maximum != null) {
                    value = Math.Min((double)Maximum, value);
                }

                if (FormatString.StartsWith('F')) {
                    ResultValue = value;
                } else if (FormatString.StartsWith('P')) {
                    ResultValue = value / 100.0;
                } else {
                    throw new NotImplementedException("FormatString " + FormatString + " is not implemented.");
                }

                Applied = true;
            }

            Close();
        }

        private void tbValue_TextChanged(object sender, TextChangedEventArgs e) {
            if (!double.TryParse(tbValue.Text, out double parsed_value)) {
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