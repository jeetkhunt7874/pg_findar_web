using System;
using System.Web.UI;

namespace pg_findar.Pages
{
    public partial class Profile : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                LoadUserProfile();
            }
        }

        // Method to load user data from Session or set default values
        private void LoadUserProfile()
        {
            if (Session["UserName"] != null)
            {
                txtFullName.Text = Session["UserName"].ToString();
            }

            if (Session["UserEmail"] != null)
            {
                txtEmail.Text = Session["UserEmail"].ToString();
            }

            if (Session["UserPhone"] != null)
            {
                txtPhone.Text = Session["UserPhone"].ToString();
            }

            if (Session["UserAddress"] != null)
            {
                txtAddress.Text = Session["UserAddress"].ToString();
            }

            if (Session["UserGender"] != null)
            {
                string gender = Session["UserGender"].ToString();
                if (ddlGender.Items.FindByValue(gender) != null)
                {
                    ddlGender.SelectedValue = gender;
                }
            }

            // Sync top hero card labels
            lblDisplayName.Text = txtFullName.Text;
            lblDisplayEmail.Text = txtEmail.Text;
            lblDisplayPhone.Text = txtPhone.Text;
        }

        // Event handler for Update Information button
        protected void btnUpdateInfo_Click(object sender, EventArgs e)
        {
            string name = txtFullName.Text.Trim();
            string email = txtEmail.Text.Trim();
            string phone = txtPhone.Text.Trim();
            string address = txtAddress.Text.Trim();
            string gender = ddlGender.SelectedValue;

            // Simple validation: check if required fields are filled
            if (string.IsNullOrEmpty(name) || string.IsNullOrEmpty(email) || string.IsNullOrEmpty(phone))
            {
                lblInfoMsg.Text = "Please fill in all required personal information fields.";
                lblInfoMsg.CssClass = "alert-box alert-danger";
                lblInfoMsg.Visible = true;
                return;
            }

            // Save updated info in Session variables
            Session["UserName"] = name;
            Session["UserEmail"] = email;
            Session["UserPhone"] = phone;
            Session["UserAddress"] = address;
            Session["UserGender"] = gender;

            // Update top hero card
            lblDisplayName.Text = name;
            lblDisplayEmail.Text = email;
            lblDisplayPhone.Text = phone;

            // Show success message
            lblInfoMsg.Text = "Personal information updated successfully!";
            lblInfoMsg.CssClass = "alert-box alert-success";
            lblInfoMsg.Visible = true;
        }

        // Event handler for Update Password button
        protected void btnUpdatePassword_Click(object sender, EventArgs e)
        {
            string currentPass = txtCurrentPassword.Text.Trim();
            string newPass = txtNewPassword.Text.Trim();
            string confirmPass = txtConfirmPassword.Text.Trim();

            // Simple validation
            if (string.IsNullOrEmpty(currentPass) || string.IsNullOrEmpty(newPass) || string.IsNullOrEmpty(confirmPass))
            {
                lblPassMsg.Text = "Please enter all password fields.";
                lblPassMsg.CssClass = "alert-box alert-danger";
                lblPassMsg.Visible = true;
                return;
            }

            if (newPass.Length < 8)
            {
                lblPassMsg.Text = "New password must be at least 8 characters long.";
                lblPassMsg.CssClass = "alert-box alert-danger";
                lblPassMsg.Visible = true;
                return;
            }

            // Check requirements: special character, uppercase letter, and number
            bool hasSpecial = false;
            bool hasUpper = false;
            bool hasDigit = false;

            foreach (char c in newPass)
            {
                if (char.IsUpper(c))
                {
                    hasUpper = true;
                }
                else if (char.IsDigit(c))
                {
                    hasDigit = true;
                }
                else if (!char.IsLetterOrDigit(c))
                {
                    hasSpecial = true;
                }
            }

            if (!hasSpecial)
            {
                lblPassMsg.Text = "New password must contain at least one special character.";
                lblPassMsg.CssClass = "alert-box alert-danger";
                lblPassMsg.Visible = true;
                return;
            }

            if (!hasUpper)
            {
                lblPassMsg.Text = "New password must contain at least one uppercase letter (A-Z).";
                lblPassMsg.CssClass = "alert-box alert-danger";
                lblPassMsg.Visible = true;
                return;
            }

            if (!hasDigit)
            {
                lblPassMsg.Text = "New password must contain at least one number (0-9).";
                lblPassMsg.CssClass = "alert-box alert-danger";
                lblPassMsg.Visible = true;
                return;
            }

            if (newPass != confirmPass)
            {
                lblPassMsg.Text = "New password and Confirm password do not match.";
                lblPassMsg.CssClass = "alert-box alert-danger";
                lblPassMsg.Visible = true;
                return;
            }

            // Clear inputs on success
            txtCurrentPassword.Text = string.Empty;
            txtNewPassword.Text = string.Empty;
            txtConfirmPassword.Text = string.Empty;

            // Show success message
            lblPassMsg.Text = "Password changed successfully!";
            lblPassMsg.CssClass = "alert-box alert-success";
            lblPassMsg.Visible = true;
        }
    }
}
