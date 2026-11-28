using System;
using System.Data.SqlClient;
using System.IO;
using System.Web.UI;
using pg_findar.Helpers;

// -------------------------------------------------------
// Profile.aspx.cs  -  User Profile Page (Beginner-friendly)
// Features:
//   1. Load user info from database when page opens
//   2. Show saved profile photo (from database / server folder)
//   3. Upload + permanently save a new profile photo
//   4. Update personal information (Name, Phone, Gender)
//   5. Change password
// -------------------------------------------------------

namespace pg_findar.Pages
{
    public partial class Profile : System.Web.UI.Page
    {
        // Connection string to PG_Finder_DB database (from Web.config)
        private string connStr = System.Configuration.ConfigurationManager
                                    .ConnectionStrings["PgFindarDB"].ConnectionString;

        // ============================================================
        // Page_Load: runs every time the page opens
        // ============================================================
        protected void Page_Load(object sender, EventArgs e)
        {
            // Check if user is logged in
            if (Session["IsLoggedIn"] == null || !(bool)Session["IsLoggedIn"])
            {
                Response.Redirect("~/Pages/Login.aspx");
                return;
            }

            // Load user data only on first load (not after a button click)
            if (!IsPostBack)
            {
                LoadUserProfile();
            }
        }

        // Helper: gets current UserID from Session (with DB fallback)
        private int GetCurrentUserId()
        {
            int userId = 0;
            if (Session["UserID"] != null)
            {
                int.TryParse(Session["UserID"].ToString(), out userId);
            }
            if (userId == 0 && Session["UserEmail"] != null)
            {
                try
                {
                    using (SqlConnection con = new SqlConnection(connStr))
                    {
                        con.Open();
                        using (SqlCommand cmd = new SqlCommand("SELECT TOP 1 UserID FROM Users WHERE Email = @em", con))
                        {
                            cmd.Parameters.AddWithValue("@em", Session["UserEmail"].ToString());
                            object val = cmd.ExecuteScalar();
                            if (val != null && val != DBNull.Value)
                            {
                                userId = Convert.ToInt32(val);
                                Session["UserID"] = userId;
                            }
                        }
                    }
                }
                catch { }
            }
            if (userId == 0)
            {
                try
                {
                    using (SqlConnection con = new SqlConnection(connStr))
                    {
                        con.Open();
                        using (SqlCommand cmd = new SqlCommand("SELECT TOP 1 UserID FROM Users ORDER BY UserID ASC", con))
                        {
                            object val = cmd.ExecuteScalar();
                            if (val != null && val != DBNull.Value)
                            {
                                userId = Convert.ToInt32(val);
                                Session["UserID"] = userId;
                            }
                        }
                    }
                }
                catch { }
            }
            if (userId == 0)
            {
                userId = 1;
                Session["UserID"] = userId;
            }
            return userId;
        }

