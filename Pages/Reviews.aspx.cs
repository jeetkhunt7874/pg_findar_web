using System;
using System.Data;
using System.Data.SqlClient;
using System.Web.UI.WebControls;
using pg_findar.Helpers;

// -------------------------------------------------------
// Reviews.aspx.cs  —  My Reviews Page (Beginner-friendly)
//
// Features:
//   1. Load all reviews written by the logged-in user from database
//   2. Edit review: updates rating & comment in the database
//   3. Delete review: permanently removes review from database
// -------------------------------------------------------

namespace pg_findar.Pages
{
    public partial class Reviews : System.Web.UI.Page
    {
        // Database connection string from Web.config (PG_Finder_DB database)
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

            // Load reviews only on first page load (not after a button click)
            if (!IsPostBack)
            {
                LoadMyReviews();
            }
        }

        // ============================================================
        // LoadMyReviews: reads the user's reviews from the database
        // ============================================================
        private void LoadMyReviews()
        {
            // Get current logged-in user ID from session
            int userId = Session["UserID"] != null ? Convert.ToInt32(Session["UserID"]) : 0;

            if (userId == 0)
            {
                lblNoReviews.Visible = true;
                rptReviews.Visible   = false;
                return;
            }

            try
            {
                SqlConnection con = new SqlConnection(connStr);
                con.Open();

                // Select reviews written by this user, joined with pgs table to get PGName
                string sql = @"
                    SELECT 
                        r.ReviewId,
                        r.UserId,
                        r.PGId,
                        ISNULL(p.PGName, 'PG Accommodation') AS PGName,
                        r.Rating,
                        r.ReviewComment,
                        r.ReviewDate
                    FROM reviews r
                    LEFT JOIN pgs p ON p.PGId = r.PGId
                    WHERE r.UserId = @userId
                    ORDER BY r.ReviewDate DESC";

                SqlCommand cmd = new SqlCommand(sql, con);
                cmd.Parameters.AddWithValue("@userId", userId);

                // Use DataTable to store results — easily bound to Repeater
                DataTable dt = new DataTable();
                SqlDataAdapter da = new SqlDataAdapter(cmd);
                da.Fill(dt);
                con.Close();

                if (dt.Rows.Count == 0)
                {
                    // No reviews yet — show empty message
                    lblNoReviews.Visible = true;
                    rptReviews.Visible   = false;
                }
                else
                {
                    // Bind data to Repeater
                    rptReviews.DataSource = dt;
                    rptReviews.DataBind();
                    rptReviews.Visible   = true;
                    lblNoReviews.Visible = false;
                }
            }
            catch (Exception ex)
            {
                lblReviewStatus.Text = "Error loading reviews: " + ex.Message;
                lblReviewStatus.CssClass = "alert-box alert-danger";
                lblReviewStatus.Visible = true;
            }
        }

        // ============================================================
        // rptReviews_ItemCommand: handles clicks on buttons inside Repeater
        // (Delete button)
        // ============================================================
        protected void rptReviews_ItemCommand(object source, RepeaterCommandEventArgs e)
        {
            // ---- DELETE REVIEW BUTTON CLICKED ----
            if (e.CommandName == "DeleteReview")
            {
                int reviewId = Convert.ToInt32(e.CommandArgument.ToString());
                DeleteReview(reviewId);
            }
        }

        // ============================================================
        // DeleteReview: permanently deletes a review from the database
        // ============================================================
        private void DeleteReview(int reviewId)
        {
            int userId = Session["UserID"] != null ? Convert.ToInt32(Session["UserID"]) : 0;

            try
            {
                SqlConnection con = new SqlConnection(connStr);
                con.Open();

                // Delete query matching ReviewId and UserId (security: only own reviews)
                string sql = "DELETE FROM reviews WHERE ReviewId = @reviewId AND UserId = @userId";
                SqlCommand cmd = new SqlCommand(sql, con);
                cmd.Parameters.AddWithValue("@reviewId", reviewId);
                cmd.Parameters.AddWithValue("@userId",   userId);
                int rowsDeleted = cmd.ExecuteNonQuery();
                con.Close();

                if (rowsDeleted > 0)
                {
                    UiHelper.ShowToast(this, "Review Deleted", "Your review was permanently deleted.", "success");
                    lblReviewStatus.Text = "✓ Review deleted successfully.";
                    lblReviewStatus.CssClass = "alert-box alert-success";
                    lblReviewStatus.Visible = true;
                }

                // Refresh the reviews list
                LoadMyReviews();
            }
            catch (Exception ex)
            {
                UiHelper.ShowToast(this, "Error", "Error deleting review: " + ex.Message, "error");
            }
        }

        // ============================================================
        // btnSaveEditReview_Click: updates rating & comment in the database
        // ============================================================
        protected void btnSaveEditReview_Click(object sender, EventArgs e)
        {
            int userId = Session["UserID"] != null ? Convert.ToInt32(Session["UserID"]) : 0;

            // Get ReviewId from hidden field
            int reviewId = 0;
            int.TryParse(hfEditReviewId.Value, out reviewId);

            // Get Rating (1 to 5)
            int rating = 5;
            int.TryParse(hfEditRating.Value, out rating);
            if (rating < 1) rating = 1;
            if (rating > 5) rating = 5;

            // Get updated comment
            string comment = txtEditComment.Text.Trim();

            if (reviewId == 0)
            {
                UiHelper.ShowToast(this, "Error", "Invalid review selected.", "error");
                return;
            }

            if (string.IsNullOrEmpty(comment))
            {
                UiHelper.ShowToast(this, "Warning", "Please enter your review text.", "warning");
                return;
            }

            try
            {
                SqlConnection con = new SqlConnection(connStr);
                con.Open();

                // Update Rating and ReviewComment in reviews table
                string sql = "UPDATE reviews SET Rating = @rating, ReviewComment = @comment WHERE ReviewId = @reviewId AND UserId = @userId";
                SqlCommand cmd = new SqlCommand(sql, con);
                cmd.Parameters.AddWithValue("@rating",   rating);
                cmd.Parameters.AddWithValue("@comment",  comment);
                cmd.Parameters.AddWithValue("@reviewId", reviewId);
                cmd.Parameters.AddWithValue("@userId",   userId);
                int rowsUpdated = cmd.ExecuteNonQuery();
                con.Close();

                if (rowsUpdated > 0)
                {
                    UiHelper.ShowToast(this, "Review Updated", "Your review changes have been saved.", "success");
                    lblReviewStatus.Text = "✓ Review updated successfully.";
                    lblReviewStatus.CssClass = "alert-box alert-success";
                    lblReviewStatus.Visible = true;
                }

                // Refresh the reviews list
                LoadMyReviews();
            }
            catch (Exception ex)
            {
                UiHelper.ShowToast(this, "Error", "Error updating review: " + ex.Message, "error");
            }
        }

        // ============================================================
        // Helper: formats review date nicely (e.g. "12 Oct 2024")
        // ============================================================
        protected string FormatDate(object dateValue)
        {
            if (dateValue == null || dateValue == DBNull.Value)
                return "N/A";

            DateTime dt;
            if (DateTime.TryParse(dateValue.ToString(), out dt))
                return dt.ToString("MMM dd, yyyy"); // e.g. Oct 12, 2023

            return dateValue.ToString();
        }

        // ============================================================
        // Helper: returns the image URL for the PG based on its name
        // ============================================================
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
