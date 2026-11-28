using System;
using System.Data;
using pg_findar.Data;
using pg_findar.Helpers;

namespace pg_findar.AdminPages
{
    public partial class AdminDashboard : AdminBasePage
    {
        protected string AdminInitials { get { return UiHelper.GetInitials(AdminName); } }

        protected void Page_Load(object sender, EventArgs e)
        {
            DbInitializer.EnsureReady();
            if (IsPostBack) return;
            LoadStats();
            LoadRecentBookings();
        }

        private void LoadStats()
        {
            try
            {
                int activePg = DbHelper.ScalarInt("SELECT COUNT(*) FROM pgs WHERE ISNULL(IsActive, 1) = 1");
                int cities = DbHelper.ScalarInt("SELECT COUNT(DISTINCT LTRIM(RTRIM(City))) FROM pgs WHERE ISNULL(IsActive, 1) = 1 AND City IS NOT NULL AND LTRIM(RTRIM(City)) <> ''");
                int totalUsers = DbHelper.ScalarInt("SELECT COUNT(*) FROM Users");
                int activeUsers = DbHelper.ScalarInt("SELECT COUNT(*) FROM Users WHERE ISNULL(isActive, 1) = 1");
                int totalBookings = DbHelper.ScalarInt("SELECT COUNT(*) FROM booking");
                int confirmedBookings = DbHelper.ScalarInt("SELECT COUNT(*) FROM booking WHERE bookingstatus IN ('Confirmed', 'Paid')");
                decimal rev = DbHelper.ScalarDecimal("SELECT ISNULL(SUM(totalamount), 0) FROM booking WHERE bookingstatus IN ('Confirmed', 'Paid')");

                litProperties.Text = activePg.ToString("N0");
                litUsers.Text = totalUsers.ToString("N0");
                litBookings.Text = totalBookings.ToString("N0");
                litRevenue.Text = "₹" + rev.ToString("N0");

                lblUsersGrowth.Text = activeUsers + " Active";
                lblPropertiesGrowth.Text = cities + (cities == 1 ? " City" : " Cities");
                int confirmPct = totalBookings > 0 ? (int)Math.Round((confirmedBookings * 100.0) / totalBookings) : 0;
                lblBookingsGrowth.Text = confirmPct + "% Confirmed";
                decimal avgVal = confirmedBookings > 0 ? Math.Round(rev / confirmedBookings, 0) : 0m;
                lblRevenueGrowth.Text = "Avg ₹" + avgVal.ToString("N0");

                int pending = DbHelper.ScalarInt("SELECT COUNT(*) FROM booking WHERE bookingstatus = 'Pending'");
                lblBell.Text = pending.ToString();
                lblBell.Visible = pending > 0;
            }
            catch
            {
                litProperties.Text = "0";
                litUsers.Text = "0";
                litBookings.Text = "0";
                litRevenue.Text = "₹0";
                lblUsersGrowth.Text = "0 Active";
                lblPropertiesGrowth.Text = "0 Cities";
                lblBookingsGrowth.Text = "0% Confirmed";
                lblRevenueGrowth.Text = "Avg ₹0";
                lblBell.Text = "0";
                lblBell.Visible = false;
            }
        }

        private void LoadRecentBookings()
        {
            try
            {
                DataTable dt = DbHelper.GetDataTable(@"
                    SELECT TOP 5
                        b.bookingid AS BookingId,
                        ISNULL(u.Username, 'Tenant') AS UserName,
                        ISNULL(p.PGName, 'PG Accommodation') AS PropertyName,
                        ISNULL(b.bookingdate, GETDATE()) AS CreatedDate,
                        ISNULL(b.totalamount, 0) AS Amount,
                        ISNULL(b.bookingstatus, 'Confirmed') AS Status
                    FROM booking b
                    LEFT JOIN Users u ON b.userid = u.UserID
                    LEFT JOIN pgs p ON b.pgid = p.PGId
                    ORDER BY b.bookingid DESC");

                rptRecent.DataSource = dt;
                rptRecent.DataBind();
                rptRecent.Visible = dt.Rows.Count > 0;
                pnlEmpty.Visible = dt.Rows.Count == 0;
            }
            catch
            {
                rptRecent.Visible = false;
                pnlEmpty.Visible = true;
            }
        }

        public string GetInitials(object nameObj) { return UiHelper.GetInitials(nameObj); }
        public string GetAvatarClass(int index) { return UiHelper.GetAvatarClass(index); }
        public string GetStatusBadgeClass(object statusObj) { return UiHelper.GetBookingBadgeClass(statusObj, true); }

        protected void btnReports_Click(object sender, EventArgs e)
        {
            Response.Redirect("~/Pages/Admin/Bookings.aspx");
        }
    }
}
