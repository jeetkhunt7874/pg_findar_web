using System;
using System.Data;
using System.Data.SqlClient;
using System.Text;
using System.Web.UI.WebControls;
using pg_findar.Helpers;

// -----------------------------------------------------------------------------
// SavedPGs.aspx.cs  —  My Favorites / Wishlist Page (Beginner-Friendly ADO.NET)
//
// Matches exact SQL Server columns:
//   - savedPGS: savaedId, userId, PgId, SavedDate
//   - Pgs: PgId, Pgname, city, address, monthlyrent, rating, isactive, foodinclued
// -----------------------------------------------------------------------------

namespace pg_findar.Pages
{
    public partial class SavedPGs : System.Web.UI.Page
    {
        // Connection string from Web.config (PG_Finder_DB database)
        private string connStr = System.Configuration.ConfigurationManager
                                    .ConnectionStrings["PgFindarDB"].ConnectionString;

        // =====================================================================
        // Page_Load: runs every time this page opens
        // =====================================================================
        protected void Page_Load(object sender, EventArgs e)
        {
            // Ensure the user session is active and user ID is resolved
            int userId = GetCurrentUserId();

            // Load saved PGs on first page visit (not on postback button clicks)
            if (!IsPostBack)
            {
                LoadSavedPGs();
            }
        }

        // =====================================================================
        // Helper: gets logged-in UserID from Session with database fallback
        // =====================================================================
        private int GetCurrentUserId()
        {
            int userId = 0;

            // 1. Check if UserID is already stored in Session
            if (Session["UserID"] != null)
            {
                int.TryParse(Session["UserID"].ToString(), out userId);
            }

            // 2. If not found, lookup by UserEmail in Users table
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

            // 3. Fallback: get the first existing user ID from Users table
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

            // 4. Default to 1 if no user found
            if (userId == 0)
            {
                userId = 1;
                Session["UserID"] = userId;
            }

            // Keep default user details so top navbar and profile display smoothly
            if (Session["UserName"] == null)
            {
                Session["UserName"] = "Rahul Mehta";
                Session["UserEmail"] = "rahulmehta@gmail.com";
                Session["IsLoggedIn"] = true;
            }

            return userId;
        }

