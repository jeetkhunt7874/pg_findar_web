using System;
using System.Data.SqlClient;
using System.Web.UI;
using pg_findar.Models;
using pg_findar.Helpers;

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

            try
            {
                SqlConnection con = new SqlConnection(DbHelper.ConnectionString);
                con.Open();

                string checkQuery = "SELECT COUNT(*) FROM Users WHERE Email = @Email";
                SqlCommand checkCmd = new SqlCommand(checkQuery, con);
                checkCmd.Parameters.AddWithValue("@Email", email);
                int count = Convert.ToInt32(checkCmd.ExecuteScalar());

                if (count > 0)
                {
                    // Reset password to default 'Password@123'
                    string updateQuery = "UPDATE Users SET password = @NewPassword WHERE Email = @Email";
                    SqlCommand updateCmd = new SqlCommand(updateQuery, con);
                    updateCmd.Parameters.AddWithValue("@NewPassword", "Password@123");
                    updateCmd.Parameters.AddWithValue("@Email", email);
                    updateCmd.ExecuteNonQuery();

                    con.Close();

                    lblMessage.Text = "Your password has been successfully reset to: Password@123. You can now login.";
                    lblMessage.CssClass = "message-alert success";
                    lblMessage.Visible = true;

                    UiHelper.ShowToast(this, "Password Reset", "Your password has been reset to: Password@123. Please login with it.", "success", "Login.aspx");
                }
                else
                {
                    con.Close();
                    lblMessage.Text = "No registered account found with that email address.";
                    lblMessage.CssClass = "message-alert error";
                    lblMessage.Visible = true;
                    UiHelper.ShowToast(this, "Account Not Found", "No registered account was found with this email address.", "error");
                }
            }
            catch (Exception ex)
            {
                lblMessage.Text = "Database Error: " + ex.Message;
                lblMessage.CssClass = "message-alert error";
                lblMessage.Visible = true;
                UiHelper.ShowToast(this, "Error", "Database error: " + ex.Message, "error");
            }
        }
    }
}
