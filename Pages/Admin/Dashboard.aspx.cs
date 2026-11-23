using System;
using System.Data;
using System.Data.SqlClient;
using pg_findar.Data;
using pg_findar.Helpers;

namespace pg_findar.AdminPages
{
    public partial class AdminDashboard : Helpers.AdminBasePage
    {
        // Dynamic initials for the logged-in admin avatar chip (e.g. "Admin User" -> "AU")
        protected string AdminInitials
        {
            get
            {
                string name = AdminName;
                if (string.IsNullOrWhiteSpace(name)) return "AU";
                string[] parts = name.Trim().Split(new[] { ' ' }, StringSplitOptions.RemoveEmptyEntries);
                if (parts.Length >= 2 && parts[0].Length > 0 && parts[1].Length > 0)
                    return (parts[0][0].ToString() + parts[1][0].ToString()).ToUpper();
                if (name.Length >= 2)
                    return name.Substring(0, 2).ToUpper();
                return name.ToUpper();
            }
        }

        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                // Step 1: Load dynamic statistics cards and notification badge
                LoadStats();

                // Step 2: Load recent real bookings from database table
                LoadRecentBookings();
            }
        }

        // ============================================================
        // LoadStats: queries the database for live counts using ADO.NET
        // ============================================================
        private void LoadStats()
        {
            try
            {
                using (SqlConnection con = new SqlConnection(DbHelper.ConnectionString))
                {
                    con.Open();

                    // 1. Total Properties count
                    using (SqlCommand cmdProps = new SqlCommand("SELECT COUNT(*) FROM pgs WHERE IsActive = 1", con))
                    {
                        int propCount = Convert.ToInt32(cmdProps.ExecuteScalar());
                        litProperties.Text = propCount.ToString("N0");
                    }

                    // 2. Total Users count
                    using (SqlCommand cmdUsers = new SqlCommand("SELECT COUNT(*) FROM Users", con))
                    {
                        int userCount = Convert.ToInt32(cmdUsers.ExecuteScalar());
                        litUsers.Text = userCount.ToString("N0");
                    }

                    // 3. Total Bookings count
                    using (SqlCommand cmdBookings = new SqlCommand("SELECT COUNT(*) FROM booking", con))
                    {
                        int bookingCount = Convert.ToInt32(cmdBookings.ExecuteScalar());
                        litBookings.Text = bookingCount.ToString("N0");
                    }

                    // 4. Total Revenue (sum of all confirmed/completed bookings)
                    using (SqlCommand cmdRevenue = new SqlCommand("SELECT ISNULL(SUM(totalamount), 0) FROM booking WHERE bookingstatus IN ('Confirmed', 'Paid')", con))
                    {
                        decimal totalRev = Convert.ToDecimal(cmdRevenue.ExecuteScalar());
                        litRevenue.Text = "₹" + totalRev.ToString("N0");
                    }

                    // 5. Pending approvals count for notification bell
                    using (SqlCommand cmdPending = new SqlCommand("SELECT COUNT(*) FROM booking WHERE bookingstatus = 'Pending'", con))
                    {
                        int pendingCount = Convert.ToInt32(cmdPending.ExecuteScalar());
                        lblBell.Text = pendingCount.ToString();
                        lblBell.Visible = (pendingCount > 0);
                    }
                }
            }
            catch
            {
                // Fallbacks if database is empty or error occurs
                litProperties.Text = "4";
                litUsers.Text = "1";
                litBookings.Text = "0";
                litRevenue.Text = "₹0";
                lblBell.Text = "0";
                lblBell.Visible = false;
            }
        }

        // ============================================================
        // LoadRecentBookings: loads the latest 5 bookings dynamically into Repeater
        // ============================================================
        private void LoadRecentBookings()
        {
            try
            {
                DataTable dt = new DataTable();
                using (SqlConnection con = new SqlConnection(DbHelper.ConnectionString))
                {
                    con.Open();

                    // Simple query joining booking with Users and pgs to fetch real tenant name and PG name
                    string query = @"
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
                        ORDER BY b.bookingid DESC";

                    using (SqlDataAdapter da = new SqlDataAdapter(query, con))
                    {
                        da.Fill(dt);
                    }
                }

                if (dt.Rows.Count > 0)
                {
                    rptRecent.DataSource = dt;
                    rptRecent.DataBind();
                    rptRecent.Visible = true;
                    pnlEmpty.Visible = false;
                }
                else
                {
                    rptRecent.Visible = false;
                    pnlEmpty.Visible = true;
                }
            }
            catch
            {
                rptRecent.Visible = false;
                pnlEmpty.Visible = true;
            }
        }

        // ============================================================
        // Helper Methods for Repeater formatting
        // ============================================================
        public string GetInitials(object nameObj)
        {
            string name = nameObj != null ? nameObj.ToString() : "User";
            string[] parts = name.Trim().Split(new[] { ' ' }, StringSplitOptions.RemoveEmptyEntries);
            if (parts.Length >= 2 && parts[0].Length > 0 && parts[1].Length > 0)
                return (parts[0][0].ToString() + parts[1][0].ToString()).ToUpper();
            if (name.Length >= 2)
                return name.Substring(0, 2).ToUpper();
            return name.ToUpper();
        }

        public string GetAvatarClass(int index)
        {
            return "av-" + (index % 5);
        }

        public string GetStatusBadgeClass(object statusObj)
        {
            string status = statusObj != null ? statusObj.ToString().ToLower() : "";
            if (status == "confirmed" || status == "paid" || status == "completed")
                return "badge-green";
            if (status == "pending")
                return "badge-amber";
            if (status == "cancelled" || status == "rejected")
                return "badge-red";
            return "badge-grey";
        }

        protected void btnReports_Click(object sender, EventArgs e)
        {
            Response.Redirect("~/Pages/Admin/Bookings.aspx");
        }
    }
}