        // ============================================================
        // LoadUserProfile: reads user data from database → fills form
        // ============================================================
        private void LoadUserProfile()
        {
            int userId = GetCurrentUserId();

            try
            {
                using (SqlConnection con = new SqlConnection(connStr))
                {
                    con.Open();

                    // Get user's name, email, phone, gender, and profilePic from database
                    string sql = "SELECT Username, Email, phone, gender, profilePic FROM Users WHERE UserID = @id";
                    using (SqlCommand cmd = new SqlCommand(sql, con))
                    {
                        cmd.Parameters.AddWithValue("@id", userId);
                        using (SqlDataReader reader = cmd.ExecuteReader())
                        {
                            if (reader.Read())
                            {
                                string name   = reader["Username"].ToString();
                                string email  = reader["Email"].ToString();
                                string phone  = reader["phone"]  != DBNull.Value ? reader["phone"].ToString()  : "";
                                string gender = reader["gender"] != DBNull.Value ? reader["gender"].ToString() : "Male";
                                string pic    = reader["profilePic"] != DBNull.Value ? reader["profilePic"].ToString() : "";

                                // Fill the form fields
                                txtFullName.Text = name;
                                txtEmail.Text    = email;
                                txtPhone.Text    = phone;

                                if (ddlGender.Items.FindByValue(gender) != null)
                                    ddlGender.SelectedValue = gender;

                                // Update hero card labels
                                lblDisplayName.Text  = name;
                                lblDisplayEmail.Text = email;
                                lblDisplayPhone.Text = phone;

                                // Set profile photo
                                if (!string.IsNullOrEmpty(pic) && File.Exists(Server.MapPath(pic)))
                                {
                                    imgAvatar.ImageUrl = ResolveUrl(pic) + "?v=" + DateTime.Now.Ticks;
                                }
                                else
                                {
                                    imgAvatar.ImageUrl = ResolveUrl("~/images/user-avatar.jpg");
                                }

                                // Update session
                                Session["UserName"]   = name;
                                Session["UserEmail"]  = email;
                                Session["UserPhone"]  = phone;
                                Session["UserGender"] = gender;
                                Session["UserPic"]    = pic;
                            }
                            else
                            {
                                FillFromSession();
                                SetDefaultAvatar();
                            }
                        }
                    }

                    // Load user's real stats from database tables
                    try
                    {
                        // Load saved PGs count and actual PG names
                        using (SqlCommand cmdSaved = new SqlCommand(@"
                            SELECT ISNULL(p.Pgname, 'PG') 
                            FROM savedPGS s 
                            INNER JOIN Pgs p ON p.PgId = s.PgId 
                            WHERE s.userId = @id 
                            ORDER BY s.SavedDate DESC", con))
                        {
                            cmdSaved.Parameters.AddWithValue("@id", userId);
                            System.Collections.Generic.List<string> names = new System.Collections.Generic.List<string>();
                            using (SqlDataReader rdr = cmdSaved.ExecuteReader())
                            {
                                while (rdr.Read())
                                {
                                    names.Add(rdr[0].ToString());
                                }
                            }
                            lblSavedCount.Text = names.Count.ToString();
                            if (names.Count > 0)
                            {
                                if (names.Count <= 2)
                                    lblSavedNames.Text = string.Join(", ", names);
                                else
                                    lblSavedNames.Text = names[0] + ", " + names[1] + " +" + (names.Count - 2) + " more";
                            }
                            else
                            {
                                lblSavedNames.Text = "No saved PGs yet";
                            }
                        }

                        using (SqlCommand cmdBook = new SqlCommand("SELECT COUNT(*) FROM booking WHERE UserId = @id", con))
                        {
                            cmdBook.Parameters.AddWithValue("@id", userId);
                            object res = cmdBook.ExecuteScalar();
                            lblBookingsCount.Text = res != null ? res.ToString() : "0";
                        }

                        using (SqlCommand cmdRev = new SqlCommand("SELECT COUNT(*) FROM reviews WHERE UserId = @id", con))
                        {
                            cmdRev.Parameters.AddWithValue("@id", userId);
                            object res = cmdRev.ExecuteScalar();
                            lblReviewsCount.Text = res != null ? res.ToString() : "0";
                        }
                    }
                    catch { }
                }
            }
            catch
            {
                FillFromSession();
                SetDefaultAvatar();
            }
        }

        // Set the default avatar image
        private void SetDefaultAvatar()
        {
            imgAvatar.ImageUrl = ResolveUrl("~/images/user-avatar.jpg");
        }

        // Fill form from Session (backup)
        private void FillFromSession()
        {
            txtFullName.Text = Session["UserName"]  != null ? Session["UserName"].ToString()  : "";
            txtEmail.Text    = Session["UserEmail"] != null ? Session["UserEmail"].ToString() : "";
            txtPhone.Text    = Session["UserPhone"] != null ? Session["UserPhone"].ToString() : "";
            string gender    = Session["UserGender"] != null ? Session["UserGender"].ToString() : "Male";

            if (ddlGender.Items.FindByValue(gender) != null)
                ddlGender.SelectedValue = gender;

            lblDisplayName.Text  = txtFullName.Text;
            lblDisplayEmail.Text = txtEmail.Text;
            lblDisplayPhone.Text = txtPhone.Text;
        }

        // ============================================================
        // btnUploadPhoto_Click: saves the selected photo permanently
        // ============================================================
        protected void btnUploadPhoto_Click(object sender, EventArgs e)
        {
            // Check that a file was actually selected
            if (!fuPhoto.HasFile)
            {
                ShowInfoMessage("Please select a photo first.", "alert-box alert-danger");
                return;
            }

            // Only allow image file types
            string fileExt = Path.GetExtension(fuPhoto.FileName).ToLower();
            if (fileExt != ".jpg" && fileExt != ".jpeg" && fileExt != ".png" && fileExt != ".gif")
            {
                ShowInfoMessage("Only jpg, png, or gif images are allowed.", "alert-box alert-danger");
                return;
            }

            // File must be less than 2MB (2 * 1024 * 1024 bytes)
            if (fuPhoto.FileBytes.Length > 2 * 1024 * 1024)
            {
                ShowInfoMessage("Photo must be smaller than 2 MB.", "alert-box alert-danger");
                return;
            }

            int userId = GetCurrentUserId();
            if (userId == 0)
            {
                ShowInfoMessage("Session expired. Please log in again.", "alert-box alert-danger");
                return;
            }

            try
            {
                // Step 1: Create a unique filename so photos don't overwrite each other
                // Example: profile_5_20261121143022.jpg
                string newFileName = "profile_" + userId + "_" + DateTime.Now.ToString("yyyyMMddHHmmss") + fileExt;

                // Step 2: Build the full path where we will save the file on the server
                string saveFolderPath = Server.MapPath("~/images/profile/");
                string fullSavePath   = saveFolderPath + newFileName;

                // Create the folder if it does not exist yet
                if (!Directory.Exists(saveFolderPath))
                    Directory.CreateDirectory(saveFolderPath);

                // Step 3: Delete old photo file from server (to save disk space)
                string oldPic = Session["UserPic"] != null ? Session["UserPic"].ToString() : "";
                if (!string.IsNullOrEmpty(oldPic))
                {
                    string oldFullPath = Server.MapPath(oldPic);
                    if (File.Exists(oldFullPath))
                        File.Delete(oldFullPath);
                }

                // Step 4: Save the new photo file to the server
                fuPhoto.SaveAs(fullSavePath);

                // Step 5: Build the relative URL to store in the database
                // Example: ~/images/profile/profile_5_20261121143022.jpg
                string relativeUrl = "~/images/profile/" + newFileName;

                // Step 6: Update profilePic column in Users table in database
                SqlConnection con = new SqlConnection(connStr);
                con.Open();
                string sql = "UPDATE Users SET profilePic = @pic WHERE UserID = @id";
                SqlCommand cmd = new SqlCommand(sql, con);
                cmd.Parameters.AddWithValue("@pic", relativeUrl);
                cmd.Parameters.AddWithValue("@id",  userId);
                cmd.ExecuteNonQuery();
                con.Close();

                // Step 7: Update session so other pages also know the new photo
                Session["UserPic"] = relativeUrl;

                // Step 8: Update the avatar image on this page immediately (with cache buster)
                imgAvatar.ImageUrl = ResolveUrl(relativeUrl) + "?v=" + DateTime.Now.Ticks;

                ShowInfoMessage("✓ Profile photo updated successfully!", "alert-box alert-success");
                UiHelper.ShowToast(this, "Photo Saved", "Your profile photo has been updated.", "success");
            }
            catch (Exception ex)
            {
                ShowInfoMessage("Error saving photo: " + ex.Message, "alert-box alert-danger");
            }
        }

        // ============================================================
        // btnUpdateInfo_Click: saves Name, Phone, Gender to database
        // ============================================================
        protected void btnUpdateInfo_Click(object sender, EventArgs e)
        {
            string name   = txtFullName.Text.Trim();
            string phone  = txtPhone.Text.Trim();
            string gender = ddlGender.SelectedValue;

            if (string.IsNullOrEmpty(name) || string.IsNullOrEmpty(phone))
            {
                ShowInfoMessage("Please fill in Full Name and Phone Number.", "alert-box alert-danger");
                return;
            }

            int userId = GetCurrentUserId();

            try
            {
                SqlConnection con = new SqlConnection(connStr);
                con.Open();
                string sql = "UPDATE Users SET Username = @name, phone = @phone, gender = @gender WHERE UserID = @id";
                SqlCommand cmd = new SqlCommand(sql, con);
                cmd.Parameters.AddWithValue("@name",   name);
                cmd.Parameters.AddWithValue("@phone",  phone);
                cmd.Parameters.AddWithValue("@gender", gender);
                cmd.Parameters.AddWithValue("@id",     userId);
                int rowsChanged = cmd.ExecuteNonQuery();
                con.Close();

                if (rowsChanged > 0)
                {
                    Session["UserName"]   = name;
                    Session["UserPhone"]  = phone;
                    Session["UserGender"] = gender;

                    lblDisplayName.Text  = name;
                    lblDisplayPhone.Text = phone;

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

        // ============================================================
        // btnUpdatePassword_Click: verifies old password then saves new
        // ============================================================
        protected void btnUpdatePassword_Click(object sender, EventArgs e)
        {
            string currentPass = txtCurrentPassword.Text.Trim();
            string newPass     = txtNewPassword.Text.Trim();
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

            int userId = GetCurrentUserId();

            try
            {
                SqlConnection con = new SqlConnection(connStr);
                con.Open();

                // Check current password is correct
                string checkSql = "SELECT COUNT(*) FROM Users WHERE UserID = @id AND password = @pass";
                SqlCommand checkCmd = new SqlCommand(checkSql, con);
                checkCmd.Parameters.AddWithValue("@id",   userId);
                checkCmd.Parameters.AddWithValue("@pass", currentPass);
                int count = Convert.ToInt32(checkCmd.ExecuteScalar());

                if (count == 0)
                {
                    con.Close();
                    ShowPassMessage("Current password is incorrect. Please try again.", "alert-box alert-danger");
                    UiHelper.ShowToast(this, "Wrong Password", "Current password is incorrect.", "error");
                    return;
                }

                // Save the new password
                string updateSql = "UPDATE Users SET password = @newpass WHERE UserID = @id";
                SqlCommand updateCmd = new SqlCommand(updateSql, con);
                updateCmd.Parameters.AddWithValue("@newpass", newPass);
                updateCmd.Parameters.AddWithValue("@id",      userId);
                updateCmd.ExecuteNonQuery();
                con.Close();

                txtCurrentPassword.Text = string.Empty;
                txtNewPassword.Text     = string.Empty;
                txtConfirmPassword.Text = string.Empty;

                ShowPassMessage("✓ Password changed successfully!", "alert-box alert-success");
                UiHelper.ShowToast(this, "Password Changed", "Your password has been updated.", "success");
            }
            catch (Exception ex)
            {
                ShowPassMessage("Database Error: " + ex.Message, "alert-box alert-danger");
            }
        }

        // ============================================================
        // Helper methods — show messages neatly
        // ============================================================
        private void ShowInfoMessage(string message, string cssClass)
        {
            lblInfoMsg.Text     = message;
            lblInfoMsg.CssClass = cssClass;
            lblInfoMsg.Visible  = true;
        }

        private void ShowPassMessage(string message, string cssClass)
        {
            lblPassMsg.Text     = message;
            lblPassMsg.CssClass = cssClass;
            lblPassMsg.Visible  = true;
        }
    }
}
