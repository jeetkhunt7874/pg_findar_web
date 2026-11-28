using System;
using pg_findar.Data;

namespace pg_findar.MasterPages
{
    public partial class User : System.Web.UI.MasterPage
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            bool isLoggedIn = Session != null && Session["IsLoggedIn"] is bool && (bool)Session["IsLoggedIn"];
            if (!isLoggedIn)
            {
                Response.Redirect("~/Pages/Login.aspx?ReturnUrl=" + System.Web.HttpUtility.UrlEncode(Request.RawUrl));
                return;
            }

            if (Session["UserID"] == null)
            {
                Session["UserID"] = DbHelper.ResolveUserId(Session);
            }

            if (Session["UserPic"] == null && Session["UserID"] != null)
            {
                try
                {
                    object val = DbHelper.Scalar("SELECT profilePic FROM Users WHERE UserID = @id",
                        DbHelper.Param("@id", Convert.ToInt32(Session["UserID"])));
                    if (val != null && val != DBNull.Value)
                    {
                        Session["UserPic"] = val.ToString().Trim();
                    }
                }
                catch { }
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
