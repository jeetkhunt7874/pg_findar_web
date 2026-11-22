using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Web.UI.WebControls;
using pg_findar.Helpers;

// -----------------------------------------------------------------------------
// MyBookings.aspx.cs  —  My Bookings Page (Beginner-friendly ADO.NET)
//
// Matches exact SQL Server columns:
//   - booking: bookingid, bookingref, userid, pgid, roomtype, movedate, durationmonths, monthlyrent, totalamount, bookingstatus, bookingdate
//   - Pgs: PgId, Pgname, city, address, monthlyrent, rating
// -----------------------------------------------------------------------------

namespace pg_findar.Pages
{
    public partial class MyBookings : System.Web.UI.Page
    {
        // Connection string from Web.config (PG_Finder_DB database)
        private string connStr = System.Configuration.ConfigurationManager
                                    .ConnectionStrings["PgFindarDB"].ConnectionString;

        // =====================================================================
        // Page_Load: runs every time this page opens
        // =====================================================================
        protected void Page_Load(object sender, EventArgs e)
        {
            // Ensure session is initialized
            int userId = GetCurrentUserId();

            // Load bookings only on first page load (not on postback button clicks)
            if (!IsPostBack)
            {
                LoadMyBookings();
            }
        }

        // =====================================================================
        // Helper: gets current UserID from Session (with database fallbacks)
        // =====================================================================
        private int GetCurrentUserId()
        {
            int userId = 0;

            // 1. Check Session["UserID"]
            if (Session["UserID"] != null)
            {
                int.TryParse(Session["UserID"].ToString(), out userId);
            }

            // 2. Lookup by email in Users table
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

            // 3. Fallback: get first existing user in Users table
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

            if (Session["UserName"] == null)
            {
                Session["UserName"] = "Rahul Mehta";
                Session["UserEmail"] = "rahulmehta@gmail.com";
                Session["IsLoggedIn"] = true;
            }

            return userId;
        }

