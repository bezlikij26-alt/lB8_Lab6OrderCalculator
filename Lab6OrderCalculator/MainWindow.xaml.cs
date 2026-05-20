using System.Globalization;
using System.Windows;
using System.Windows.Controls;

namespace Lab6OrderCalculator
{
    public partial class MainWindow : Window
    {
        public MainWindow()
        {
            InitializeComponent();
        }

        private void Calculate_Click(object sender, RoutedEventArgs e)
        {
            TxtError.Visibility = Visibility.Collapsed;
            TxtError.Text = string.Empty;
            TxtAfter.Text = string.Empty;
            TxtDelivery.Text = string.Empty;
            TxtTotal.Text = string.Empty;

            if (!OrderCalculator.TryParseSubtotal(TxtSubtotal.Text, out decimal subtotal, out string errS))
            {
                ShowError(errS);
                return;
            }

            if (!OrderCalculator.TryParseItemCount(TxtItemCount.Text, out int itemCount, out string errN))
            {
                ShowError(errN);
                return;
            }

            string promo = TxtPromo.Text ?? string.Empty;
            bool vip = ChkVip.IsChecked == true;
            bool express = ChkExpress.IsChecked == true;

            string calcError = OrderCalculator.TryCalculate(
                subtotal, itemCount, promo, vip, express,
                out OrderCalculator.SuccessResult ok);

            if (calcError != null)
            {
                ShowError(calcError);
                return;
            }

            string fmt = "0.00";
            TxtAfter.Text = "После скидок: " + ok.AfterDiscounts.ToString(fmt, CultureInfo.InvariantCulture);
            TxtDelivery.Text = "Доставка: " + ok.DeliveryFee.ToString(fmt, CultureInfo.InvariantCulture);
            TxtTotal.Text = "Итого к оплате: " + ok.Total.ToString(fmt, CultureInfo.InvariantCulture);
        }

        private void ShowError(string message)
        {
            TxtError.Text = message;
            TxtError.Visibility = Visibility.Visible;
        }
    }
}