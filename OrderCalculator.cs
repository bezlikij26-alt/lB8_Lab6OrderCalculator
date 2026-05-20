using System;
using System.Globalization;

namespace Lab6OrderCalculator
{
    /// <summary>
    /// Расчёт по спецификации лаб. 6 (REQ-01…REQ-08) и приложению А.
    /// </summary>
    public static class OrderCalculator
    {
        public sealed class SuccessResult
        {
            public decimal AfterDiscounts { get; }
            public decimal DeliveryFee { get; }
            public decimal Total { get; }

            public SuccessResult(decimal afterDiscounts, decimal deliveryFee, decimal total)
            {
                AfterDiscounts = afterDiscounts;
                DeliveryFee = deliveryFee;
                Total = total;
            }
        }

        public static bool TryParseSubtotal(string text, out decimal value, out string error)
        {
            error = null;
            value = 0;
            if (string.IsNullOrWhiteSpace(text))
            {
                error = "Введите сумму позиций.";
                return false;
            }
            text = text.Trim().Replace(',', '.');
            if (!decimal.TryParse(text, NumberStyles.Number, CultureInfo.InvariantCulture, out value))
            {
                error = "Сумма позиций должна быть числом.";
                return false;
            }
            return true;
        }

        public static bool TryParseItemCount(string text, out int value, out string error)
        {
            error = null;
            value = 0;
            if (string.IsNullOrWhiteSpace(text))
            {
                error = "Введите число позиций.";
                return false;
            }
            if (!int.TryParse(text.Trim(), NumberStyles.Integer, CultureInfo.InvariantCulture, out value))
            {
                error = "Число позиций должно быть целым.";
                return false;
            }
            return true;
        }

        /// <summary>
        /// Возвращает ошибку валидации или успешный расчёт.
        /// </summary>
        public static string TryCalculate(
            decimal subtotal,
            int itemCount,
            string promoRaw,
            bool isVip,
            bool isExpress,
            out SuccessResult result)
        {
            result = null;

            if (subtotal < 0)
                return "Сумма позиций не может быть отрицательной.";

            if (itemCount < 0)
                return "Число позиций не может быть отрицательным.";

            if (subtotal > 0 && itemCount < 1)
                return "При ненулевой сумме позиций количество позиций должно быть не меньше 1.";

            string normalizedPromo = (promoRaw ?? string.Empty).Trim();
            string promoUpper = normalizedPromo.ToUpperInvariant();

            decimal s = subtotal;
            decimal a = s;

            // Шаг 3: промокод (не более одного; приоритет по совпадению после trim и без регистра)
            if (promoUpper == "SALE10")
            {
                decimal d = s * 0.10m;
                if (d > 500m)
                    d = 500m;
                a = s - d;
            }
            else if (promoUpper == "FIX500")
            {
                a = s - 500m;
                if (a < 0m)
                    a = 0m;
            }
            else if (!string.IsNullOrEmpty(normalizedPromo))
            {
                a = s;
            }

            // Шаг 4: VIP −5% от исходной суммы позиций S
            if (isVip)
            {
                a = a - (s * 0.05m);
                if (a < 0m)
                    a = 0m;
            }

            // Шаг 5: доставка
            decimal f;
            if (s >= 3000m || isVip)
                f = 0m;
            else if (isExpress)
                f = 500m;
            else
                f = 250m;

            decimal t = a + f;
            result = new SuccessResult(a, f, t);
            return null;
        }
    }
}