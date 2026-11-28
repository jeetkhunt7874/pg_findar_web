using System;
using System.Data;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using pg_findar.Data;
using pg_findar.Helpers;

namespace pg_findar.Pages
{
    public partial class MyBookings : Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            DbInitializer.EnsureReady();
            if (Session["IsLoggedIn"] == null || !(bool)Session["IsLoggedIn"])
            {
                Response.Redirect("~/Pages/Login.aspx?ReturnUrl=" + HttpUtility.UrlEncode(Request.RawUrl));
                return;
            }
            if (!IsPostBack) LoadMyBookings();
        }

        private void LoadMyBookings()
        {
            int userId = DbHelper.ResolveUserId(Session);
            try
            {
                DataTable dt = DbHelper.GetDataTable(@"
                    SELECT
                        b.bookingid AS BookingId,
                        b.bookingref AS BookingReference,
                        b.pgid AS PGId,
                        ISNULL(p.Pgname, 'PG Accommodation') AS PGName,
                        ISNULL(NULLIF(LTRIM(RTRIM(p.Address)), ''), ISNULL(p.city, 'Rajkot')) AS DisplayLocation,
                        b.movedate AS MoveInDate,
                        b.durationmonths AS DurationMonths,
                        ISNULL(b.monthlyrent, 0) AS MonthlyRent,
                        ISNULL(b.totalamount, 0) AS TotalAmount,
                        ISNULL(b.bookingstatus, 'Confirmed') AS BookingStatus,
                        b.bookingdate AS BookingDate,
                        (SELECT TOP 1 img.ImageUrl FROM pgimages img WHERE img.PGId = b.pgid ORDER BY img.IsPrimary DESC, img.ImageId ASC) AS ImageUrl
                    FROM booking b
                    LEFT JOIN Pgs p ON p.PgId = b.pgid
                    WHERE b.userid = @userId
                    ORDER BY b.bookingdate DESC, b.bookingid DESC",
                    DbHelper.Param("@userId", userId));

                rptBookings.DataSource = dt;
                rptBookings.DataBind();
                rptBookings.Visible = dt.Rows.Count > 0;
                lblNoBookings.Visible = dt.Rows.Count == 0;
            }
            catch (Exception ex)
            {
                lblNoBookings.Text = "<i class='bi bi-exclamation-circle' style='font-size:48px; display:block; margin-bottom:16px;'></i>Could not load bookings. Error: " + Server.HtmlEncode(ex.Message);
                lblNoBookings.Visible = true;
                rptBookings.Visible = false;
            }
        }

        protected void rptBookings_ItemCommand(object source, RepeaterCommandEventArgs e)
        {
            if (e.CommandName == "ViewDetails")
            {
                Response.Redirect("~/Pages/PGDetails.aspx?id=" + e.CommandArgument);
            }
            else if (e.CommandName == "Cancel")
            {
                int bookingId;
                if (int.TryParse(Convert.ToString(e.CommandArgument), out bookingId))
                    CancelBooking(bookingId);
            }
        }

        private void CancelBooking(int bookingId)
        {
            int userId = DbHelper.ResolveUserId(Session);
            try
            {
                int rows = DbHelper.Execute(
                    "UPDATE booking SET bookingstatus = 'Cancelled' WHERE bookingid = @bookingId AND userid = @userId",
                    DbHelper.Param("@bookingId", bookingId),
                    DbHelper.Param("@userId", userId));

                if (rows > 0)
                    UiHelper.ShowToast(this, "Booking Cancelled", "Your booking has been cancelled successfully.", "success");
                else
                    UiHelper.ShowToast(this, "Error", "Could not cancel this booking. Please try again.", "error");

                LoadMyBookings();
            }
            catch (Exception ex)
            {
                UiHelper.ShowToast(this, "Error", "Error cancelling booking: " + ex.Message, "error");
            }
        }

        protected void btnSubmitReview_Click(object sender, EventArgs e)
        {
            int userId = DbHelper.ResolveUserId(Session);
            int pgId;
            int.TryParse(hfPGId.Value, out pgId);
            if (pgId == 0)
            {
                UiHelper.ShowToast(this, "Error", "Could not find the PG to review. Please try again.", "error");
                return;
            }

            int rating;
            if (!int.TryParse(hfRating.Value, out rating)) rating = 4;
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
                DbHelper.Execute(
                    "INSERT INTO reviews (UserId, PGId, Rating, ReviewComment, ReviewDate) VALUES (@userId, @pgId, @rating, @comment, GETDATE())",
                    DbHelper.Param("@userId", userId),
                    DbHelper.Param("@pgId", pgId),
                    DbHelper.Param("@rating", rating),
                    DbHelper.Param("@comment", comment));

                txtReviewContent.Text = string.Empty;
                hfRating.Value = "4";
                UiHelper.ShowToast(this, "Review Submitted!", "Thank you! Your review has been submitted.", "success");
            }
            catch (Exception ex)
            {
                UiHelper.ShowToast(this, "Error", "Error saving review: " + ex.Message, "error");
            }
        }

        protected string GetStatusBadgeClass(string status) { return UiHelper.GetBookingBadgeClass(status, false); }
        protected string FormatDate(object dateValue) { return UiHelper.FormatDate(dateValue, "dd MMM yyyy"); }
        public string GetPGImage(object pgNameObj) { return UiHelper.ResolvePGImage(this, pgNameObj); }
        public string GetPGImage(object pgNameObj, object imgUrlObj)
        {
            string explicitUrl = (imgUrlObj != null && imgUrlObj != DBNull.Value) ? imgUrlObj.ToString() : null;
            return UiHelper.ResolvePGImage(this, pgNameObj, explicitUrl);
        }
    }
}
