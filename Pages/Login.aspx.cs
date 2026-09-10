using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace pg_findar.Pages
{
    public partial class Login : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
        }

        protected void btnLogin_Click(object sender, EventArgs e)
        {
            string email = txtEmail.Text.Trim();
            string password = txtPassword.Text.Trim();

            if (string.IsNullOrEmpty(email) || string.IsNullOrEmpty(password))
            {
                lblMessage.Text = "Please enter both email and password.";
                lblMessage.CssClass = "message-alert error";
                lblMessage.Visible = true;
                return;
            }

            // Demo authentication response
            lblMessage.Text = "Login successful! Redirecting...";
            lblMessage.CssClass = "message-alert success";
            lblMessage.Visible = true;
            Response.Redirect("~/Default.aspx");
        }
    }
}
