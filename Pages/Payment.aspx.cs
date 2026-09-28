using System;
using System.Web.UI;
using pg_findar.Models;

namespace pg_findar.Pages
{
    public partial class Payment : System.Web.UI.Page
    {
        protected BookingModel CurrentBooking { get; private set; }

        protected void Page_Load(object sender, EventArgs e)
        {
            CurrentBooking = Session["CurrentBooking"] as BookingModel;

            if (CurrentBooking == null)
            {
                // Fallback: initialize default booking or parse from QueryString
                int duration = 1;
                if (!string.IsNullOrEmpty(Request.QueryString["duration"]))
                {
                    int.TryParse(Request.QueryString["duration"], out duration);
                    if (duration < 1) duration = 1;
                }

                CurrentBooking = new BookingModel
                {
                    DurationMonths = duration
                };
                Session["CurrentBooking"] = CurrentBooking;
            }

            if (!IsPostBack)
            {
                PopulateSummary();
            }
        }

        private void PopulateSummary()
        {
            int duration = CurrentBooking.DurationMonths;
            lblRentLabel.Text = string.Format("Rent ({0} Month{1})", duration, duration == 1 ? "" : "s");
            lblRentAmount.Text = "₹" + CurrentBooking.TotalRent.ToString("N0");
            lblDepositAmount.Text = "₹" + CurrentBooking.Deposit.ToString("N0");
            lblDocFee.Text = "₹" + CurrentBooking.DocFee.ToString("N0");
            lblTotalAmount.Text = "₹" + CurrentBooking.GrandTotal.ToString("N0");
        }

        protected void btnConfirmPayment_Click(object sender, EventArgs e)
        {
            if (CurrentBooking == null)
            {
                CurrentBooking = new BookingModel();
            }

            // Generate secure booking reference on backend
            CurrentBooking.BookingReference = "#PGF-" + DateTime.Now.Year + "-" + new Random().Next(1000, 9999);
            CurrentBooking.PaymentMethod = "Cash on Delivery (COD)";

            // Persist confirmed booking in session
            Session["ConfirmedBooking"] = CurrentBooking;

            // Server-side redirect to confirmation page
            Response.Redirect("~/Pages/Confirmation.aspx");
        }
    }
}
