using System;
using System.Web;
using System.Web.UI;
using pg_findar.Helpers;

namespace pg_findar.MasterPages
{
    public partial class AdminMaster : MasterPage
    {
        /// <summary>Returns "active" for the sidebar link that matches the current page.</summary>
        protected string ActiveClass(string pageName)
        {
            return Request.Url.AbsolutePath.EndsWith("/" + pageName + ".aspx", StringComparison.OrdinalIgnoreCase) ? "active" : string.Empty;
        }

        // Runs after the page's own event handlers, so a message set while handling a click shows on the same request.
        protected override void OnPreRender(EventArgs e)
        {
            base.OnPreRender(e);

            string message = Session[AdminSession.KeyFlash] as string;
            if (!string.IsNullOrEmpty(message))
            {
                bool ok = !(Session[AdminSession.KeyFlashOk] is bool) || (bool)Session[AdminSession.KeyFlashOk];
                litFlash.Text = HttpUtility.HtmlEncode(message);
                pnlFlash.CssClass = ok ? "flash flash-ok" : "flash flash-error";
                pnlFlash.Visible = true;

                Session.Remove(AdminSession.KeyFlash);
                Session.Remove(AdminSession.KeyFlashOk);
            }
        }

        protected void lnkLogout_Click(object sender, EventArgs e)
        {
            Session.Clear();
            Session.Abandon();
            Response.Redirect("~/Pages/Login.aspx");
        }
    }
}
