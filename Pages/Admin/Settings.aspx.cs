using System;
using System.Globalization;
using System.Text.RegularExpressions;
using pg_findar.Entities;
using pg_findar.Helpers;
using pg_findar.Repositories;

namespace pg_findar.AdminPages
{
    public partial class AdminSettings : AdminBasePage
    {
        private readonly UserRepository _users = new UserRepository();

        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack) LoadData();
        }

        protected override void LoadData()
        {
            AppUser admin = _users.GetById(AdminId);
            if (admin != null)
            {
                txtName.Text = admin.FullName;
                txtEmail.Text = admin.Email;
                txtPhone.Text = admin.Phone;
            }
            BindStatus();
        }

        private void BindStatus()
        {
            litSessionUser.Text = Server.HtmlEncode(AdminName + " (" + (Session[AdminSession.KeyEmail] as string) + ")");
            litSessionId.Text = Session.SessionID;

            // Application state is shared by every visitor; read it under a lock.
            Application.Lock();
            litSessions.Text = Convert.ToString(Application["ActiveSessions"] ?? 0);
            litViews.Text = Convert.ToString(Application["AdminPageViews"] ?? 0);
            object started = Application["AppStarted"];
            Application.UnLock();
            litStarted.Text = started is DateTime ? ((DateTime)started).ToString("dd MMM yyyy, hh:mm tt", CultureInfo.InvariantCulture) : "-";
        }

        protected void btnSaveProfile_Click(object sender, EventArgs e)
        {
            string name = txtName.Text.Trim();
            string phone = txtPhone.Text.Trim();

            if (name.Length < 2) { ShowError(lblProfileError, "Please enter your full name."); BindStatus(); return; }
            if (phone.Length > 0 && !Regex.IsMatch(phone, @"^[0-9+\-\s]{8,20}$")) { ShowError(lblProfileError, "Phone may only contain digits, spaces, + and -."); BindStatus(); return; }

            AppUser admin = _users.GetById(AdminId);
            if (admin == null) return;

            admin.FullName = name;
            admin.Phone = phone;
            _users.Update(admin);

            // Keep the session copy in sync so the header shows the new name straight away.
            Session[AdminSession.KeyName] = name;
            Session["UserName"] = name;

            ShowError(lblProfileError, null);
            Flash("Profile updated.", true);
            Response.Redirect(Request.RawUrl);
        }

        protected void btnChangePassword_Click(object sender, EventArgs e)
        {
            AppUser admin = _users.GetById(AdminId);
            if (admin == null) return;

            string error = null;
            if (!PasswordHelper.Verify(txtCurrent.Text, admin.PasswordHash)) error = "Your current password is not correct.";
            else if (txtNew.Text.Length < 6) error = "The new password must be at least 6 characters.";
            else if (txtNew.Text != txtConfirm.Text) error = "The new password and its confirmation do not match.";

            if (error != null)
            {
                ShowError(lblPasswordError, error);
                BindStatus();
                return;
            }

            _users.UpdatePassword(admin.Id, PasswordHelper.Hash(txtNew.Text));
            Flash("Password changed.", true);
            Response.Redirect(Request.RawUrl);
        }
    }
}
