using System;
using System.Configuration;
using System.Data;
using System.Net.Configuration;
using System.Net.Mail;
using System.Security.Cryptography;
using System.Web;
using System.Web.UI;
using pg_findar.Data;
using pg_findar.Helpers;

namespace pg_findar.Pages
{
    public partial class ForgotPassword : Page
    {
        private const string SessionEmailKey = "Reset_Email";
        private const string SessionCodeKey = "Reset_Code";
        private const string SessionExpiryKey = "Reset_Expiry";

        protected void Page_Load(object sender, EventArgs e)
        {
        }

        protected void btnSendCode_Click(object sender, EventArgs e)
        {
            string email = txtEmail.Text.Trim();
            if (string.IsNullOrEmpty(email))
            {
                ShowAlert("Please enter your email address.", "error");
                return;
            }

            try
            {
                IssueVerificationCode(email);
            }
            catch (Exception ex)
            {
                ShowAlert("Database error: " + ex.Message, "error");
                UiHelper.ShowToast(this, "Error", "Database error: " + ex.Message, "error");
            }
        }

        protected void btnResendCode_Click(object sender, EventArgs e)
        {
            string email = Session[SessionEmailKey] as string;
            if (string.IsNullOrEmpty(email))
            {
                ResetFlowToEmailStep("Your session expired. Please enter your email again.");
                return;
            }

            try
            {
                IssueVerificationCode(email);
            }
            catch (Exception ex)
            {
                ShowAlert("Could not resend code: " + ex.Message, "error");
            }
        }

        protected void lnkChangeEmail_Click(object sender, EventArgs e)
        {
            ClearResetSession();
            pnlStepVerify.Visible = false;
            pnlStepEmail.Visible = true;
            lblMessage.Visible = false;
        }

        protected void btnResetPassword_Click(object sender, EventArgs e)
        {
            string email = Session[SessionEmailKey] as string;
            string expectedCode = Session[SessionCodeKey] as string;
            DateTime? expiry = Session[SessionExpiryKey] as DateTime?;

            if (string.IsNullOrEmpty(email) || string.IsNullOrEmpty(expectedCode) || !expiry.HasValue)
            {
                ResetFlowToEmailStep("Verification session not found. Please request a new code.");
                return;
            }

            if (DateTime.UtcNow > expiry.Value)
            {
                ClearResetSession();
                ResetFlowToEmailStep("Verification code has expired. Please request a new code.");
                return;
            }

            string enteredCode = txtCode.Text.Trim();
            string newPassword = txtNewPassword.Text;
            string confirmPassword = txtConfirmPassword.Text;

            if (!string.Equals(enteredCode, expectedCode, StringComparison.Ordinal))
            {
                ShowAlert("Invalid verification code. Please check and try again.", "error");
                return;
            }

            if (string.IsNullOrWhiteSpace(newPassword) || newPassword.Length < 6)
            {
                ShowAlert("New password must be at least 6 characters long.", "error");
                return;
            }

            if (!string.Equals(newPassword, confirmPassword, StringComparison.Ordinal))
            {
                ShowAlert("New password and confirmation do not match.", "error");
                return;
            }

            try
            {
                int rows = DbHelper.Execute(
                    "UPDATE Users SET password = @Password WHERE LOWER(Email) = LOWER(@Email)",
                    DbHelper.Param("@Password", PasswordHelper.Hash(newPassword)),
                    DbHelper.Param("@Email", email));

                if (rows <= 0)
                {
                    ShowAlert("Unable to update password. Account not found.", "error");
                    return;
                }

                ClearResetSession();
                lblMessage.Text = "Your password has been updated successfully. Redirecting to login...";
                lblMessage.CssClass = "message-alert success";
                lblMessage.Visible = true;
                UiHelper.ShowToast(this, "Password Updated!", "Your password has been reset successfully. You can now login.", "success", ResolveUrl("~/Pages/Login.aspx"));
            }
            catch (Exception ex)
            {
                ShowAlert("Database error: " + ex.Message, "error");
                UiHelper.ShowToast(this, "Error", "Database error: " + ex.Message, "error");
            }
        }

        private void IssueVerificationCode(string email)
        {
            DataTable dt = DbHelper.GetDataTable(
                "SELECT TOP 1 Email, Username FROM Users WHERE LOWER(Email) = LOWER(@Email)",
                DbHelper.Param("@Email", email));

            if (dt.Rows.Count == 0)
            {
                ShowAlert("No registered account found with that email address.", "error");
                UiHelper.ShowToast(this, "Account Not Found", "No registered account was found with this email address.", "error");
                return;
            }

            string dbEmail = dt.Rows[0]["Email"].ToString();
            string code = GenerateOtpCode();

            Session[SessionEmailKey] = dbEmail;
            Session[SessionCodeKey] = code;
            Session[SessionExpiryKey] = DateTime.UtcNow.AddMinutes(10);

            bool emailSent = TrySendOtpEmail(dbEmail, code);
            litCodeNotice.Text = emailSent
                ? "A 6-digit verification code was sent to <strong>" + HttpUtility.HtmlEncode(dbEmail) + "</strong> (valid for 10 min)."
                : "Verification code for <strong>" + HttpUtility.HtmlEncode(dbEmail) + "</strong>: <span class=\"otp-code-pill\">" + code + "</span> (valid for 10 min)";

            pnlStepEmail.Visible = false;
            pnlStepVerify.Visible = true;
            lblMessage.Visible = false;
            txtCode.Text = "";
        }

        private static string GenerateOtpCode()
        {
            byte[] bytes = new byte[4];
            using (var rng = RandomNumberGenerator.Create())
            {
                rng.GetBytes(bytes);
            }
            int value = (int)(BitConverter.ToUInt32(bytes, 0) % 900000) + 100000;
            return value.ToString();
        }

        private static bool TrySendOtpEmail(string toEmail, string code)
        {
            try
            {
                var smtp = ConfigurationManager.GetSection("system.net/mailSettings/smtp") as SmtpSection;
                if (smtp == null || string.IsNullOrWhiteSpace(smtp.Network?.Host))
                    return false;

                using (var msg = new MailMessage(smtp.From, toEmail))
                {
                    msg.Subject = "PG Finder - Password Reset Verification Code";
                    msg.Body = "Your PG Finder verification code is: " + code + "\nIt expires in 10 minutes.";
                    using (var client = new SmtpClient())
                    {
                        client.Send(msg);
                    }
                }
                return true;
            }
            catch
            {
                return false;
            }
        }

        private void ResetFlowToEmailStep(string message)
        {
            pnlStepVerify.Visible = false;
            pnlStepEmail.Visible = true;
            ShowAlert(message, "error");
        }

        private void ClearResetSession()
        {
            Session.Remove(SessionEmailKey);
            Session.Remove(SessionCodeKey);
            Session.Remove(SessionExpiryKey);
        }

        private void ShowAlert(string message, string type)
        {
            lblMessage.Text = message;
            lblMessage.CssClass = "message-alert " + type;
            lblMessage.Visible = true;
        }
    }
}
