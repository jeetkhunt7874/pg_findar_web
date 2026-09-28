using System;
using System.Web.UI;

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
                lblContactMessage.Text = "Please fill in all required fields.";
                lblContactMessage.CssClass = "message-alert error";
                lblContactMessage.Style["background"] = "#fee2e2";
                lblContactMessage.Style["color"] = "#991b1b";
                lblContactMessage.Visible = true;
                return;
            }

            if (!email.Contains("@") || !email.Contains("."))
            {
                lblContactMessage.Text = "Please enter a valid email address.";
                lblContactMessage.CssClass = "message-alert error";
                lblContactMessage.Style["background"] = "#fee2e2";
                lblContactMessage.Style["color"] = "#991b1b";
                lblContactMessage.Visible = true;
                return;
            }

            // Success feedback
            lblContactMessage.Text = "Thank you, " + Server.HtmlEncode(name) + "! Your message has been received. Our team will contact you shortly.";
            lblContactMessage.CssClass = "message-alert success";
            lblContactMessage.Style["background"] = "#dcfce7";
            lblContactMessage.Style["color"] = "#166534";
            lblContactMessage.Visible = true;

            // Clear inputs
            txtName.Text = string.Empty;
            txtEmail.Text = string.Empty;
            txtPhone.Text = string.Empty;
            txtSubject.Text = string.Empty;
            txtMessage.Text = string.Empty;
        }
    }
}
