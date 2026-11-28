using System;
using System.Data;
using System.IO;
using System.Web.UI;
using pg_findar.Data;
using pg_findar.Helpers;

namespace pg_findar.Pages
{
    public partial class Profile : Page
    {
        protected string NotificationSummary { get; private set; } = "No new notifications";

        protected void Page_Load(object sender, EventArgs e)
        {
            DbInitializer.EnsureReady();
            if (Session["IsLoggedIn"] == null || !(bool)Session["IsLoggedIn"])
            {
                Response.Redirect("~/Pages/Login.aspx");
                return;
            }
            LoadNotificationSummary();
            if (!IsPostBack) LoadUserProfile();
        }

        private void LoadNotificationSummary()
        {
            int userId = DbHelper.ResolveUserId(Session);
            try
            {
                int bookings = DbHelper.ScalarInt("SELECT COUNT(*) FROM booking WHERE userid = @id", DbHelper.Param("@id", userId));
                int pending = DbHelper.ScalarInt("SELECT COUNT(*) FROM booking WHERE userid = @id AND bookingstatus = 'Pending'", DbHelper.Param("@id", userId));
                int saved = DbHelper.ScalarInt("SELECT COUNT(*) FROM SavedPGs WHERE UserId = @id", DbHelper.Param("@id", userId));
                int reviews = DbHelper.ScalarInt("SELECT COUNT(*) FROM reviews WHERE UserId = @id", DbHelper.Param("@id", userId));

                if (bookings == 0 && saved == 0 && reviews == 0)
                {
                    NotificationSummary = "No new notifications yet. Explore PGs to book or save your favorites!";
                    return;
                }

                NotificationSummary = string.Format(
                    "Activity Summary: {0} Booking(s) ({1} pending) | {2} Saved PG(s) | {3} Review(s).",
                    bookings, pending, saved, reviews);
            }
            catch
            {
                NotificationSummary = "No new notifications";
            }
        }

        private void LoadUserProfile()
        {
            int userId = DbHelper.ResolveUserId(Session);
            try
            {
                DataTable dt = DbHelper.GetDataTable(
                    "SELECT TOP 1 Username, Email, phone, ISNULL(address, '') AS address, gender, profilePic FROM Users WHERE UserID = @id",
                    DbHelper.Param("@id", userId));

                if (dt.Rows.Count > 0)
                {
                    DataRow r = dt.Rows[0];
                    string name = r["Username"].ToString();
                    string email = r["Email"].ToString();
                    string phone = r["phone"] != DBNull.Value ? r["phone"].ToString() : "";
                    string address = r["address"] != DBNull.Value ? r["address"].ToString() : "";
                    string gender = r["gender"] != DBNull.Value ? r["gender"].ToString() : "Male";
                    string pic = r["profilePic"] != DBNull.Value ? r["profilePic"].ToString() : "";

                    txtFullName.Text = name;
                    txtEmail.Text = email;
                    txtPhone.Text = phone;
                    txtAddress.Text = address;
                    if (ddlGender.Items.FindByValue(gender) != null) ddlGender.SelectedValue = gender;

                    lblDisplayName.Text = Server.HtmlEncode(name);
                    lblDisplayEmail.Text = Server.HtmlEncode(email);
                    lblDisplayPhone.Text = Server.HtmlEncode(phone);
                    imgAvatar.ImageUrl = (!string.IsNullOrEmpty(pic) && File.Exists(Server.MapPath(pic)))
                        ? ResolveUrl(pic) + "?v=" + DateTime.Now.Ticks
                        : ResolveUrl("~/images/user-avatar.jpg");

                    Session["UserName"] = name;
                    Session["UserEmail"] = email;
                    Session["UserPhone"] = phone;
                    Session["UserAddress"] = address;
                    Session["UserGender"] = gender;
                    Session["UserPic"] = pic;
                }
                else
                {
                    FillFromSession();
                    imgAvatar.ImageUrl = ResolveUrl("~/images/user-avatar.jpg");
                }
            }
            catch
            {
                FillFromSession();
                imgAvatar.ImageUrl = ResolveUrl("~/images/user-avatar.jpg");
            }
        }

