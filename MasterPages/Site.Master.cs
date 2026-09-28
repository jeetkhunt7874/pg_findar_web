using System;
using System.Web;
using System.Web.UI;

namespace pg_findar.MasterPages
{
    public partial class Site : System.Web.UI.MasterPage
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            CheckLoginStatus();
        }

        private void CheckLoginStatus()
        {
            bool isLoggedIn = Session["IsLoggedIn"] != null && (bool)Session["IsLoggedIn"];

            if (isLoggedIn)
            {
                phAnonymous.Visible = false;
                phLoggedIn.Visible = true;
            }
            else
            {
                phAnonymous.Visible = true;
                phLoggedIn.Visible = false;
            }
        }
    }
}
