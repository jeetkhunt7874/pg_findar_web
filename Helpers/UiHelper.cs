using System;
using System.IO;
using System.Text;
using System.Web;
using System.Web.UI;

namespace pg_findar.Helpers
{
    public static class UiHelper
    {
        public static string Money(object value)
        {
            decimal amount = (value != null && value != DBNull.Value) ? Convert.ToDecimal(value) : 0m;
            return "₹" + amount.ToString("N0");
        }

        public static string ShortDate(object value)
        {
            return FormatDate(value, "dd MMM yyyy");
        }

        public static string FormatDate(object dateValue, string format = "dd MMM yyyy")
        {
            if (dateValue == null || dateValue == DBNull.Value) return "N/A";
            DateTime dt;
            if (DateTime.TryParse(dateValue.ToString(), out dt))
                return dt.ToString(format);
            return dateValue.ToString();
        }

        public static string GetInitials(object nameObj)
        {
            string name = nameObj != null ? nameObj.ToString().Trim() : "User";
            if (string.IsNullOrEmpty(name)) return "U";

            string[] parts = name.Split(new[] { ' ' }, StringSplitOptions.RemoveEmptyEntries);
            if (parts.Length >= 2 && parts[0].Length > 0 && parts[1].Length > 0)
                return (parts[0][0].ToString() + parts[1][0].ToString()).ToUpper();

            return name.Length >= 2 ? name.Substring(0, 2).ToUpper() : name.ToUpper();
        }

        public static string GetAvatarClass(int index)
        {
            return "av-" + (Math.Abs(index) % 5);
        }

        public static string GetBookingBadgeClass(object statusObj, bool isAdmin = true)
        {
            string status = statusObj != null ? statusObj.ToString().Trim().ToLower() : "";
            if (isAdmin)
            {
                if (status == "confirmed" || status == "paid" || status == "completed") return "badge-green";
                if (status == "pending") return "badge-amber";
                if (status == "cancelled" || status == "rejected") return "badge-red";
                return "badge-grey";
            }

            if (status == "pending") return "status-badge badge-pending";
            if (status == "cancelled") return "status-badge badge-cancelled";
            return "status-badge badge-confirmed";
        }

        public static string ResolvePGImage(Page page, object pgNameObj, string explicitUrl = null)
        {
            string fallback = "~/images/Green Nest PG.png";
            try
            {
                if (!string.IsNullOrWhiteSpace(explicitUrl) && File.Exists(page.Server.MapPath(explicitUrl)))
                    return page.ResolveUrl(explicitUrl);

                if (pgNameObj != null && pgNameObj != DBNull.Value)
                {
                    string pgName = pgNameObj.ToString().Trim();
                    string png = "~/images/" + pgName + ".png";
                    string jpg = "~/images/" + pgName + ".jpg";
                    if (File.Exists(page.Server.MapPath(png))) return page.ResolveUrl(png);
                    if (File.Exists(page.Server.MapPath(jpg))) return page.ResolveUrl(jpg);
                }
            }
            catch { }

            return page != null ? page.ResolveUrl(fallback) : fallback;
        }

        public static string Stars(object rating)
        {
            int r = (rating != null && rating != DBNull.Value) ? Convert.ToInt32(rating) : 0;
            StringBuilder sb = new StringBuilder();
            for (int i = 1; i <= 5; i++)
                sb.Append(i <= r ? "<i class=\"bi bi-star-fill star-on\"></i>" : "<i class=\"bi bi-star-fill star-off\"></i>");
            return sb.ToString();
        }

        public static void ShowToast(Page page, string title, string message, string type = "success", string redirectUrl = null)
        {
            if (page == null) return;
            string cleanTitle = HttpUtility.JavaScriptStringEncode(title ?? "");
            string cleanMsg = HttpUtility.JavaScriptStringEncode(message ?? "");
            string cleanType = HttpUtility.JavaScriptStringEncode(type ?? "success");
            string color = HttpUtility.JavaScriptStringEncode(type == "error" ? "#e11d48" : (type == "warning" ? "#f59e0b" : "#164e4b"));

            string script;
            if (!string.IsNullOrEmpty(redirectUrl))
            {
                string url = HttpUtility.JavaScriptStringEncode(redirectUrl.StartsWith("~") ? page.ResolveUrl(redirectUrl) : redirectUrl);
                script = string.Format(
                    "(function(){{function run(){{if(typeof Swal!=='undefined'){{Swal.fire({{title:'{0}',text:'{1}',icon:'{2}',timer:2000,timerProgressBar:true,confirmButtonColor:'{3}',confirmButtonText:'OK',customClass:{{popup:'pg-swal-popup'}}}}).then(function(){{window.location='{4}';}});}}else{{alert('{1}');window.location='{4}';}}}}if(document.readyState==='loading')document.addEventListener('DOMContentLoaded',run);else run();}})();",
                    cleanTitle, cleanMsg, cleanType, color, url);
            }
            else
            {
                script = string.Format(
                    "(function(){{function run(){{if(typeof Swal!=='undefined'){{Swal.fire({{title:'{0}',text:'{1}',icon:'{2}',confirmButtonColor:'{3}',confirmButtonText:'OK',customClass:{{popup:'pg-swal-popup'}}}});}}else{{alert('{1}');}}}}if(document.readyState==='loading')document.addEventListener('DOMContentLoaded',run);else run();}})();",
                    cleanTitle, cleanMsg, cleanType, color);
            }

            page.ClientScript.RegisterStartupScript(page.GetType(), "SwalPopup_" + Guid.NewGuid().ToString("N"), script, true);
        }
    }
}
