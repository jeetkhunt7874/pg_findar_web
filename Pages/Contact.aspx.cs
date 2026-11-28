using System;
using System.Web.UI;
using pg_findar.Data;
using pg_findar.Helpers;

namespace pg_findar.Pages
{
    public partial class Contact : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
        }

        protected void btnSubmitContact_Click(object sender, EventArgs e)
        {
            string name = txtName.Text.Trim();
            string email = txtEmail.Text.Trim();
            string phone = txtPhone.Text.Trim();
            string subject = txtSubject.Text.Trim();
            string message = txtMessage.Text.Trim();

            if (string.IsNullOrWhiteSpace(name) || string.IsNullOrWhiteSpace(email) ||
                string.IsNullOrWhiteSpace(subject) || string.IsNullOrWhiteSpace(message))
            {
                ShowFeedback("Please fill in all required fields.", false);
                return;
            }

            if (!email.Contains("@") || !email.Contains("."))
            {
                ShowFeedback("Please enter a valid email address.", false);
                return;
            }

            try
            {
                DbInitializer.EnsureReady();

                const string sql = @"
                    INSERT INTO ContactMessages (FullName, Email, Phone, Subject, Message, CreatedAt)
                    VALUES (@name, @email, @phone, @subject, @msg, GETDATE())";

                DbHelper.Execute(sql,
                    DbHelper.Param("@name", name),
                    DbHelper.Param("@email", email),
                    DbHelper.Param("@phone", phone),
                    DbHelper.Param("@subject", subject),
                    DbHelper.Param("@msg", message));

                ShowFeedback("Thank you, " + Server.HtmlEncode(name) + "! Your message has been saved. Our team will contact you shortly.", true);
                UiHelper.ShowToast(this, "Message Sent!", "Thank you! Your inquiry has been received.", "success");

                txtName.Text = string.Empty;
                txtEmail.Text = string.Empty;
                txtPhone.Text = string.Empty;
                txtSubject.Text = string.Empty;
                txtMessage.Text = string.Empty;
            }
            catch (Exception ex)
            {
                ShowFeedback("Could not send message: " + Server.HtmlEncode(ex.Message), false);
                UiHelper.ShowToast(this, "Error", "Could not save your message: " + ex.Message, "error");
            }
        }

        private void ShowFeedback(string text, bool success)
        {
            lblContactMessage.Text = text;
            lblContactMessage.CssClass = success ? "message-alert success" : "message-alert error";
            lblContactMessage.Style["background"] = success ? "#dcfce7" : "#fee2e2";
            lblContactMessage.Style["color"] = success ? "#166534" : "#991b1b";
            lblContactMessage.Visible = true;
        }
    }
}
