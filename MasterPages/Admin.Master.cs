using System;
using System.Web;
using System.Web.UI;

namespace pg_findar.MasterPages
{
    public partial class AdminMaster : MasterPage
    {
        protected string ActiveClass(string pageName)
        {
            return Request.Url.AbsolutePath.EndsWith("/" + pageName + ".aspx", StringComparison.OrdinalIgnoreCase) ? "active" : string.Empty;
        }

        protected override void OnPreRender(EventArgs e)
        {
            base.OnPreRender(e);
        }

        protected void lnkLogout_Click(object sender, EventArgs e)
        {
            if (Session != null)
            {
                Session.Clear();
                Session.Abandon();
            }
            Response.Redirect("~/Pages/Login.aspx");
        }
    }
}
