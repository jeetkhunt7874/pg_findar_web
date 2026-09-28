using System;
using System.Web.UI;

namespace pg_findar.Pages
{
    public partial class Settings : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                // Optional initialization
                if (Session["UserLanguage"] != null)
                {
                    ddlLanguage.SelectedValue = Session["UserLanguage"].ToString();
                }
            }
        }

        protected void ddlLanguage_SelectedIndexChanged(object sender, EventArgs e)
        {
            Session["UserLanguage"] = ddlLanguage.SelectedValue;
            lblStatusMessage.Text = "Language preference updated to " + ddlLanguage.SelectedItem.Text + " successfully.";
            lblStatusMessage.Visible = true;
            lblStatusMessage.CssClass = "alert-box alert-success";
        }

        protected void btnDeleteAccount_Click(object sender, EventArgs e)
        {
            // Clear session and log user out
            Session.Clear();
            Session.Abandon();

            // Redirect back to Home page
            Response.Redirect("~/Default.aspx");
        }
    }
}
