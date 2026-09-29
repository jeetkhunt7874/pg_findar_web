using System;
using System.Web.UI;
using pg_findar.Models;

namespace pg_findar.Pages
{
    public partial class Confirmation : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                BookingModel booking = Session["ConfirmedBooking"] as BookingModel
                    ?? Session["CurrentBooking"] as BookingModel;

                if (booking == null)
                {
                    int duration = 1;
                    if (!string.IsNullOrEmpty(Request.QueryString["duration"]))
                    {
                        int.TryParse(Request.QueryString["duration"], out duration);
                        if (duration < 1) duration = 1;
                    }

                    booking = new BookingModel
                    {
                        DurationMonths = duration
                    };
                }

                // Bind server-calculated data to the UI
                lblBookingRef.Text = booking.BookingReference;
                lblPGName.Text = booking.PGName + ", " + booking.PGLocation;
                lblMoveInDate.Text = booking.MoveInDate;
                lblDuration.Text = booking.DurationMonths + (booking.DurationMonths == 1 ? " Month" : " Months");
                lblPaymentMode.Text = booking.PaymentMethod;
                lblPayableAmount.Text = "₹" + booking.GrandTotal.ToString("N0");

                litConfirmationSubtext.Text = string.Format(
                    "Your reservation for <strong>{0}</strong> has been successfully booked with <strong>{1}</strong>.",
                    Server.HtmlEncode(booking.PGName),
                    Server.HtmlEncode(booking.PaymentMethod));
            }
        }
    }
}
