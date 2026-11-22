using System;
using System.Data.SqlClient;
using System.Web.UI;
using pg_findar.Models;
using pg_findar.Helpers;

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
                    UiHelper.ShowToast(this, "Account Exists", "An account with this email already exists! Please login.", "warning");
                    return;
                }

                // Insert new user into database with auto-computed UserID
                string query = @"
                    DECLARE @newId INT = (SELECT ISNULL(MAX(UserID), 0) + 1 FROM Users);
                    INSERT INTO Users (UserID, Username, Email, phone, password, gender, userRole, createdAt) 
                    VALUES (@newId, @Username, @Email, @Phone, @Password, 'Male', 'User', GETDATE());
                    SELECT @newId;";
                SqlCommand cmd = new SqlCommand(query, con);
                cmd.Parameters.AddWithValue("@Username", fullName);
                cmd.Parameters.AddWithValue("@Email", email);
                cmd.Parameters.AddWithValue("@Phone", phone);
                cmd.Parameters.AddWithValue("@Password", password);
                int newUserId = Convert.ToInt32(cmd.ExecuteScalar());
                con.Close();

                // Set login session variables
                Session["IsLoggedIn"] = true;
                Session["UserID"] = newUserId;
                Session["UserEmail"] = email;
                Session["UserName"] = fullName;
                Session["UserPhone"] = phone;

                UiHelper.ShowToast(this, "Registration Successful!", "Welcome to PG Finder, " + fullName + "! Please login.", "success", "Login.aspx");
            }
            catch (Exception ex)
            {
                lblMessage.Text = "Database Error: " + ex.Message;
                lblMessage.CssClass = "message-alert error";
                lblMessage.Visible = true;
                UiHelper.ShowToast(this, "Registration Error", "Database Error: " + ex.Message, "error");
            }
        }
    }
}
