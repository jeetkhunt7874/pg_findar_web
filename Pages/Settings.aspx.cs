using System;
using System.Data.SqlClient;
using System.IO;
using System.Web.UI;

// -------------------------------------------------------
// Settings.aspx.cs  —  User Settings Page (Beginner-friendly)
//
// Features:
//   1. Dark Mode toggle (managed by JavaScript + LocalStorage + CSS)
//   2. Account Deletion: permanently deletes user and all related records from DB
// -------------------------------------------------------

namespace pg_findar.Pages
{
    public partial class Settings : System.Web.UI.Page
    {
        // Connection string to PG_Finder_DB database (from Web.config)
        private string connStr = System.Configuration.ConfigurationManager
                                    .ConnectionStrings["PgFindarDB"].ConnectionString;

        // ============================================================
        // Page_Load: runs every time the page opens
        // ============================================================
        protected void Page_Load(object sender, EventArgs e)
        {
            // If user is not logged in, redirect to login page
            if (Session["IsLoggedIn"] == null || !(bool)Session["IsLoggedIn"])
            {
                Response.Redirect("~/Pages/Login.aspx");
                return;
            }
        }

        // ============================================================
        // btnDeleteAccount_Click: Permanently deletes the user's account
        // ============================================================
        protected void btnDeleteAccount_Click(object sender, EventArgs e)
        {
            // Get current logged-in user ID from session
            int userId = Session["UserID"] != null ? Convert.ToInt32(Session["UserID"]) : 0;

            if (userId == 0)
            {
                Response.Redirect("~/Pages/Login.aspx");
                return;
            }

            try
            {
                using (SqlConnection con = new SqlConnection(connStr))
                {
                    con.Open();

                    // Step 1: Check if user has an uploaded profile photo, to delete from disk
                    string oldPic = "";
                    string getPicSql = "SELECT profilePic FROM Users WHERE UserID = @id";
                    using (SqlCommand cmdPic = new SqlCommand(getPicSql, con))
                    {
                        cmdPic.Parameters.AddWithValue("@id", userId);
                        object result = cmdPic.ExecuteScalar();
                        if (result != null && result != DBNull.Value)
                        {
                            oldPic = result.ToString();
                        }
                    }

                    // Step 2: Delete from child tables in order to avoid Foreign Key constraint errors
                    
                    // A. Delete Payments (linked to user's bookings or user)
                    string delPayments = "DELETE FROM payments WHERE UserId = @id OR BookingId IN (SELECT BookingId FROM booking WHERE UserId = @id)";
                    using (SqlCommand cmd = new SqlCommand(delPayments, con))
                    {
                        cmd.Parameters.AddWithValue("@id", userId);
                        cmd.ExecuteNonQuery();
                    }

                    // B. Delete Bookings
                    string delBookings = "DELETE FROM booking WHERE UserId = @id";
                    using (SqlCommand cmd = new SqlCommand(delBookings, con))
                    {
                        cmd.Parameters.AddWithValue("@id", userId);
                        cmd.ExecuteNonQuery();
                    }

                    // C. Delete Reviews written by this user
                    string delReviews = "DELETE FROM reviews WHERE UserId = @id";
                    using (SqlCommand cmd = new SqlCommand(delReviews, con))
                    {
                        cmd.Parameters.AddWithValue("@id", userId);
                        cmd.ExecuteNonQuery();
                    }

                    // D. Delete Saved PGs (Favorites)
                    string delSaved = "DELETE FROM SavedPGs WHERE UserId = @id";
                    using (SqlCommand cmd = new SqlCommand(delSaved, con))
                    {
                        cmd.Parameters.AddWithValue("@id", userId);
                        cmd.ExecuteNonQuery();
                    }

                    // F. Finally, Delete the User account from Users table
                    string delUser = "DELETE FROM Users WHERE UserID = @id";
                    using (SqlCommand cmd = new SqlCommand(delUser, con))
                    {
                        cmd.Parameters.AddWithValue("@id", userId);
                        cmd.ExecuteNonQuery();
                    }

                    con.Close();

                    // Step 3: Delete profile picture file from disk if it was a custom upload
                    if (!string.IsNullOrEmpty(oldPic) && oldPic.Contains("profile_"))
                    {
                        try
                        {
                            string fullPath = Server.MapPath(oldPic);
                            if (File.Exists(fullPath))
                            {
                                File.Delete(fullPath);
                            }
                        }
                        catch
                        {
                            // Ignore file deletion error
                        }
                    }
                }

                // Step 4: Clear all session data (log user out completely)
                Session.Clear();
                Session.Abandon();

                // Step 5: Redirect to Login page
                Response.Redirect("~/Pages/Login.aspx");
            }
            catch (Exception ex)
            {
                lblStatusMessage.Text = "Could not delete account. Error: " + ex.Message;
                lblStatusMessage.CssClass = "alert-box alert-danger";
                lblStatusMessage.Visible = true;
            }
        }
    }
}
