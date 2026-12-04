using System.Globalization;

namespace TechXpress.Web.Extensions
{
    public static class IntegerExtensions
    {
        public static string ToCurrencyString(this int amount)
        {
            return amount.ToString("N2", CultureInfo.InvariantCulture) + " ج.م";
        }
    }
}
