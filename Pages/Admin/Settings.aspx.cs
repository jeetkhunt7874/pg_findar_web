using System;
using System.Data;
using pg_findar.Data;
using pg_findar.Helpers;

namespace pg_findar.AdminPages
{
    public partial class AdminSettings : AdminBasePage
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            DbInitializer.EnsureReady();
            if (IsPostBack) return;
            LoadAdminProfile();
        }

        private int ResolveAdminUserId()
        {
            if (Session[AdminSession.KeyId] != null)
            {
                int id;
                if (int.TryParse(Session[AdminSession.KeyId].ToString(), out id) && id > 0)
                    return id;
            }
            if (Session["UserID"] != null)
            {
                int id;
                if (int.TryParse(Session["UserID"].ToString(), out id) && id > 0)
                    return id;
            }

            string email = (Session[AdminSession.KeyEmail] ?? Session["UserEmail"]) as string;
            if (!string.IsNullOrEmpty(email))
            {
                int id = DbHelper.ScalarInt(
                    "SELECT TOP 1 UserID FROM Users WHERE LOWER(Email) = LOWER(@Email)",
                    DbHelper.Param("@Email", email));
                if (id > 0) return id;
            }

            int fallbackId = DbHelper.ScalarInt(
                "SELECT TOP 1 UserID FROM Users WHERE LOWER(ISNULL(userRole, '')) = 'admin' ORDER BY UserID ASC");
            return fallbackId > 0 ? fallbackId : 0;
        }

        private void LoadAdminProfile()
        {
            try
            {
                int userId = ResolveAdminUserId();
                if (userId > 0)
                {
                    DataTable dt = DbHelper.GetDataTable(
                        "SELECT TOP 1 Username, Email, ISNULL(phone, '') AS phone FROM Users WHERE UserID = @id",
                        DbHelper.Param("@id", userId));
                    if (dt.Rows.Count > 0)
                    {
                        DataRow r = dt.Rows[0];
                        txtName.Text = r["Username"].ToString();
                        txtEmail.Text = r["Email"].ToString();
                        txtPhone.Text = r["phone"].ToString();
                        return;
                    }
                }
            }
            catch { }

            txtName.Text = (Session[AdminSession.KeyName] ?? Session["UserName"] ?? "Admin User").ToString();
            txtEmail.Text = (Session[AdminSession.KeyEmail] ?? Session["UserEmail"] ?? "admin@pgfinder.com").ToString();
            txtPhone.Text = (Session["UserPhone"] ?? "+91 98765 00000").ToString();
        }

        protected void btnSaveProfile_Click(object sender, EventArgs e)
        {
            ShowError(lblProfileError, "");
            string name = txtName.Text.Trim();
            string phone = txtPhone.Text.Trim();

            if (string.IsNullOrEmpty(name))
            {
                ShowError(lblProfileError, "Full name is required.");
                return;
            }

            int userId = ResolveAdminUserId();
            if (userId <= 0)
            {
                ShowError(lblProfileError, "Admin account record could not be located.");
                return;
            }

            try
            {
                DbHelper.Execute(
                    "UPDATE Users SET Username = @name, phone = @phone WHERE UserID = @id",
                    DbHelper.Param("@name", name),
                    DbHelper.Param("@phone", phone),
                    DbHelper.Param("@id", userId));

                Session[AdminSession.KeyName] = name;
                Session["UserName"] = name;
                Session["UserPhone"] = phone;

                UiHelper.ShowToast(this, "Profile Updated", "Your admin profile details have been saved.", "success");
            }
            catch (Exception ex)
            {
                ShowError(lblProfileError, "Could not update profile: " + ex.Message);
            }
        }

        protected void btnChangePassword_Click(object sender, EventArgs e)
        {
            ShowError(lblPasswordError, "");
            string current = txtCurrent.Text;
            string next = txtNew.Text;
            string confirm = txtConfirm.Text;

            if (string.IsNullOrEmpty(current) || string.IsNullOrEmpty(next) || string.IsNullOrEmpty(confirm))
            {
                ShowError(lblPasswordError, "Please fill in all password fields.");
                return;
            }
            if (next.Length < 6)
            {
                ShowError(lblPasswordError, "New password must be at least 6 characters long.");
                return;
            }
            if (!string.Equals(next, confirm, StringComparison.Ordinal))
            {
                ShowError(lblPasswordError, "New password and confirmation do not match.");
                return;
            }

            int userId = ResolveAdminUserId();
            if (userId <= 0)
            {
                ShowError(lblPasswordError, "Admin account record could not be located.");
                return;
            }

            try
            {
                string dbPassword = DbHelper.ScalarString(
                    "SELECT TOP 1 password FROM Users WHERE UserID = @id",
                    DbHelper.Param("@id", userId));

                bool matches = string.Equals(current, dbPassword, StringComparison.Ordinal)
                               || PasswordHelper.Verify(current, dbPassword);
                if (!matches)
                {
                    ShowError(lblPasswordError, "Current password is incorrect.");
                    return;
                }

                DbHelper.Execute(
                    "UPDATE Users SET password = @pwd WHERE UserID = @id",
                    DbHelper.Param("@pwd", PasswordHelper.Hash(next)),
                    DbHelper.Param("@id", userId));

                txtCurrent.Text = "";
                txtNew.Text = "";
                txtConfirm.Text = "";

                UiHelper.ShowToast(this, "Password Changed", "Your admin password has been updated successfully.", "success");
            }
            catch (Exception ex)
            {
                ShowError(lblPasswordError, "Could not change password: " + ex.Message);
            }
        }
    }
}
