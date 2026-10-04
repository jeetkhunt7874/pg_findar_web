using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace pg_findar.Pages
{
    public partial class Register : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
        }

        protected void btnSignUp_Click(object sender, EventArgs e)
        {
            string fullName = txtName.Text.Trim();
            string email = txtEmail.Text.Trim();
            string phone = txtPhone.Text.Trim();
            string password = txtPassword.Text.Trim();

            if (string.IsNullOrEmpty(fullName) || string.IsNullOrEmpty(email) || string.IsNullOrEmpty(password))
            {
                lblMessage.Text = "Please fill in all required fields.";
                lblMessage.CssClass = "message-alert error";
                lblMessage.Visible = true;
                return;
            }

            if (!chkTerms.Checked)
            {
                lblMessage.Text = "Please accept the Terms & Conditions and Privacy Policy.";
                lblMessage.CssClass = "message-alert error";
                lblMessage.Visible = true;
                return;
            }

            // Set login session variables
            Session["IsLoggedIn"] = true;
            Session["UserEmail"] = email;
            Session["UserName"] = fullName;

            string returnUrl = Request.QueryString["ReturnUrl"] ?? Request.QueryString["returnUrl"];
            if (!string.IsNullOrEmpty(returnUrl))
            {
                Response.Redirect(returnUrl);
            }
            else
            {
                Response.Redirect("~/Default.aspx");
            }
        }
    }
}
