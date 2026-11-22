namespace pg_findar.Pages
{
    public partial class Reviews
    {
        // Status label for feedback
        protected global::System.Web.UI.WebControls.Label lblReviewStatus;

        // "No reviews" label
        protected global::System.Web.UI.WebControls.Label lblNoReviews;

        // Repeater for dynamic review cards
        protected global::System.Web.UI.WebControls.Repeater rptReviews;

        // Edit Modal controls
        protected global::System.Web.UI.WebControls.HiddenField hfEditReviewId;
        protected global::System.Web.UI.WebControls.HiddenField hfEditRating;
        protected global::System.Web.UI.WebControls.TextBox txtEditComment;
        protected global::System.Web.UI.WebControls.Button btnSaveEditReview;
    }
}
