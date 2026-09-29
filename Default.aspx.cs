using System;
using System.Web;

namespace pg_findar
{
    public partial class Default : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
        }

        protected void btnSearch_Click(object sender, EventArgs e)
        {
            string location = ddlLocation.SelectedValue;
            string date = ddlMoveInDate.SelectedValue;
            string gender = ddlGender.SelectedValue;

            string targetUrl = string.Format("~/Pages/PGs.aspx?location={0}&date={1}&gender={2}",
                HttpUtility.UrlEncode(location),
                HttpUtility.UrlEncode(date),
                HttpUtility.UrlEncode(gender));

            Response.Redirect(targetUrl);
        }
    }
}
