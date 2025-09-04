using System.Windows;
using System.Windows.Controls;

namespace HMIGuiLibrary.Windows {
    public partial class NumPadWindow : Window {

        public bool Applied { get; private set; } = false;
        public double ResultValue { get; private set; }

        public NumPadWindow(string display_name_translation_key, double default_value, string format_string, double? min, double? max, double? inc) {
            InitializeComponent();
            tbDisplayName.TranslationKey = display_name_translation_key;
            dudValue.Value = default_value;
            dudValue.Focus();
        }

        private void btnNumber_Click(object sender, RoutedEventArgs e) {
            if (sender is Button btn) {
                string number = btn.Content.ToString()!;

                if (dudValue.Text == "0") {
                    dudValue.Text = number;
                } else {
                    dudValue.Text += number;
                }
            }
        }

        private void btnDeleteDigit_Click(object sender, RoutedEventArgs e) {
            if (!string.IsNullOrEmpty(dudValue.Text)) {
                dudValue.Text = dudValue.Text.Substring(0, dudValue.Text.Length - 1);
                if (string.IsNullOrEmpty(dudValue.Text) || dudValue.Text == "-")
                    dudValue.Text = "0";
            }
        }

        private void btnComma_Click(object sender, RoutedEventArgs e) {
            if (!dudValue.Text.Contains(",")) {
                dudValue.Text += ",";
            }
        }

        private void btnPlusMinus_Click(object sender, RoutedEventArgs e) {
            if (double.TryParse(dudValue.Text, out double value)) {
                value *= -1;
                dudValue.Text = value.ToString();
            }
        }

        private void btnCancel_Click(object sender, RoutedEventArgs e) {
            Close();
        }

        private void btnApply_Click(object sender, RoutedEventArgs e) {
            if (double.TryParse(dudValue.Text, out double value)) {
                ResultValue = value;
                Applied = true;
            }

            Close();
        }
    }
}