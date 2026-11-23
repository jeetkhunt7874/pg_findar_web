using System;
using System.Globalization;
using System.Text;
using System.Web.UI;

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

        /// <summary>Displays a modern, professional SweetAlert2 popup modal.</summary>
        public static void ShowToast(Page page, string title, string message, string type = "success", string redirectUrl = null)
        {
            if (page == null) return;
            string cleanTitle = (title ?? "").Replace("'", "\\'").Replace("\n", " ").Replace("\r", "");
            string cleanMsg = (message ?? "").Replace("'", "\\'").Replace("\n", " ").Replace("\r", "");
            string icon = type; // success, error, warning, info
            string confirmBtnColor = type == "error" ? "#e11d48" : (type == "warning" ? "#f59e0b" : "#164e4b");

            string script;
            if (!string.IsNullOrEmpty(redirectUrl))
            {
                string resolvedUrl = redirectUrl.StartsWith("~") ? page.ResolveUrl(redirectUrl) : redirectUrl;
                script = string.Format(@"
                    (function() {{
                        function runSwal() {{
                            if (typeof Swal !== 'undefined') {{
                                Swal.fire({{
                                    title: '{0}',
                                    text: '{1}',
                                    icon: '{2}',
                                    timer: 2000,
                                    timerProgressBar: true,
                                    confirmButtonColor: '{3}',
                                    confirmButtonText: 'OK',
                                    customClass: {{ popup: 'pg-swal-popup' }}
                                }}).then(function() {{
                                    window.location = '{4}';
                                }});
                            }} else {{
                                alert('{1}');
                                window.location = '{4}';
                            }}
                        }}
                        if (document.readyState === 'loading') {{
                            document.addEventListener('DOMContentLoaded', runSwal);
                        }} else {{
                            runSwal();
                        }}
                    }})();", cleanTitle, cleanMsg, icon, confirmBtnColor, resolvedUrl);
            }
            else
            {
                script = string.Format(@"
                    (function() {{
                        function runSwal() {{
                            if (typeof Swal !== 'undefined') {{
                                Swal.fire({{
                                    title: '{0}',
                                    text: '{1}',
                                    icon: '{2}',
                                    confirmButtonColor: '{3}',
                                    confirmButtonText: 'OK',
                                    customClass: {{ popup: 'pg-swal-popup' }}
                                }});
                            }} else {{
                                alert('{1}');
                            }}
                        }}
                        if (document.readyState === 'loading') {{
                            document.addEventListener('DOMContentLoaded', runSwal);
                        }} else {{
                            runSwal();
                        }}
                    }})();", cleanTitle, cleanMsg, icon, confirmBtnColor);
            }

            page.ClientScript.RegisterStartupScript(page.GetType(), "SwalPopup_" + Guid.NewGuid().ToString("N"), script, true);
        }
    }
}
