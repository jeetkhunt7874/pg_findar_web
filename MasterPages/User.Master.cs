using System;
using System.Web;
using System.Web.UI;

namespace pg_findar.MasterPages
{
    public partial class User : System.Web.UI.MasterPage
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            // Simple check: default user session if not set so page displays smoothly
            if (Session["UserName"] == null)
            {
                Session["UserName"] = "Rahul Mehta";
                Session["UserEmail"] = "rahulmehta@gmail.com";
                Session["UserPhone"] = "9876543210";
                Session["UserAddress"] = "123 North Street, Rajkot, Gujarat";
                Session["UserGender"] = "Male";
                Session["IsLoggedIn"] = true;
            }
        }

        protected void lnkLogout_Click(object sender, EventArgs e)
        {
            // Clear user session and redirect to Login page
            Session.Clear();
            Session.Abandon();
            Response.Redirect("~/Pages/Login.aspx");
        }
    }
}
