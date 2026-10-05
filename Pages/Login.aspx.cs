using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using pg_findar.Data;
using pg_findar.Entities;
using pg_findar.Helpers;
using pg_findar.Repositories;

namespace pg_findar.Pages
{
    public partial class Login : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                string returnUrl = Request.QueryString["ReturnUrl"] ?? Request.QueryString["returnUrl"];
                if (!string.IsNullOrEmpty(returnUrl))
                {
                    lblMessage.Text = "<i class=\"bi bi-shield-lock-fill\"></i> Please login first to view PG details.";
                    lblMessage.CssClass = "message-alert info";
                    lblMessage.Visible = true;
                }
            }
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

            // Admin accounts (stored in the Users table with Role = Admin) go to the admin panel.
            AppUser admin = null;
            try
            {
                DbInitializer.EnsureReady();
                admin = new UserRepository().ValidateAdmin(email, password);
            }
            catch (Exception)
            {
                // Database not reachable: fall back to normal user sign-in below.
            }

            if (admin != null)
            {
                AdminSession.SignIn(Session, admin);
                Response.Redirect("~/Pages/Admin/Dashboard.aspx");
                return;
            }

            // Derive display name from email (e.g. rahul from rahul@example.com -> Rahul)
            string displayName = email.Contains("@") ? email.Substring(0, email.IndexOf('@')) : email;
            if (!string.IsNullOrEmpty(displayName))
            {
                displayName = char.ToUpper(displayName[0]) + displayName.Substring(1);
            }

            // Set login session variables
            Session["IsLoggedIn"] = true;
            Session["UserEmail"] = email;
            Session["UserName"] = displayName;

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
