using System;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Web.UI.WebControls;
using pg_findar.Data;
using pg_findar.Helpers;

namespace pg_findar.AdminPages
{
    public partial class AdminReviews : Helpers.AdminBasePage
    {
        private const int PageSize = 6;

        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                // Step 1: Load dynamic summary stats (Total Reviews & Avg Rating)
                LoadReviewStats();

                // Step 2: Load and display all reviews from reviews table
                LoadReviews();
            }
        }

        // ============================================================
        // LoadReviewStats: fetches total review count and average rating
        // ============================================================
        private void LoadReviewStats()
        {
            try
            {
                using (SqlConnection con = new SqlConnection(DbHelper.ConnectionString))
                {
                    con.Open();

                    // Total Reviews
                    using (SqlCommand cmdTotal = new SqlCommand("SELECT COUNT(*) FROM reviews", con))
                    {
                        int total = Convert.ToInt32(cmdTotal.ExecuteScalar());
                        litTotal.Text = total.ToString("N0");
                    }

                    // Average Rating
                    using (SqlCommand cmdAvg = new SqlCommand("SELECT ISNULL(AVG(CAST(Rating AS FLOAT)), 0.0) FROM reviews", con))
                    {
                        double avg = Convert.ToDouble(cmdAvg.ExecuteScalar());
                        litAverage.Text = avg > 0 ? avg.ToString("0.0") : "0.0";
                    }
                }
            }
            catch
            {
                litTotal.Text = "0";
                litAverage.Text = "0.0";
            }
        }

        // ============================================================
        // LoadReviews: loads all reviews from database using ADO.NET
        // ============================================================
        private void LoadReviews()
        {
            try
            {
                DataTable dt = new DataTable();
                using (SqlConnection con = new SqlConnection(DbHelper.ConnectionString))
                {
                    con.Open();

                    // Query reviews joined with Users and pgs table
                    string query = @"
                        SELECT 
                            r.ReviewId AS Id,
                            r.UserId,
                            r.PGId,
                            ISNULL(u.Username, 'Tenant') AS UserName,
                            ISNULL(p.PGName, 'PG Accommodation') AS PropertyName,
                            ISNULL(r.Rating, 5) AS Rating,
                            ISNULL(r.ReviewComment, 'No comment provided.') AS Comment,
                            ISNULL(r.ReviewDate, GETDATE()) AS CreatedDate
                        FROM reviews r
                        LEFT JOIN Users u ON u.UserID = r.UserId
                        LEFT JOIN pgs p ON p.PGId = r.PGId
                        ORDER BY r.ReviewId DESC";

                    using (SqlDataAdapter da = new SqlDataAdapter(query, con))
                    {
                        da.Fill(dt);
                    }
                }

                if (dt.Rows.Count > 0)
                {
                    int totalCount = dt.Rows.Count;
                    int skip = CurrentPage * PageSize;

                    var pagedRows = dt.AsEnumerable().Skip(skip).Take(PageSize);
                    if (pagedRows.Any())
                    {
                        rptReviews.DataSource = pagedRows.CopyToDataTable();
                    }
                    else
                    {
                        CurrentPage = 0;
                        rptReviews.DataSource = dt.AsEnumerable().Take(PageSize).CopyToDataTable();
                    }

                    rptReviews.DataBind();
                    rptReviews.Visible = true;
                    pnlEmpty.Visible = false;

                    pager.Bind(CurrentPage, PageSize, totalCount, "reviews");
                }
                else
                {
                    rptReviews.Visible = false;
                    pnlEmpty.Visible = true;
                    pager.Bind(0, PageSize, 0, "reviews");
                }
            }
            catch
            {
                rptReviews.Visible = false;
                pnlEmpty.Visible = true;
                pager.Bind(0, PageSize, 0, "reviews");
            }
        }

        // ============================================================
        // Pager navigation event
        // ============================================================
        protected void pager_PageChanged(object sender, Controls.PageChangedEventArgs e)
        {
            CurrentPage = e.PageIndex;
            LoadReviews();
        }

        // ============================================================
        // Delete review action from the card's trash button
        // ============================================================
        protected void rptReviews_ItemCommand(object source, RepeaterCommandEventArgs e)
        {
            if (e.CommandName == "DeleteReview")
            {
                int reviewId = Convert.ToInt32(e.CommandArgument);
                try
                {
                    using (SqlConnection con = new SqlConnection(DbHelper.ConnectionString))
                    {
                        con.Open();
                        using (SqlCommand cmd = new SqlCommand("DELETE FROM reviews WHERE ReviewId = @id", con))
                        {
                            cmd.Parameters.AddWithValue("@id", reviewId);
                            cmd.ExecuteNonQuery();
                        }
                    }

                    UiHelper.ShowToast(this, "Review Deleted", "The review has been removed successfully.", "success");

                    LoadReviewStats();
                    LoadReviews();
                }
                catch (Exception ex)
                {
                    UiHelper.ShowToast(this, "Error", "Could not delete review: " + ex.Message, "error");
                }
            }
        }

        // ============================================================
        // Helper Methods for Formatting
        // ============================================================
        public string RenderStars(object ratingObj)
        {
            int rating = 5;
            if (ratingObj != null && int.TryParse(ratingObj.ToString(), out int r))
            {
                rating = Math.Max(1, Math.Min(5, r));
            }

            string html = "";
            for (int i = 1; i <= 5; i++)
            {
                if (i <= rating)
                    html += "<i class=\"bi bi-star-fill star-on\"></i>";
                else
                    html += "<i class=\"bi bi-star-fill star-off\"></i>";
            }
            return html;
        }

        public string GetInitials(object nameObj)
        {
            string name = nameObj != null ? nameObj.ToString() : "User";
            string[] parts = name.Trim().Split(new[] { ' ' }, StringSplitOptions.RemoveEmptyEntries);
            if (parts.Length >= 2 && parts[0].Length > 0 && parts[1].Length > 0)
                return (parts[0][0].ToString() + parts[1][0].ToString()).ToUpper();
            if (name.Length >= 2)
                return name.Substring(0, 2).ToUpper();
            return name.ToUpper();
        }

        public string GetAvatarClass(int index)
        {
            return "av-" + (index % 5);
        }
    }
}
