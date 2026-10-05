using System;
using System.Globalization;
using System.Text;

namespace pg_findar.Helpers
{
    /// <summary>Formatting helpers that are called from the .aspx data-binding expressions.</summary>
    public static class UiHelper
    {
        private static readonly CultureInfo India = new CultureInfo("en-IN");

        public static string Money(object value)
        {
            decimal amount = 0m;
            if (value != null && value != DBNull.Value) amount = Convert.ToDecimal(value);
            return "\u20B9" + amount.ToString("N0", India);
        }

        public static string ShortDate(object value)
        {
            if (value == null || value == DBNull.Value) return string.Empty;
            return Convert.ToDateTime(value).ToString("dd MMM yyyy", CultureInfo.InvariantCulture);
        }

        public static string GrowthText(double percent)
        {
            return (percent >= 0 ? "+" : "") + Math.Round(percent).ToString("0", CultureInfo.InvariantCulture) + "%";
        }

        public static string GrowthCss(double percent)
        {
            return percent >= 0 ? "growth up" : "growth down";
        }

        /// <summary>(current - previous) / previous as a percentage; a jump from nothing counts as +100%.</summary>
        public static double GrowthPercent(decimal current, decimal previous)
        {
            if (previous == 0m) return current > 0m ? 100d : 0d;
            return (double)((current - previous) / previous * 100m);
        }

        /// <summary>Renders five Bootstrap-Icon stars; filled ones are gold, the rest grey.</summary>
        public static string Stars(object rating)
        {
            int r = rating == null ? 0 : Convert.ToInt32(rating);
            var sb = new StringBuilder();
            for (int i = 1; i <= 5; i++)
            {
                sb.Append(i <= r ? "<i class=\"bi bi-star-fill star-on\"></i>" : "<i class=\"bi bi-star-fill star-off\"></i>");
            }
            return sb.ToString();
        }
    }
}
