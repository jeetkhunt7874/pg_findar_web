using System;
using System.Web.UI;

namespace pg_findar.Pages
{
    public partial class PGs : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                string searchLocation = Request.QueryString["location"];
                if (!string.IsNullOrEmpty(searchLocation))
                {
                    var item = ddlFilterLocation.Items.FindByValue(searchLocation);
                    if (item != null)
                    {
                        ddlFilterLocation.ClearSelection();
                        item.Selected = true;
                    }
                }
            }
        }
    }
}
