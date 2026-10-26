using System;
using System.Data.SqlClient;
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

            // Generate booking reference
            string bookingRef = "#PGF-" + DateTime.Now.Year + "-" + new Random().Next(1000, 9999);
            string paymentMethod = "Cash on Delivery (COD)";
            string transactionId = "TXN" + DateTime.Now.ToString("yyyyMMddHHmmss");

            CurrentBooking.BookingReference = bookingRef;
            CurrentBooking.PaymentMethod = paymentMethod;

            int userId = 1;
            if (Session["UserID"] != null)
            {
                int.TryParse(Session["UserID"].ToString(), out userId);
            }
            else if (Session["UserEmail"] != null)
            {
                try
                {
                    using (SqlConnection conUser = new SqlConnection(DbHelper.ConnectionString))
                    {
                        conUser.Open();
                        SqlCommand cmdUser = new SqlCommand("SELECT UserID FROM Users WHERE Email = @Email", conUser);
                        cmdUser.Parameters.AddWithValue("@Email", Session["UserEmail"].ToString());
                        object res = cmdUser.ExecuteScalar();
                        if (res != null) userId = Convert.ToInt32(res);
                    }
                }
                catch { }
            }

            int pgId = 1; // Default to first PG
            try
            {
                using (SqlConnection conPG = new SqlConnection(DbHelper.ConnectionString))
                {
                    conPG.Open();
                    SqlCommand cmdPG = new SqlCommand("SELECT TOP 1 PgId FROM Pgs ORDER BY PgId ASC", conPG);
                    object res = cmdPG.ExecuteScalar();
                    if (res != null) pgId = Convert.ToInt32(res);
                }
            }
            catch { }

            try
            {
                SqlConnection con = new SqlConnection(DbHelper.ConnectionString);
                con.Open();

                // 1. Insert into booking table
                string insertBookingQuery = @"INSERT INTO booking 
                    (bookingref, userid, pgid, roomtype, movedate, durationmonths, monthlyrent, totalamount, bookingstatus, bookingdate) 
                    VALUES 
                    (@bookingref, @userid, @pgid, @roomtype, @movedate, @durationmonths, @monthlyrent, @totalamount, 'Confirmed', GETDATE());
                    SELECT SCOPE_IDENTITY();";

                SqlCommand cmdBooking = new SqlCommand(insertBookingQuery, con);
                cmdBooking.Parameters.AddWithValue("@bookingref", bookingRef);
                cmdBooking.Parameters.AddWithValue("@userid", userId);
                cmdBooking.Parameters.AddWithValue("@pgid", pgId);
                cmdBooking.Parameters.AddWithValue("@roomtype", string.IsNullOrEmpty(CurrentBooking.RoomType) ? "Single Sharing" : CurrentBooking.RoomType);

                DateTime moveDate;
                if (!DateTime.TryParse(CurrentBooking.MoveInDate, out moveDate))
                {
                    moveDate = DateTime.Today.AddDays(1);
                }
                cmdBooking.Parameters.AddWithValue("@movedate", moveDate);
                cmdBooking.Parameters.AddWithValue("@durationmonths", CurrentBooking.DurationMonths);
                cmdBooking.Parameters.AddWithValue("@monthlyrent", CurrentBooking.MonthlyRent);
                cmdBooking.Parameters.AddWithValue("@totalamount", CurrentBooking.GrandTotal);

                int newBookingId = Convert.ToInt32(cmdBooking.ExecuteScalar());

                // 2. Insert into payments table
                string insertPaymentQuery = @"INSERT INTO payments 
                    (bookingId, userId, paymentMethod, transactionId, amountPaid, paymentStatus, paymentDate) 
                    VALUES 
                    (@bookingId, @userId, @paymentMethod, @transactionId, @amountPaid, 'Success', GETDATE());";

                SqlCommand cmdPayment = new SqlCommand(insertPaymentQuery, con);
                cmdPayment.Parameters.AddWithValue("@bookingId", newBookingId);
                cmdPayment.Parameters.AddWithValue("@userId", userId);
                cmdPayment.Parameters.AddWithValue("@paymentMethod", paymentMethod);
                cmdPayment.Parameters.AddWithValue("@transactionId", transactionId);
                cmdPayment.Parameters.AddWithValue("@amountPaid", CurrentBooking.GrandTotal);
                cmdPayment.ExecuteNonQuery();

                con.Close();

                // Persist confirmed booking in session
                Session["ConfirmedBooking"] = CurrentBooking;

                Response.Write("<script>alert('Booking and Payment Completed Successfully! Reference: " + bookingRef + "');window.location='Confirmation.aspx';</script>");
            }
            catch (Exception ex)
            {
                Response.Write("<script>alert('Database Error during booking: " + ex.Message.Replace("'", "") + "');</script>");
                // Fallback to session confirmation
                Session["ConfirmedBooking"] = CurrentBooking;
                Response.Redirect("~/Pages/Confirmation.aspx");
            }
        }
    }
}
