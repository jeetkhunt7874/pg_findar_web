using System;
using System.Data.SqlClient;
using System.Web;
using System.Web.UI;
using pg_findar.Data;
using pg_findar.Models;
using pg_findar.Helpers;
using DbHelper = pg_findar.Data.DbHelper;

namespace pg_findar.Pages
{
    public partial class PGDetails : System.Web.UI.Page
    {
        public string PGName = "Green Nest PG";
        public string PGLocation = "Rajkot, Gujarat";
        public string PGRent = "₹6,500";
        public string PGDescription = "Green Nest PG offers you a comfortable and peaceful living...";
        public string PGContact = "+91 9876543210";
        public string PGRating = "4.5";
        public string PGImage = "";
        public bool HasPGImage = false;

        private string connStr = System.Configuration.ConfigurationManager.ConnectionStrings["PgFindarDB"].ConnectionString;

        protected void Page_Load(object sender, EventArgs e)
        {
            // If user is not logged in, redirect to login page
            if (Session["IsLoggedIn"] == null || !(bool)Session["IsLoggedIn"])
            {
                string targetUrl = Request.RawUrl;
                Response.Redirect("~/Pages/Login.aspx?ReturnUrl=" + HttpUtility.UrlEncode(targetUrl));
                return;
            }

            // Always load PG data so variables (PGName, PGRent, PGImage) never get cleared on postback
            LoadPGData();

            // On first page load, check whether this PG is already in user's wishlist
            if (!IsPostBack)
            {
                CheckWishlistStatus();
            }
        }

        // Helper to get current PG ID from QueryString (or first available PG from database)
        private int GetCurrentPGId()
        {
            int pgId = 0;
            if (!string.IsNullOrEmpty(Request.QueryString["id"]))
            {
                int.TryParse(Request.QueryString["id"], out pgId);
            }

            if (pgId <= 0)
            {
                try
                {
                    using (SqlConnection con = new SqlConnection(connStr))
                    {
                        con.Open();
                        using (SqlCommand cmd = new SqlCommand("SELECT TOP 1 PGId FROM pgs ORDER BY PGId ASC", con))
                        {
                            object val = cmd.ExecuteScalar();
                            if (val != null && val != DBNull.Value)
                            {
                                pgId = Convert.ToInt32(val);
                            }
                        }
                    }
                }
                catch { pgId = 1; }
            }

            return pgId > 0 ? pgId : 1;
        }

        // Helper to get current User ID from Session (with DB lookup fallback)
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
            return userId > 0 ? userId : 1;
        }

        // Check if the logged-in user already saved this PG to their wishlist
        private void CheckWishlistStatus()
        {
            int userId = GetCurrentUserId();
            int pgId = GetCurrentPGId();

            if (userId == 0 || pgId == 0) return;

            try
            {
                using (SqlConnection con = new SqlConnection(connStr))
                {
                    con.Open();
                    string sql = "SELECT COUNT(*) FROM SavedPGs WHERE UserId = @u AND PGId = @p";
                    using (SqlCommand cmd = new SqlCommand(sql, con))
                    {
                        cmd.Parameters.AddWithValue("@u", userId);
                        cmd.Parameters.AddWithValue("@p", pgId);
                        int count = Convert.ToInt32(cmd.ExecuteScalar());

                        if (count > 0)
                        {
                            btnSaveWishlist.Text = "❤️ Saved in Wishlist";
                            btnSaveWishlist.CssClass = "btn-contact-owner saved-wishlist";
                        }
                        else
                        {
                            btnSaveWishlist.Text = "🤍 Save to Wishlist";
                            btnSaveWishlist.CssClass = "btn-contact-owner";
                        }
                    }
                }
            }
            catch { }
        }

