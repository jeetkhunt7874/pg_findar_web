using System;
using System.Data;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using pg_findar.Data;
using pg_findar.Helpers;

namespace pg_findar.Pages
{
    public partial class Reviews : Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            DbInitializer.EnsureReady();
            if (Session["IsLoggedIn"] == null || !(bool)Session["IsLoggedIn"])
            {
                Response.Redirect("~/Pages/Login.aspx?ReturnUrl=" + HttpUtility.UrlEncode(Request.RawUrl));
                return;
            }
            if (!IsPostBack) LoadMyReviews();
        }

        private void LoadMyReviews()
        {
            int userId = DbHelper.ResolveUserId(Session);
            try
            {
                DataTable dt = DbHelper.GetDataTable(@"
                    SELECT
                        r.ReviewId, r.UserId, r.PGId,
                        ISNULL(p.PGName, 'PG Accommodation') AS PGName,
                        r.Rating, r.ReviewComment, r.ReviewDate,
                        (SELECT TOP 1 img.ImageUrl FROM pgimages img WHERE img.PGId = r.PGId ORDER BY img.IsPrimary DESC, img.ImageId ASC) AS ImageUrl
                    FROM reviews r
                    LEFT JOIN pgs p ON p.PGId = r.PGId
                    WHERE r.UserId = @userId
                    ORDER BY r.ReviewDate DESC, r.ReviewId DESC",
                    DbHelper.Param("@userId", userId));

                rptReviews.DataSource = dt;
                rptReviews.DataBind();
                rptReviews.Visible = dt.Rows.Count > 0;
                lblNoReviews.Visible = dt.Rows.Count == 0;
            }
            catch (Exception ex)
            {
                lblReviewStatus.Text = "Error loading reviews: " + Server.HtmlEncode(ex.Message);
                lblReviewStatus.CssClass = "alert-box alert-danger";
                lblReviewStatus.Visible = true;
            }
        }

        protected void rptReviews_ItemCommand(object source, RepeaterCommandEventArgs e)
        {
            int reviewId;
            if (e.CommandName == "DeleteReview" && int.TryParse(Convert.ToString(e.CommandArgument), out reviewId))
                DeleteReview(reviewId);
        }

        private void DeleteReview(int reviewId)
        {
            int userId = DbHelper.ResolveUserId(Session);
            try
            {
                int rows = DbHelper.Execute(
                    "DELETE FROM reviews WHERE ReviewId = @reviewId AND UserId = @userId",
                    DbHelper.Param("@reviewId", reviewId),
                    DbHelper.Param("@userId", userId));

                if (rows > 0)
                {
                    UiHelper.ShowToast(this, "Review Deleted", "Your review was permanently deleted.", "success");
                    lblReviewStatus.Text = "✓ Review deleted successfully.";
                    lblReviewStatus.CssClass = "alert-box alert-success";
                    lblReviewStatus.Visible = true;
                }
                LoadMyReviews();
            }
            catch (Exception ex)
            {
                UiHelper.ShowToast(this, "Error", "Error deleting review: " + ex.Message, "error");
            }
        }

        protected void btnSaveEditReview_Click(object sender, EventArgs e)
        {
            int userId = DbHelper.ResolveUserId(Session);
            int reviewId;
            int.TryParse(hfEditReviewId.Value, out reviewId);

            int rating;
            if (!int.TryParse(hfEditRating.Value, out rating)) rating = 5;
            if (rating < 1) rating = 1;
            if (rating > 5) rating = 5;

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
                int rows = DbHelper.Execute(
                    "UPDATE reviews SET Rating = @rating, ReviewComment = @comment WHERE ReviewId = @reviewId AND UserId = @userId",
                    DbHelper.Param("@rating", rating),
                    DbHelper.Param("@comment", comment),
                    DbHelper.Param("@reviewId", reviewId),
                    DbHelper.Param("@userId", userId));

                if (rows > 0)
                {
                    UiHelper.ShowToast(this, "Review Updated", "Your review changes have been saved.", "success");
                    lblReviewStatus.Text = "✓ Review updated successfully.";
                    lblReviewStatus.CssClass = "alert-box alert-success";
                    lblReviewStatus.Visible = true;
                }
                LoadMyReviews();
            }
            catch (Exception ex)
            {
                UiHelper.ShowToast(this, "Error", "Error updating review: " + ex.Message, "error");
            }
        }

        protected string FormatDate(object dateValue) { return UiHelper.FormatDate(dateValue, "MMM dd, yyyy"); }
        public string GetPGImage(object pgNameObj) { return UiHelper.ResolvePGImage(this, pgNameObj); }
        public string GetPGImage(object pgNameObj, object imgUrlObj)
        {
            string explicitUrl = (imgUrlObj != null && imgUrlObj != DBNull.Value) ? imgUrlObj.ToString() : null;
            return UiHelper.ResolvePGImage(this, pgNameObj, explicitUrl);
        }
    }
}
