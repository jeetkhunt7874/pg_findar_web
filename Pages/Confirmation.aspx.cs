using System;
using System.Web;
using System.Web.UI;
using pg_findar.Models;

namespace pg_findar.Pages
{
    public partial class Confirmation : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            if (Session["IsLoggedIn"] == null || !(bool)Session["IsLoggedIn"])
            {
                Response.Redirect("~/Pages/Login.aspx?ReturnUrl=" + HttpUtility.UrlEncode(Request.RawUrl));
                return;
            }

            if (!IsPostBack)
            {
                BookingModel booking = Session["ConfirmedBooking"] as BookingModel
                    ?? Session["CurrentBooking"] as BookingModel;

                if (booking == null)
                {
                    Response.Redirect("~/Pages/MyBookings.aspx");
                    return;
                }

                // Bind server-calculated data to the UI
                lblBookingRef.Text = Server.HtmlEncode(booking.BookingReference);
                lblPGName.Text = Server.HtmlEncode(string.IsNullOrEmpty(booking.PGLocation)
                    ? booking.PGName
                    : booking.PGName + ", " + booking.PGLocation);
                lblMoveInDate.Text = Server.HtmlEncode(booking.MoveInDate);
                lblDuration.Text = booking.DurationMonths + (booking.DurationMonths == 1 ? " Month" : " Months");
                lblPaymentMode.Text = Server.HtmlEncode(booking.PaymentMethod);
                lblPayableAmount.Text = "₹" + booking.GrandTotal.ToString("N0");

                litConfirmationSubtext.Text = string.Format(
                    "Your reservation for <strong>{0}</strong> has been successfully booked with <strong>{1}</strong>.",
                    Server.HtmlEncode(booking.PGName),
                    Server.HtmlEncode(booking.PaymentMethod));
            }
        }
    }
}