        private void FillFromSession()
        {
            txtFullName.Text = Session["UserName"] != null ? Session["UserName"].ToString() : "";
            txtEmail.Text = Session["UserEmail"] != null ? Session["UserEmail"].ToString() : "";
            txtPhone.Text = Session["UserPhone"] != null ? Session["UserPhone"].ToString() : "";
            txtAddress.Text = Session["UserAddress"] != null ? Session["UserAddress"].ToString() : "";
            string gender = Session["UserGender"] != null ? Session["UserGender"].ToString() : "Male";
            if (ddlGender.Items.FindByValue(gender) != null) ddlGender.SelectedValue = gender;
            lblDisplayName.Text = Server.HtmlEncode(txtFullName.Text);
            lblDisplayEmail.Text = Server.HtmlEncode(txtEmail.Text);
            lblDisplayPhone.Text = Server.HtmlEncode(txtPhone.Text);
        }

        protected void btnUploadPhoto_Click(object sender, EventArgs e)
        {
            if (!fuPhoto.HasFile)
            {
                ShowInfoMessage("Please select a photo first.", "alert-box alert-danger");
                return;
            }
            string fileExt = Path.GetExtension(fuPhoto.FileName).ToLower();
            if (fileExt != ".jpg" && fileExt != ".jpeg" && fileExt != ".png" && fileExt != ".gif")
            {
                ShowInfoMessage("Only jpg, png, or gif images are allowed.", "alert-box alert-danger");
                return;
            }
            if (fuPhoto.FileBytes.Length > 2 * 1024 * 1024)
            {
                ShowInfoMessage("Photo must be smaller than 2 MB.", "alert-box alert-danger");
                return;
            }

            int userId = DbHelper.ResolveUserId(Session);
            if (userId == 0)
            {
                ShowInfoMessage("Session expired. Please log in again.", "alert-box alert-danger");
                return;
            }

            try
            {
                string fileName = "profile_" + userId + "_" + DateTime.Now.ToString("yyyyMMddHHmmss") + fileExt;
                string folder = Server.MapPath("~/images/profile/");
                if (!Directory.Exists(folder)) Directory.CreateDirectory(folder);

                string oldPic = Session["UserPic"] != null ? Session["UserPic"].ToString() : "";
                if (!string.IsNullOrEmpty(oldPic) && File.Exists(Server.MapPath(oldPic)))
                    File.Delete(Server.MapPath(oldPic));

                fuPhoto.SaveAs(Path.Combine(folder, fileName));
                string relativeUrl = "~/images/profile/" + fileName;

                DbHelper.Execute("UPDATE Users SET profilePic = @pic WHERE UserID = @id",
                    DbHelper.Param("@pic", relativeUrl),
                    DbHelper.Param("@id", userId));

                Session["UserPic"] = relativeUrl;
                imgAvatar.ImageUrl = ResolveUrl(relativeUrl) + "?v=" + DateTime.Now.Ticks;

                ShowInfoMessage("✓ Profile photo updated successfully!", "alert-box alert-success");
                UiHelper.ShowToast(this, "Photo Saved", "Your profile photo has been updated.", "success");
            }
            catch (Exception ex)
            {
                ShowInfoMessage("Error saving photo: " + ex.Message, "alert-box alert-danger");
            }
        }