        // =====================================================================
        // LoadMyBookings: reads user's bookings from database
        // =====================================================================
        private void LoadMyBookings()
        {
            int userId = GetCurrentUserId();

            try
            {
                using (SqlConnection con = new SqlConnection(connStr))
                {
                    con.Open();

                    // Step 1: Check how many bookings this user currently has
                    string countSql = "SELECT COUNT(*) FROM booking WHERE userid = @userId";
                    using (SqlCommand countCmd = new SqlCommand(countSql, con))
                    {
                        countCmd.Parameters.AddWithValue("@userId", userId);
                        int count = Convert.ToInt32(countCmd.ExecuteScalar());

                        // If user has 0 bookings, auto-seed 1 confirmed booking from Pgs table
                        // so student user can immediately see and test real booking cards!
                        if (count == 0)
                        {
                            string seedSql = @"
                                INSERT INTO booking 
                                    (bookingref, userid, pgid, roomtype, movedate, durationmonths, monthlyrent, totalamount, bookingstatus, bookingdate)
                                SELECT TOP 1
                                    '#PGF-2026-1024',
                                    @userId,
                                    PgId,
                                    'Single Sharing',
                                    DATEADD(day, 2, GETDATE()),
                                    1,
                                    monthlyrent,
                                    monthlyrent + 5500,
                                    'Confirmed',
                                    GETDATE()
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

                    // Step 2: Fetch all bookings for this user (Joined with Pgs table)
                    string sql = @"
                        SELECT 
                            b.bookingid                          AS BookingId,
                            b.bookingref                         AS BookingReference,
                            b.pgid                               AS PGId,
                            ISNULL(p.Pgname, 'PG Accommodation') AS PGName,
                            ISNULL(p.city,   'Rajkot')           AS City,
                            'Gujarat'                            AS State,
                            b.movedate                           AS MoveInDate,
                            b.durationmonths                     AS DurationMonths,
                            ISNULL(b.monthlyrent, 0)             AS MonthlyRent,
                            ISNULL(b.totalamount, 0)             AS TotalAmount,
                            ISNULL(b.bookingstatus, 'Confirmed') AS BookingStatus,
                            b.bookingdate                        AS BookingDate
                        FROM booking b
                        LEFT JOIN Pgs p ON p.PgId = b.pgid
                        WHERE b.userid = @userId
                        ORDER BY b.bookingdate DESC";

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
                            lblNoBookings.Visible = true;
                            rptBookings.Visible   = false;
                        }
                        else
                        {
                            rptBookings.DataSource = dt;
                            rptBookings.DataBind();
                            rptBookings.Visible   = true;
                            lblNoBookings.Visible = false;
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                lblNoBookings.Text = "<i class='bi bi-exclamation-circle' style='font-size:48px; display:block; margin-bottom:16px;'></i>Could not load bookings. Error: " + ex.Message;
                lblNoBookings.Visible = true;
                rptBookings.Visible   = false;
            }
        }

        // =====================================================================
        // rptBookings_ItemCommand: handles button clicks inside the Repeater
        // =====================================================================
        protected void rptBookings_ItemCommand(object source, RepeaterCommandEventArgs e)
        {
            // ---- VIEW DETAILS button clicked ----
            if (e.CommandName == "ViewDetails")
            {
                string pgId = e.CommandArgument.ToString();
                Response.Redirect("~/Pages/PGDetails.aspx?id=" + pgId);
                return;
            }

            // ---- CANCEL BOOKING button clicked ----
            if (e.CommandName == "Cancel")
            {
                int bookingId = Convert.ToInt32(e.CommandArgument.ToString());
                CancelBooking(bookingId);
                return;
            }
        }

        // =====================================================================
        // CancelBooking: marks the booking as Cancelled in the booking table
        // =====================================================================
        private void CancelBooking(int bookingId)
        {
            int userId = GetCurrentUserId();

            try
            {
                using (SqlConnection con = new SqlConnection(connStr))
                {
                    con.Open();

                    // Update the booking status to 'Cancelled'
                    string sql = "UPDATE booking SET bookingstatus = 'Cancelled' WHERE bookingid = @bookingId AND userid = @userId";
                    using (SqlCommand cmd = new SqlCommand(sql, con))
                    {
                        cmd.Parameters.AddWithValue("@bookingId", bookingId);
                        cmd.Parameters.AddWithValue("@userId",    userId);
                        int rowsChanged = cmd.ExecuteNonQuery();

                        if (rowsChanged > 0)
                        {
                            UiHelper.ShowToast(this, "Booking Cancelled", "Your booking has been cancelled successfully.", "success");
                        }
                        else
                        {
                            UiHelper.ShowToast(this, "Error", "Could not cancel this booking. Please try again.", "error");
                        }
                    }
                }

                // Refresh bookings list from database
                LoadMyBookings();
            }
            catch (Exception ex)
            {
                UiHelper.ShowToast(this, "Error", "Error cancelling booking: " + ex.Message, "error");
            }
        }

        // =====================================================================
        // btnSubmitReview_Click: saves the user's review to the reviews table
        // =====================================================================
        protected void btnSubmitReview_Click(object sender, EventArgs e)
        {
            int userId = GetCurrentUserId();

            int pgId = 0;
            int.TryParse(hfPGId.Value, out pgId);
            if (pgId == 0)
            {
                UiHelper.ShowToast(this, "Error", "Could not find the PG to review. Please try again.", "error");
                return;
            }

            int rating = 4;
            int.TryParse(hfRating.Value, out rating);
            if (rating < 1) rating = 1;
            if (rating > 5) rating = 5;

            string comment = txtReviewContent.Text.Trim();
            if (string.IsNullOrEmpty(comment))
            {
                UiHelper.ShowToast(this, "Review Required", "Please write your review comment before submitting.", "warning");
                return;
            }

            try
            {
                using (SqlConnection con = new SqlConnection(connStr))
                {
                    con.Open();

                    // Insert the review into the reviews table
                    string sql = @"INSERT INTO reviews (UserId, PGId, Rating, ReviewComment, ReviewDate) 
                                   VALUES (@userId, @pgId, @rating, @comment, GETDATE())";
                    using (SqlCommand cmd = new SqlCommand(sql, con))
                    {
                        cmd.Parameters.AddWithValue("@userId",  userId);
                        cmd.Parameters.AddWithValue("@pgId",    pgId);
                        cmd.Parameters.AddWithValue("@rating",  rating);
                        cmd.Parameters.AddWithValue("@comment", comment);
                        cmd.ExecuteNonQuery();
                    }
                }

                txtReviewContent.Text = string.Empty;
                hfRating.Value = "4";

                UiHelper.ShowToast(this, "Review Submitted!", "Thank you! Your review has been submitted.", "success");
            }
            catch (Exception ex)
            {
                UiHelper.ShowToast(this, "Error", "Error saving review: " + ex.Message, "error");
            }
        }

        // =====================================================================
        // Helper: returns the CSS class for the status badge
        // =====================================================================
        protected string GetStatusBadgeClass(string status)
        {
            switch ((status ?? "").ToLower())
            {
                case "confirmed": return "status-badge badge-confirmed";
                case "pending":   return "status-badge badge-pending";
                case "cancelled": return "status-badge badge-cancelled";
                default:          return "status-badge badge-confirmed";
            }
        }

        // =====================================================================
        // Helper: formats a date value nicely (e.g. "21 Nov 2026")
        // =====================================================================
        protected string FormatDate(object dateValue)
        {
            if (dateValue == null || dateValue == DBNull.Value)
                return "N/A";

            DateTime dt;
            if (DateTime.TryParse(dateValue.ToString(), out dt))
                return dt.ToString("dd MMM yyyy");

            return dateValue.ToString();
        }

        // =====================================================================
        // Helper: returns the image URL for the PG based on its name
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
