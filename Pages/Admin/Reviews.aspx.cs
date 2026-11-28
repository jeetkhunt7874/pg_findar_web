using System;
using System.Data;
using System.Web.UI.WebControls;
using pg_findar.Data;
using pg_findar.Helpers;

namespace pg_findar.AdminPages
{
    public partial class AdminReviews : AdminBasePage
    {
        private const int PageSize = 6;

        protected void Page_Load(object sender, EventArgs e)
        {
            DbInitializer.EnsureReady();
            if (IsPostBack) return;
            LoadReviewStats();
            LoadReviews();
            LoadMessages();
        }

        private void LoadReviewStats()
        {
            try
            {
                litTotal.Text = DbHelper.ScalarInt("SELECT COUNT(*) FROM reviews").ToString("N0");
                double avg = DbHelper.ScalarDouble("SELECT ISNULL(AVG(CAST(Rating AS FLOAT)), 0.0) FROM reviews");
                litAverage.Text = avg > 0 ? avg.ToString("0.0") : "0.0";
            }
            catch
            {
                litTotal.Text = "0";
                litAverage.Text = "0.0";
            }
        }

        private void LoadReviews()
        {
            try
            {
                DataTable dt = DbHelper.GetDataTable(@"
                    SELECT
                        r.ReviewId AS Id, r.UserId, r.PGId,
                        ISNULL(u.Username, 'Tenant') AS UserName,
                        ISNULL(p.PGName, 'PG Accommodation') AS PropertyName,
                        ISNULL(r.Rating, 5) AS Rating,
                        ISNULL(r.ReviewComment, 'No comment provided.') AS Comment,
                        ISNULL(r.ReviewDate, GETDATE()) AS CreatedDate
                    FROM reviews r
                    LEFT JOIN Users u ON u.UserID = r.UserId
                    LEFT JOIN pgs p ON p.PGId = r.PGId
                    ORDER BY r.ReviewId DESC");

                int total = dt.Rows.Count;
                if (CurrentPage * PageSize >= total && CurrentPage > 0) CurrentPage = 0;

                rptReviews.DataSource = DbHelper.SlicePage(dt, CurrentPage, PageSize);
                rptReviews.DataBind();
                rptReviews.Visible = total > 0;
                pnlEmpty.Visible = total == 0;
                pager.Bind(CurrentPage, PageSize, total, "reviews");
            }
            catch
            {
                rptReviews.Visible = false;
                pnlEmpty.Visible = true;
                pager.Bind(0, PageSize, 0, "reviews");
            }
        }

        protected void pager_PageChanged(object sender, Controls.PageChangedEventArgs e)
        {
            CurrentPage = e.PageIndex;
            LoadReviews();
        }

        protected void rptReviews_ItemCommand(object source, RepeaterCommandEventArgs e)
        {
            int reviewId;
            if (e.CommandName != "DeleteReview" || !int.TryParse(Convert.ToString(e.CommandArgument), out reviewId)) return;
            try
            {
                DbHelper.Execute("DELETE FROM reviews WHERE ReviewId = @id", DbHelper.Param("@id", reviewId));
                UiHelper.ShowToast(this, "Review Deleted", "The review has been removed successfully.", "success");
                LoadReviewStats();
                LoadReviews();
            }
            catch (Exception ex)
            {
                UiHelper.ShowToast(this, "Error", "Could not delete review: " + ex.Message, "error");
            }
        }

        public string RenderStars(object ratingObj)
        {
            int r;
            int rating = int.TryParse(Convert.ToString(ratingObj), out r) ? Math.Max(1, Math.Min(5, r)) : 5;
            return UiHelper.Stars(rating);
        }

        public string GetInitials(object nameObj) { return UiHelper.GetInitials(nameObj); }
        public string GetAvatarClass(int index) { return UiHelper.GetAvatarClass(index); }

        private void LoadMessages()
        {
            try
            {
                DataTable dt = DbHelper.GetDataTable(
                    "SELECT MessageId, FullName, Email, ISNULL(Phone, '') AS Phone, Subject, Message, CreatedAt " +
                    "FROM ContactMessages ORDER BY MessageId DESC");
                litMsgCount.Text = dt.Rows.Count.ToString("N0");
                rptMessages.DataSource = dt;
                rptMessages.DataBind();
                rptMessages.Visible = dt.Rows.Count > 0;
                pnlEmptyMessages.Visible = dt.Rows.Count == 0;
            }
            catch
            {
                litMsgCount.Text = "0";
                rptMessages.Visible = false;
                pnlEmptyMessages.Visible = true;
            }
        }

        protected void rptMessages_ItemCommand(object source, RepeaterCommandEventArgs e)
        {
            int msgId;
            if (e.CommandName != "DeleteMessage" || !int.TryParse(Convert.ToString(e.CommandArgument), out msgId)) return;
            try
            {
                DbHelper.Execute("DELETE FROM ContactMessages WHERE MessageId = @id", DbHelper.Param("@id", msgId));
                UiHelper.ShowToast(this, "Deleted", "Inquiry message deleted.", "success");
                LoadMessages();
            }
            catch (Exception ex)
            {
                UiHelper.ShowToast(this, "Error", "Could not delete message: " + ex.Message, "error");
            }
        }
    }
}
