using System.Globalization;

namespace TechXpress.Web.Extensions
{
    public static class DecimalExtensions
    {
        public static string ToCurrencyString(this decimal amount)
        {
            return amount.ToString("N2", CultureInfo.InvariantCulture) + " ج.م";
        }
       
    }
}
