using System.Globalization;

namespace GroovevieSoftware.Helpers
{
    public static class CurrencyHelper
    {
        private static readonly CultureInfo NigeriaCulture = new CultureInfo("en-NG");

        static CurrencyHelper()
        {
            // Ensure Nigerian Naira formatting
            NigeriaCulture.NumberFormat.CurrencySymbol = "₦";
            NigeriaCulture.NumberFormat.CurrencyDecimalDigits = 2;
        }

        public static string FormatNaira(decimal amount)
        {
            return amount.ToString("C", NigeriaCulture);
        }

        public static string FormatNaira(double amount)
        {
            return ((decimal)amount).ToString("C", NigeriaCulture);
        }
    }
}