namespace pg_findar.Pages
{
    public partial class MyBookings
    {
        // Hidden fields used by the Review modal
        protected global::System.Web.UI.WebControls.HiddenField hfPGId;
        protected global::System.Web.UI.WebControls.HiddenField hfPGName;
        protected global::System.Web.UI.WebControls.HiddenField hfRating;
        protected global::System.Web.UI.WebControls.HiddenField hfBookingId;

        // "No bookings" message label
        protected global::System.Web.UI.WebControls.Label lblNoBookings;

        // Repeater that shows one card per booking
        protected global::System.Web.UI.WebControls.Repeater rptBookings;

        // Review modal controls
        protected global::System.Web.UI.WebControls.TextBox txtReviewContent;
        protected global::System.Web.UI.WebControls.Button btnSubmitReview;
    }
}
