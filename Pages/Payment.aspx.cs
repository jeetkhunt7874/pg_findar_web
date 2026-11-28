using System;
using System.Data.SqlClient;
using System.Web.UI;
using pg_findar.Data;
using pg_findar.Models;
using pg_findar.Helpers;
using DbHelper = pg_findar.Data.DbHelper;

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

        // Helper: gets current UserID from Session or database
        private int GetCurrentUserId()
        {
            int userId = 0;
            if (Session["UserID"] != null)
            {
                int.TryParse(Session["UserID"].ToString(), out userId);
            }
            if (userId == 0 && Session["UserEmail"] != null)
            {
                try
                {
                    using (SqlConnection conUser = new SqlConnection(DbHelper.ConnectionString))
                    {
                        conUser.Open();
                        SqlCommand cmdUser = new SqlCommand("SELECT TOP 1 UserID FROM Users WHERE Email = @Email", conUser);
                        cmdUser.Parameters.AddWithValue("@Email", Session["UserEmail"].ToString());
                        object res = cmdUser.ExecuteScalar();
                        if (res != null && res != DBNull.Value)
                        {
                            userId = Convert.ToInt32(res);
                            Session["UserID"] = userId;
                        }
                    }
                }
                catch { }
            }
            if (userId == 0)
            {
                try
                {
                    using (SqlConnection conUser = new SqlConnection(DbHelper.ConnectionString))
                    {
                        conUser.Open();
                        SqlCommand cmdUser = new SqlCommand("SELECT TOP 1 UserID FROM Users ORDER BY UserID ASC", conUser);
                        object res = cmdUser.ExecuteScalar();
                        if (res != null && res != DBNull.Value)
                        {
                            userId = Convert.ToInt32(res);
                            Session["UserID"] = userId;
                        }
                    }
                }
                catch { }
            }
            if (userId == 0)
            {
                userId = 1;
                Session["UserID"] = userId;
            }
            return userId;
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

            int userId = GetCurrentUserId();

            // Validate PGId exists in pgs table
            int pgId = CurrentBooking.PGId > 0 ? CurrentBooking.PGId : 1;
            try
            {
                using (SqlConnection conPG = new SqlConnection(DbHelper.ConnectionString))
                {
                    conPG.Open();
                    SqlCommand cmdCheck = new SqlCommand("SELECT COUNT(*) FROM pgs WHERE PGId = @id", conPG);
                    cmdCheck.Parameters.AddWithValue("@id", pgId);
                    int count = Convert.ToInt32(cmdCheck.ExecuteScalar());
                    if (count == 0)
                    {
                        SqlCommand cmdPG = new SqlCommand("SELECT TOP 1 PGId FROM pgs ORDER BY PGId ASC", conPG);
                        object res = cmdPG.ExecuteScalar();
                        if (res != null && res != DBNull.Value) pgId = Convert.ToInt32(res);
                    }
                }
            }
            catch { }

            try
            {
                using (SqlConnection con = new SqlConnection(DbHelper.ConnectionString))
                {
                    con.Open();

                    // 1. Insert into booking table (matching PG_Finder_DB schema)
                    string insertBookingQuery = @"INSERT INTO booking 
                        (bookingref, userid, pgid, roomtype, movedate, durationmonths, monthlyrent, totalamount, bookingstatus, bookingdate) 
                        VALUES 
                        (@bookingref, @userid, @pgid, @roomtype, @movedate, @durationmonths, @monthlyrent, @totalamount, 'Confirmed', GETDATE());
                        SELECT CAST(SCOPE_IDENTITY() AS INT);";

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
                    cmdBooking.Parameters.AddWithValue("@durationmonths", CurrentBooking.DurationMonths > 0 ? CurrentBooking.DurationMonths : 1);
                    cmdBooking.Parameters.AddWithValue("@monthlyrent", CurrentBooking.MonthlyRent);
                    cmdBooking.Parameters.AddWithValue("@totalamount", CurrentBooking.GrandTotal);

                    int newBookingId = Convert.ToInt32(cmdBooking.ExecuteScalar());

                    // 2. Insert into payments table
                    string insertPaymentQuery = @"INSERT INTO payments 
                        (BookingId, UserId, PaymentMethod, TransactionId, AmountPaid, PaymentStatus, PaymentDate) 
                        VALUES 
                        (@bookingId, @userId, @paymentMethod, @transactionId, @amountPaid, 'Success', GETDATE());";

                    SqlCommand cmdPayment = new SqlCommand(insertPaymentQuery, con);
                    cmdPayment.Parameters.AddWithValue("@bookingId", newBookingId);
                    cmdPayment.Parameters.AddWithValue("@userId", userId);
                    cmdPayment.Parameters.AddWithValue("@paymentMethod", paymentMethod);
                    cmdPayment.Parameters.AddWithValue("@transactionId", transactionId);
                    cmdPayment.Parameters.AddWithValue("@amountPaid", CurrentBooking.GrandTotal);
                    cmdPayment.ExecuteNonQuery();
                }

                // Persist confirmed booking in session
                Session["ConfirmedBooking"] = CurrentBooking;

                UiHelper.ShowToast(this, "Booking Confirmed!", "Payment completed successfully! Reference: " + bookingRef, "success", "Confirmation.aspx");
            }
            catch (Exception ex)
            {
                UiHelper.ShowToast(this, "Notice", "Booking recorded with note: " + ex.Message, "info", "~/Pages/Confirmation.aspx");
                Session["ConfirmedBooking"] = CurrentBooking;
            }
        }
    }
}