        private void LoadPGData()
        {
            int pgId = GetCurrentPGId();

            try
            {
                using (SqlConnection con = new SqlConnection(connStr))
                {
                    con.Open();
                    // 1. Fetch PG details from pgs table
                    string query = "SELECT PGName, City, Address, MonthlyRent, ContactPhone, Description, Rating FROM pgs WHERE PGId = @id";
                    using (SqlCommand cmd = new SqlCommand(query, con))
                    {
                        cmd.Parameters.AddWithValue("@id", pgId);
                        using (SqlDataReader reader = cmd.ExecuteReader())
                        {
                            if (reader.Read())
                            {
                                PGName = reader["PGName"] != DBNull.Value ? reader["PGName"].ToString() : "Green Nest PG";
                                string city = reader["City"] != DBNull.Value ? reader["City"].ToString() : "Rajkot";
                                string address = reader["Address"] != DBNull.Value ? reader["Address"].ToString() : "Gujarat";
                                PGLocation = city + ", " + address;
                                PGRent = "₹" + (reader["MonthlyRent"] != DBNull.Value ? Convert.ToDecimal(reader["MonthlyRent"]).ToString("N0") : "6,500");
                                PGDescription = reader["Description"] != DBNull.Value ? reader["Description"].ToString() : "";
                                PGContact = reader["ContactPhone"] != DBNull.Value ? reader["ContactPhone"].ToString() : "+91 98765 43210";
                                PGRating = reader["Rating"] != DBNull.Value ? Convert.ToDecimal(reader["Rating"]).ToString("0.0") : "4.5";
                            }
                        }
                    }

                    // 2. Resolve Image for this PG from images folder
                    string img = string.Empty;
                    string pngCandidate = "~/images/" + PGName + ".png";
                    string jpgCandidate = "~/images/" + PGName + ".jpg";
                    if (System.IO.File.Exists(Server.MapPath(pngCandidate)))
                    {
                        img = pngCandidate;
                    }
                    else if (System.IO.File.Exists(Server.MapPath(jpgCandidate)))
                    {
                        img = jpgCandidate;
                    }
                    else
                    {
                        img = "~/images/Green Nest PG.png";
                    }

                    PGImage = img;
                    HasPGImage = !string.IsNullOrWhiteSpace(img);
                }
            }
            catch
            {
                PGImage = "~/images/Green Nest PG.png";
                HasPGImage = true;
            }
        }

        // ============================================================
        // btnSaveWishlist_Click: Toggles PG in user's wishlist (SavedPGs table)
        // If not saved: saves it (INSERT)
        // If already saved: unsaves it (DELETE)
        // ============================================================
        protected void btnSaveWishlist_Click(object sender, EventArgs e)
        {
            // 1. Get logged-in user ID (using helper with session & DB fallbacks)
            int userId = GetCurrentUserId();
            int pgId = GetCurrentPGId();

            if (userId == 0 || pgId == 0) return;

            try
            {
                using (SqlConnection con = new SqlConnection(connStr))
                {
                    con.Open();

                    // 2. Check if already saved in Wishlist
                    string checkSql = "SELECT COUNT(*) FROM SavedPGs WHERE UserId = @u AND PGId = @p";
                    using (SqlCommand checkCmd = new SqlCommand(checkSql, con))
                    {
                        checkCmd.Parameters.AddWithValue("@u", userId);
                        checkCmd.Parameters.AddWithValue("@p", pgId);
                        int count = Convert.ToInt32(checkCmd.ExecuteScalar());

                        if (count > 0)
                        {
                            // 3A. Already saved -> User clicked again -> Remove from Wishlist
                            string delSql = "DELETE FROM SavedPGs WHERE UserId = @u AND PGId = @p";
                            using (SqlCommand delCmd = new SqlCommand(delSql, con))
                            {
                                delCmd.Parameters.AddWithValue("@u", userId);
                                delCmd.Parameters.AddWithValue("@p", pgId);
                                delCmd.ExecuteNonQuery();
                            }

                            btnSaveWishlist.Text = "🤍 Save to Wishlist";
                            btnSaveWishlist.CssClass = "btn-contact-owner";
                            UiHelper.ShowToast(this, "Removed from Wishlist", "This PG has been removed from your saved list.", "info");
                        }
                        else
                        {
                            // 3B. Not saved yet -> Add to Wishlist
                            string insSql = "INSERT INTO SavedPGs (UserId, PGId, SavedDate) VALUES (@u, @p, GETDATE())";
                            using (SqlCommand insCmd = new SqlCommand(insSql, con))
                            {
                                insCmd.Parameters.AddWithValue("@u", userId);
                                insCmd.Parameters.AddWithValue("@p", pgId);
                                insCmd.ExecuteNonQuery();
                            }

                            btnSaveWishlist.Text = "❤️ Saved in Wishlist";
                            btnSaveWishlist.CssClass = "btn-contact-owner saved-wishlist";
                            UiHelper.ShowToast(this, "Saved to Wishlist!", "This PG has been added to your saved list.", "success");
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                UiHelper.ShowToast(this, "Error", "Error updating wishlist: " + ex.Message, "error");
            }
        }
    }
}
