using System;
using System.Collections.Generic;
using System.Globalization;
using System.Text;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;

namespace penzvalto
{
            public partial class MainWindow : Window
    {
        private readonly Dictionary<string, double> rates = new()
        {
            { "EUR", 400.0 },
            { "USD", 370.0 },
            { "GBP", 450.0 }
        };

        public MainWindow()
        {
            InitializeComponent();
            valutaCombo.SelectedIndex = 0;
            kijelzo.Focus();
        }

        private void convertBtn_Click(object sender, RoutedEventArgs e)
        {
            ConvertSelectedCurrency();
        }

        private void convertAllBtn_Click(object sender, RoutedEventArgs e)
        {
            ConvertAllCurrencies();
        }

        private void clearBtn_Click(object sender, RoutedEventArgs e)
        {
            kijelzo.Text = "";
            resultBlock.Text = "";
            kijelzo.Focus();
        }

        private void ConvertSelectedCurrency()
        {
            if (!double.TryParse(kijelzo.Text.Replace(',', '.'), NumberStyles.Any, CultureInfo.InvariantCulture, out double amount))
            {
                MessageBox.Show("Adj meg számot!", "Hiba", MessageBoxButton.OK, MessageBoxImage.Warning);
                kijelzo.Focus();
                return;
            }

            bool reverse = reverseCheck.IsChecked == true;
            bool fee = feeCheck.IsChecked == true;

            string selectedCurrency = ((ComboBoxItem)valutaCombo.SelectedItem).Content.ToString();
            double rate = rates[selectedCurrency];
            double result;

            if (reverse)
            {
                result = amount * rate;
                if (fee) result *= 0.95;
                resultBlock.Text = $"{amount} {selectedCurrency} → {result:N2} Ft";
                historyList.Items.Add($"{amount} {selectedCurrency} → {result:N2} Ft");
            }
            else
            {
                result = amount / rate;
                if (fee) result *= 0.95;
                resultBlock.Text = $"{amount} Ft → {result:N2} {selectedCurrency}";
                historyList.Items.Add($"{amount} Ft → {result:N2} {selectedCurrency}");
            }
        }

        private void ConvertAllCurrencies()
        {
            if (!double.TryParse(kijelzo.Text.Replace(',', '.'), NumberStyles.Any, CultureInfo.InvariantCulture, out double amount))
            {
                MessageBox.Show("Adj meg számot!", "Hiba", MessageBoxButton.OK, MessageBoxImage.Warning);
                kijelzo.Focus();
                return;
            }

            bool reverse = reverseCheck.IsChecked == true;
            bool fee = feeCheck.IsChecked == true;

            var sb = new StringBuilder();
            if (reverse)
            {
                foreach (var kvp in rates)
                {
                    double result = amount * kvp.Value;
                    if (fee) result *= 0.95;
                    sb.AppendLine($"{amount} {kvp.Key} → {result:N2} Ft");
                    historyList.Items.Add($"{amount} {kvp.Key} → {result:N2} Ft");
                }
            }
            else
            {
                foreach (var kvp in rates)
                {
                    double result = amount / kvp.Value;
                    if (fee) result *= 0.95;
                    sb.AppendLine($"{amount} Ft → {result:N2} {kvp.Key}");
                    historyList.Items.Add($"{amount} Ft → {result:N2} {kvp.Key}");
                }
            }
            resultBlock.Text = sb.ToString().TrimEnd();
        }

        private void Window_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.Key == Key.Enter)
            {
                ConvertSelectedCurrency();
                e.Handled = true;
            }
            else if (e.Key == Key.Escape)
            {
                kijelzo.Text = "";
                resultBlock.Text = "";
                kijelzo.Focus();
                e.Handled = true;
            }
        }

        private void valutaCombo_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {

        }
    }
}