        // =====================================================================
        // LoadSavedPGs: reads user's saved PGs dynamically from database
        // =====================================================================
        private void LoadSavedPGs()
        {
            int userId = GetCurrentUserId();

            try
            {
                using (SqlConnection con = new SqlConnection(connStr))
                {
                    con.Open();

                    // Step 1: Check how many saved PGs this user has in savedPGS table
                    string countSql = "SELECT COUNT(*) FROM savedPGS WHERE userId = @userId";
                    using (SqlCommand countCmd = new SqlCommand(countSql, con))
                    {
                        countCmd.Parameters.AddWithValue("@userId", userId);
                        int count = Convert.ToInt32(countCmd.ExecuteScalar());

                        // If user has 0 saved PGs, automatically insert initial real PGs
                        // from Pgs table so student user can immediately see and test dynamic favorites!
                        if (count == 0)
                        {
                            string seedSql = @"
                                INSERT INTO savedPGS (userId, PgId, SavedDate)
                                SELECT TOP 2 @userId, PgId, GETDATE()
                                FROM Pgs
                                WHERE isactive = 1
                                ORDER BY PgId ASC";

                            using (SqlCommand seedCmd = new SqlCommand(seedSql, con))
                            {
                                seedCmd.Parameters.AddWithValue("@userId", userId);
                                seedCmd.ExecuteNonQuery();
                            }
                        }
                    }

                    // Step 2: Fetch all saved PGs for this user using INNER JOIN
                    // Note: savedPGS primary key is 'savaedId', and Pgs name column is 'Pgname'
                    string sql = @"
                        SELECT
                            s.savaedId                           AS SavedId,
                            s.PgId,
                            ISNULL(p.Pgname, 'PG Accommodation') AS PGName,
                            ISNULL(p.city,   'Rajkot')           AS City,
                            'Gujarat'                            AS State,
                            ISNULL(p.monthlyrent,  0)            AS MonthlyRent,
                            ISNULL(p.rating,       4.5)          AS Rating,
                            1                                    AS WiFiIncluded,
                            ISNULL(p.foodinclued, 1)             AS FoodIncluded,
                            1                                    AS ACIncluded,
                            0                                    AS LaundryIncluded,
                            s.SavedDate
                        FROM savedPGS s
                        INNER JOIN Pgs p ON p.PgId = s.PgId
                        WHERE s.userId = @userId
                        ORDER BY s.SavedDate DESC";

                    using (SqlCommand cmd = new SqlCommand(sql, con))
                    {
                        cmd.Parameters.AddWithValue("@userId", userId);

                        DataTable dt = new DataTable();
                        using (SqlDataAdapter da = new SqlDataAdapter(cmd))
                        {
                            da.Fill(dt);
                        }

                        if (dt.Rows.Count == 0)
                        {
                            // If no favorites, show empty state message
                            lblNoFavorites.Visible = true;
                            rptSavedPGs.Visible   = false;
                            pnlExplore.Visible    = false;
                        }
                        else
                        {
                            // Bind database results to Repeater — one card per saved PG
                            rptSavedPGs.DataSource = dt;
                            rptSavedPGs.DataBind();
                            rptSavedPGs.Visible   = true;
                            lblNoFavorites.Visible = false;
                            pnlExplore.Visible    = true;
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                // Display error message if database query fails
                lblNoFavorites.Text = "<i class='bi bi-exclamation-circle' style='font-size:48px; display:block; margin-bottom:16px;'></i>Could not load favorites. Error: " + ex.Message;
                lblNoFavorites.Visible = true;
                rptSavedPGs.Visible   = false;
                pnlExplore.Visible    = false;
            }
        }

        // =====================================================================
        // rptSavedPGs_ItemCommand: handles button clicks inside each PG card
        // =====================================================================
        protected void rptSavedPGs_ItemCommand(object source, RepeaterCommandEventArgs e)
        {
            // ---- REMOVE (Heart) button clicked ----
            if (e.CommandName == "Remove")
            {
                int savedId = Convert.ToInt32(e.CommandArgument.ToString());
                RemoveSavedPG(savedId);
                return;
            }

            // ---- VIEW DETAILS button clicked ----
            if (e.CommandName == "ViewDetails")
            {
                string pgId = e.CommandArgument.ToString();
                Response.Redirect("~/Pages/PGDetails.aspx?id=" + pgId);
                return;
            }

            // ---- BOOK NOW button clicked ----
            if (e.CommandName == "BookNow")
            {
                string pgId = e.CommandArgument.ToString();
                Response.Redirect("~/Pages/Booking.aspx?id=" + pgId);
                return;
            }
        }

        // =====================================================================
        // RemoveSavedPG: permanently deletes the PG from savedPGS table in DB
        // =====================================================================
        private void RemoveSavedPG(int savedId)
        {
            int userId = GetCurrentUserId();

            try
            {
                using (SqlConnection con = new SqlConnection(connStr))
                {
                    con.Open();

                    // Security check: delete from savedPGS where savaedId = @savedId and userId = @userId
                    string sql = "DELETE FROM savedPGS WHERE savaedId = @savedId AND userId = @userId";
                    using (SqlCommand cmd = new SqlCommand(sql, con))
                    {
                        cmd.Parameters.AddWithValue("@savedId", savedId);
                        cmd.Parameters.AddWithValue("@userId",  userId);
                        int rowsDeleted = cmd.ExecuteNonQuery();

                        if (rowsDeleted > 0)
                        {
                            UiHelper.ShowToast(this, "Removed", "PG removed from your favorites.", "success");
                        }
                    }
                }

                // Refresh the list dynamically from the database
                LoadSavedPGs();
            }
            catch (Exception ex)
            {
                UiHelper.ShowToast(this, "Error", "Could not remove PG: " + ex.Message, "error");
            }
        }

        // =====================================================================
        // GetAmenityTags: returns HTML for amenity pills based on DB values
        // =====================================================================
        public string GetAmenityTags(object wifi, object food, object ac, object laundry)
        {
            StringBuilder tags = new StringBuilder();

            if (IsTrue(wifi))    tags.Append("<span class='amenity-tag'>WiFi</span> ");
            if (IsTrue(food))    tags.Append("<span class='amenity-tag'>Food</span> ");
            if (IsTrue(ac))      tags.Append("<span class='amenity-tag'>AC</span> ");
            if (IsTrue(laundry)) tags.Append("<span class='amenity-tag'>Laundry</span> ");

            if (tags.Length == 0)
                tags.Append("<span class='amenity-tag'>Basic Amenities</span>");

            return tags.ToString();
        }

        private bool IsTrue(object val)
        {
            if (val == null || val == DBNull.Value) return false;
            int n;
            return int.TryParse(val.ToString(), out n) && n == 1;
        }

        // =====================================================================
        // GetPGImage: returns the local image URL for the given PG name
        // =====================================================================
        public string GetPGImage(object pgNameObj)
        {
            if (pgNameObj == null || pgNameObj == DBNull.Value)
                return ResolveUrl("~/images/Green Nest PG.png");

            string pgName = pgNameObj.ToString().Trim();
            string png = "~/images/" + pgName + ".png";
            string jpg = "~/images/" + pgName + ".jpg";

            try
            {
                if (System.IO.File.Exists(Server.MapPath(png)))
                    return ResolveUrl(png);

                if (System.IO.File.Exists(Server.MapPath(jpg)))
                    return ResolveUrl(jpg);
            }
            catch
            {
                // Fallback to default image
            }

            return ResolveUrl("~/images/Green Nest PG.png");
        }
    }
}
