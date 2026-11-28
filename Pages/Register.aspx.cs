using System;
using System.Text.RegularExpressions;
using System.Web;
using System.Web.UI;
using pg_findar.Data;
using pg_findar.Helpers;

namespace pg_findar.Pages
{
    public partial class Register : Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
        }

        protected void btnSignUp_Click(object sender, EventArgs e)
        {
            string fullName = txtName.Text.Trim();
            string email = txtEmail.Text.Trim();
            string phone = txtPhone.Text.Trim();
            string password = txtPassword.Text;
            string confirmPassword = txtConfirmPassword.Text;

            if (string.IsNullOrEmpty(fullName) || string.IsNullOrEmpty(email) || string.IsNullOrEmpty(phone) || string.IsNullOrEmpty(password))
            {
                ShowError("Please fill in all required fields.");
                return;
            }
            if (!Regex.IsMatch(phone, "^[0-9]{10}$"))
            {
                ShowError("Please enter a valid 10-digit mobile number.");
                return;
            }
            if (password.Length < 6)
            {
                ShowError("Password must be at least 6 characters long.");
                return;
            }
            if (!string.Equals(password, confirmPassword, StringComparison.Ordinal))
            {
                ShowError("Password and confirmation do not match.");
                return;
            }
            if (!chkTerms.Checked)
            {
                ShowError("Please accept the Terms & Conditions and Privacy Policy.");
                return;
            }

            try
            {
                DbInitializer.EnsureReady();

                int userExists = DbHelper.ScalarInt(
                    "SELECT COUNT(*) FROM Users WHERE LOWER(Email) = LOWER(@Email)",
                    DbHelper.Param("@Email", email));

                if (userExists > 0)
                {
                    ShowError("Email address already registered. Please login.");
                    UiHelper.ShowToast(this, "Account Exists", "An account with this email already exists! Please login.", "warning");
                    return;
                }

                string hashedPassword = PasswordHelper.Hash(password);

                DbHelper.ScalarInt(@"
                    IF COLUMNPROPERTY(OBJECT_ID('Users'), 'UserID', 'IsIdentity') = 1
                    BEGIN
                        INSERT INTO Users (Username, Email, phone, password, gender, userRole, isActive, createdAt)
                        VALUES (@Username, @Email, @Phone, @Password, 'Male', 'User', 1, GETDATE());
                        SELECT CAST(SCOPE_IDENTITY() AS INT);
                    END
                    ELSE
                    BEGIN
                        DECLARE @newId INT = (SELECT ISNULL(MAX(UserID), 0) + 1 FROM Users);
                        INSERT INTO Users (UserID, Username, Email, phone, password, gender, userRole, isActive, createdAt)
                        VALUES (@newId, @Username, @Email, @Phone, @Password, 'Male', 'User', 1, GETDATE());
                        SELECT @newId;
                    END",
                    DbHelper.Param("@Username", fullName),
                    DbHelper.Param("@Email", email),
                    DbHelper.Param("@Phone", phone),
                    DbHelper.Param("@Password", hashedPassword));

                UiHelper.ShowToast(this, "Registration Successful!", "Welcome to PG Finder, " + fullName + "! Please login.", "success", "Login.aspx");
            }
            catch (Exception ex)
            {
                ShowError("Database Error: " + HttpUtility.HtmlEncode(ex.Message));
                UiHelper.ShowToast(this, "Registration Error", "Database Error: " + ex.Message, "error");
            }
        }

        private void ShowError(string message)
        {
            lblMessage.Text = message;
            lblMessage.CssClass = "message-alert error";
            lblMessage.Visible = true;
        }
    }
}
