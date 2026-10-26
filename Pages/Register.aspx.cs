using System;
using System.Data.SqlClient;
using System.Web.UI;
using pg_findar.Models;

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

            try
            {
                SqlConnection con = new SqlConnection(DbHelper.ConnectionString);
                con.Open();

                // Check if user already exists
                string checkQuery = "SELECT COUNT(*) FROM Users WHERE Email = @Email";
                SqlCommand checkCmd = new SqlCommand(checkQuery, con);
                checkCmd.Parameters.AddWithValue("@Email", email);
                int userExists = Convert.ToInt32(checkCmd.ExecuteScalar());

                if (userExists > 0)
                {
                    con.Close();
                    lblMessage.Text = "Email address already registered. Please login.";
                    lblMessage.CssClass = "message-alert error";
                    lblMessage.Visible = true;
                    Response.Write("<script>alert('An account with this email already exists! Please login.');</script>");
                    return;
                }

                // Insert new user into database with auto-computed UserID
                string query = "INSERT INTO Users (UserID, Username, Email, phone, password, gender, userRole, createdAt) VALUES ((SELECT ISNULL(MAX(UserID), 0) + 1 FROM Users), @Username, @Email, @Phone, @Password, 'Male', 'User', GETDATE())";
                SqlCommand cmd = new SqlCommand(query, con);
                cmd.Parameters.AddWithValue("@Username", fullName);
                cmd.Parameters.AddWithValue("@Email", email);
                cmd.Parameters.AddWithValue("@Phone", phone);
                cmd.Parameters.AddWithValue("@Password", password);
                cmd.ExecuteNonQuery();
                con.Close();

                // Set login session variables
                Session["IsLoggedIn"] = true;
                Session["UserEmail"] = email;
                Session["UserName"] = fullName;
                Session["UserPhone"] = phone;

                Response.Write("<script>alert('Registration Successful! Welcome to PG Finder.');window.location='Login.aspx';</script>");
            }
            catch (Exception ex)
            {
                lblMessage.Text = "Database Error: " + ex.Message;
                lblMessage.CssClass = "message-alert error";
                lblMessage.Visible = true;
            }
        }
    }
}
