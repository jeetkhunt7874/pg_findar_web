using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace pg_findar.Pages
{
    public partial class ForgotPassword : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
        }

        protected void btnSendLink_Click(object sender, EventArgs e)
        {
            string email = txtEmail.Text.Trim();

            if (string.IsNullOrEmpty(email))
            {
                lblMessage.Text = "Please enter your email address.";
                lblMessage.CssClass = "message-alert error";
                lblMessage.Visible = true;
                return;
            }

            // Demo success message
            lblMessage.Text = "Reset link has been sent to " + email + ". Please check your inbox!";
            lblMessage.CssClass = "message-alert success";
            lblMessage.Visible = true;
        }
    }
}
