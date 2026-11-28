using System;
using System.Web;
using System.Web.UI;
using pg_findar.Data;
using pg_findar.Helpers;
using pg_findar.Models;

namespace pg_findar.Pages
{
    public partial class Payment : Page
    {
        protected BookingModel CurrentBooking { get; private set; }
        public string SelectedPGImage { get; private set; } = "~/images/Green Nest PG.png";

        protected void Page_Load(object sender, EventArgs e)
        {
            DbInitializer.EnsureReady();
            if (Session["IsLoggedIn"] == null || !(bool)Session["IsLoggedIn"])
            {
                Response.Redirect("~/Pages/Login.aspx?ReturnUrl=" + HttpUtility.UrlEncode(Request.RawUrl));
                return;
            }

            CurrentBooking = Session["CurrentBooking"] as BookingModel;
            if (CurrentBooking == null)
            {
                Response.Redirect("~/Pages/Booking.aspx");
                return;
            }

            ResolveSelectedPGImage();

            if (!IsPostBack)
                PopulateSummary();
        }

        private void ResolveSelectedPGImage()
        {
            string dbImg = null;
            try
            {
                if (CurrentBooking != null && CurrentBooking.PGId > 0)
                {
                    dbImg = DbHelper.ScalarString(
                        "SELECT TOP 1 ImageUrl FROM pgimages WHERE PGId = @id ORDER BY IsPrimary DESC, ImageId ASC",
                        DbHelper.Param("@id", CurrentBooking.PGId));
                }
            }
            catch { }

            SelectedPGImage = UiHelper.ResolvePGImage(this, CurrentBooking != null ? CurrentBooking.PGName : null, dbImg);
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
                Response.Redirect("~/Pages/Booking.aspx");
                return;
            }

            string bookingRef = "#PGF-" + DateTime.Now.Year + "-" + Guid.NewGuid().ToString("N").Substring(0, 4).ToUpperInvariant();
            string paymentMethod = "Cash on Delivery (COD)";
            string transactionId = "TXN" + DateTime.Now.ToString("yyyyMMddHHmmss");

            CurrentBooking.BookingReference = bookingRef;
            CurrentBooking.PaymentMethod = paymentMethod;

            int userId = DbHelper.ResolveUserId(Session);
            int pgId = CurrentBooking.PGId > 0 ? CurrentBooking.PGId : 1;

            try
            {
                int exists = DbHelper.ScalarInt(
                    "SELECT COUNT(*) FROM pgs WHERE PGId = @id",
                    DbHelper.Param("@id", pgId));
                if (exists == 0)
                {
                    int firstPg = DbHelper.ScalarInt("SELECT TOP 1 PGId FROM pgs ORDER BY PGId ASC");
                    if (firstPg > 0) pgId = firstPg;
                }
            }
            catch { }

            try
            {
                DateTime moveDate;
                if (!DateTime.TryParse(CurrentBooking.MoveInDate, out moveDate))
                    moveDate = DateTime.Today.AddDays(1);

                int newBookingId = DbHelper.ScalarInt(
                    "INSERT INTO booking (bookingref, userid, pgid, roomtype, movedate, durationmonths, monthlyrent, totalamount, bookingstatus, bookingdate) " +
                    "VALUES (@ref, @u, @p, @room, @move, @dur, @rent, @amt, 'Confirmed', GETDATE()); " +
                    "SELECT CAST(SCOPE_IDENTITY() AS INT);",
                    DbHelper.Param("@ref", bookingRef),
                    DbHelper.Param("@u", userId),
                    DbHelper.Param("@p", pgId),
                    DbHelper.Param("@room", string.IsNullOrEmpty(CurrentBooking.RoomType) ? "Single Sharing" : CurrentBooking.RoomType),
                    DbHelper.Param("@move", moveDate),
                    DbHelper.Param("@dur", CurrentBooking.DurationMonths > 0 ? CurrentBooking.DurationMonths : 1),
                    DbHelper.Param("@rent", CurrentBooking.MonthlyRent),
                    DbHelper.Param("@amt", CurrentBooking.GrandTotal));

                DbHelper.Execute(
                    "INSERT INTO payments (BookingId, UserId, PaymentMethod, TransactionId, AmountPaid, PaymentStatus, PaymentDate) " +
                    "VALUES (@b, @u, @m, @t, @a, 'Success', GETDATE())",
                    DbHelper.Param("@b", newBookingId),
                    DbHelper.Param("@u", userId),
                    DbHelper.Param("@m", paymentMethod),
                    DbHelper.Param("@t", transactionId),
                    DbHelper.Param("@a", CurrentBooking.GrandTotal));

                Session["ConfirmedBooking"] = CurrentBooking;
                UiHelper.ShowToast(this, "Booking Confirmed!", "Payment completed successfully! Reference: " + bookingRef, "success", "Confirmation.aspx");
            }
            catch (Exception ex)
            {
                UiHelper.ShowToast(this, "Payment Error", "Could not confirm booking: " + ex.Message, "error");
            }
        }
    }
}
