using System;
using System.Web.UI;

namespace pg_findar.Pages
{
    public partial class MyBookings : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                // Can load user bookings from database or session
            }
        }

        // Event handler to cancel pending booking
        protected void btnCancelBooking_Click(object sender, EventArgs e)
        {
            // Simple low-level action: hide the pending booking
            pnlBookingPending.Visible = false;
        }

        // Event handler to submit review
        protected void btnSubmitReview_Click(object sender, EventArgs e)
        {
            // Reset textarea and rating
            txtReviewContent.Text = string.Empty;
            hfRating.Value = "4";
        }
    }
}