        protected void btnUpdateInfo_Click(object sender, EventArgs e)
        {
            string name = txtFullName.Text.Trim();
            string phone = txtPhone.Text.Trim();
            string gender = ddlGender.SelectedValue;
            string address = txtAddress.Text.Trim();

            if (string.IsNullOrEmpty(name) || string.IsNullOrEmpty(phone))
            {
                ShowInfoMessage("Please fill in Full Name and Phone Number.", "alert-box alert-danger");
                return;
            }

            try
            {
                int rows = DbHelper.Execute(
                    "UPDATE Users SET Username = @name, phone = @phone, gender = @gender, address = @address WHERE UserID = @id",
                    DbHelper.Param("@name", name),
                    DbHelper.Param("@phone", phone),
                    DbHelper.Param("@gender", gender),
                    DbHelper.Param("@address", address),
                    DbHelper.Param("@id", DbHelper.ResolveUserId(Session)));

                if (rows > 0)
                {
                    Session["UserName"] = name;
                    Session["UserPhone"] = phone;
                    Session["UserGender"] = gender;
                    Session["UserAddress"] = address;
                    lblDisplayName.Text = Server.HtmlEncode(name);
                    lblDisplayPhone.Text = Server.HtmlEncode(phone);

                    ShowInfoMessage("✓ Profile updated successfully!", "alert-box alert-success");
                    UiHelper.ShowToast(this, "Profile Updated", "Your information has been saved.", "success");
                }
                else
                {
                    ShowInfoMessage("No changes were saved. Please try again.", "alert-box alert-danger");
                }
            }
            catch (Exception ex)
            {
                ShowInfoMessage("Database Error: " + ex.Message, "alert-box alert-danger");
            }
        }

        protected void btnUpdatePassword_Click(object sender, EventArgs e)
        {
            string currentPass = txtCurrentPassword.Text.Trim();
            string newPass = txtNewPassword.Text.Trim();
            string confirmPass = txtConfirmPassword.Text.Trim();

            if (string.IsNullOrEmpty(currentPass) || string.IsNullOrEmpty(newPass) || string.IsNullOrEmpty(confirmPass))
            {
                ShowPassMessage("Please fill in all three password fields.", "alert-box alert-danger");
                return;
            }
            if (newPass.Length < 8)
            {
                ShowPassMessage("New password must be at least 8 characters long.", "alert-box alert-danger");
                return;
            }
            if (newPass != confirmPass)
            {
                ShowPassMessage("New password and Confirm password do not match.", "alert-box alert-danger");
                return;
            }
            if (newPass == currentPass)
            {
                ShowPassMessage("New password must be different from current password.", "alert-box alert-danger");
                return;
            }

            int userId = DbHelper.ResolveUserId(Session);
            try
            {
                string dbPass = DbHelper.ScalarString("SELECT TOP 1 password FROM Users WHERE UserID = @id", DbHelper.Param("@id", userId));
                bool matches = string.Equals(currentPass, dbPass, StringComparison.Ordinal) || PasswordHelper.Verify(currentPass, dbPass);
                if (!matches)
                {
                    ShowPassMessage("Current password is incorrect. Please try again.", "alert-box alert-danger");
                    UiHelper.ShowToast(this, "Wrong Password", "Current password is incorrect.", "error");
                    return;
                }

                DbHelper.Execute("UPDATE Users SET password = @newpass WHERE UserID = @id",
                    DbHelper.Param("@newpass", PasswordHelper.Hash(newPass)),
                    DbHelper.Param("@id", userId));

                txtCurrentPassword.Text = string.Empty;
                txtNewPassword.Text = string.Empty;
                txtConfirmPassword.Text = string.Empty;

                ShowPassMessage("✓ Password changed successfully!", "alert-box alert-success");
                UiHelper.ShowToast(this, "Password Changed", "Your password has been updated.", "success");
            }
            catch (Exception ex)
            {
                ShowPassMessage("Database Error: " + ex.Message, "alert-box alert-danger");
            }
        }

        private void ShowInfoMessage(string message, string cssClass)
        {
            lblInfoMsg.Text = message;
            lblInfoMsg.CssClass = cssClass;
            lblInfoMsg.Visible = true;
        }

        private void ShowPassMessage(string message, string cssClass)
        {
            lblPassMsg.Text = message;
            lblPassMsg.CssClass = cssClass;
            lblPassMsg.Visible = true;
        }
    }
}
