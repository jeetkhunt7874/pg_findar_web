using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Web.UI.WebControls;
using pg_findar.Data;
using pg_findar.Helpers;

namespace pg_findar.AdminPages
{
    public partial class AdminBookings : Helpers.AdminBasePage
    {
        private const int PageSize = 10;

        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                // Check if status filter was passed in query string (e.g. from Dashboard ?status=Pending)
                string statusParam = Request.QueryString["status"];
                if (!string.IsNullOrEmpty(statusParam) && ddlStatusFilter.Items.FindByValue(statusParam) != null)
                {
                    ddlStatusFilter.SelectedValue = statusParam;
                }

                // Step 1: Fetch and display bookings from booking table
                LoadBookings();

                // Step 2: Load dynamic summary stats
                LoadSummaryStats();

                // Step 3: Populate user & property dropdowns for manual booking modal
                PopulateModalDropdowns();
            }
        }

        // ============================================================
        // LoadBookings: fetches data directly from booking table using ADO.NET
        // ============================================================
        private void LoadBookings()
        {
            try
            {
                DataTable dt = new DataTable();
                using (SqlConnection con = new SqlConnection(DbHelper.ConnectionString))
                {
                    con.Open();

                    // Direct query joining booking with Users and pgs
                    string query = @"
                        SELECT 
                            b.bookingid AS Id,
                            ISNULL(b.bookingref, '#BK-' + CAST(b.bookingid AS VARCHAR(20))) AS BookingCode,
                            ISNULL(u.Username, 'Tenant') AS UserName,
                            ISNULL(p.PGName, 'PG Accommodation') AS PropertyName,
                            ISNULL(b.roomtype, 'Single Occupancy') AS RoomType,
                            ISNULL(b.movedate, GETDATE()) AS MoveInDate,
                            ISNULL(b.durationmonths, 1) AS DurationMonths,
                            ISNULL(b.totalamount, 0) AS Amount,
                            ISNULL(b.bookingstatus, 'Confirmed') AS Status,
                            ISNULL(b.bookingdate, GETDATE()) AS CreatedDate
                        FROM booking b
                        LEFT JOIN Users u ON b.userid = u.UserID
                        LEFT JOIN pgs p ON b.pgid = p.PGId
                        WHERE 1=1";

                    string text = txtSearch.Text.Trim();
                    string status = ddlStatusFilter.SelectedValue;
                    string range = ddlRange.SelectedValue;

                    if (!string.IsNullOrEmpty(text))
                    {
                        query += " AND (u.Username LIKE @q OR p.PGName LIKE @q OR b.bookingref LIKE @q OR CAST(b.bookingid AS VARCHAR(20)) LIKE @q)";
                    }
                    if (!string.IsNullOrEmpty(status))
                    {
                        query += " AND b.bookingstatus = @status";
                    }
                    if (range == "next30")
                    {
                        query += " AND b.movedate >= @today AND b.movedate <= @next30";
                    }
                    else if (range == "last30")
                    {
                        query += " AND b.bookingdate >= @last30";
                    }
                    else if (range == "year")
                    {
                        query += " AND YEAR(b.bookingdate) = YEAR(GETDATE())";
                    }

                    query += " ORDER BY b.bookingid DESC";

                    using (SqlCommand cmd = new SqlCommand(query, con))
                    {
                        if (!string.IsNullOrEmpty(text))
                            cmd.Parameters.AddWithValue("@q", "%" + text + "%");
                        if (!string.IsNullOrEmpty(status))
                            cmd.Parameters.AddWithValue("@status", status);
                        if (range == "next30")
                        {
                            cmd.Parameters.AddWithValue("@today", DateTime.Today);
                            cmd.Parameters.AddWithValue("@next30", DateTime.Today.AddDays(30));
                        }
                        else if (range == "last30")
                        {
                            cmd.Parameters.AddWithValue("@last30", DateTime.Today.AddDays(-30));
                        }

                        using (SqlDataAdapter da = new SqlDataAdapter(cmd))
                        {
                            da.Fill(dt);
                        }
                    }
                }

                if (dt.Rows.Count > 0)
                {
                    int totalCount = dt.Rows.Count;
                    int skip = CurrentPage * PageSize;

                    var pagedRows = dt.AsEnumerable().Skip(skip).Take(PageSize);
                    if (pagedRows.Any())
                    {
                        rptBookings.DataSource = pagedRows.CopyToDataTable();
                    }
                    else
                    {
                        CurrentPage = 0;
                        rptBookings.DataSource = dt.AsEnumerable().Take(PageSize).CopyToDataTable();
                    }

                    rptBookings.DataBind();
                    rptBookings.Visible = true;
                    pnlEmpty.Visible = false;

                    pager.Bind(CurrentPage, PageSize, totalCount, "bookings");
                }
                else
                {
                    rptBookings.Visible = false;
                    pnlEmpty.Visible = true;
                    pager.Bind(0, PageSize, 0, "bookings");
                }
            }
            catch
            {
                rptBookings.Visible = false;
                pnlEmpty.Visible = true;
                pager.Bind(0, PageSize, 0, "bookings");
            }
        }

        // ============================================================
        // LoadSummaryStats: calculates live numbers for bottom cards
        // ============================================================
        private void LoadSummaryStats()
        {
            try
            {
                using (SqlConnection con = new SqlConnection(DbHelper.ConnectionString))
                {
                    con.Open();

                    // 1. Total Revenue: sum of all confirmed/paid bookings
                    using (SqlCommand cmdRev = new SqlCommand("SELECT ISNULL(SUM(totalamount), 0) FROM booking WHERE bookingstatus IN ('Confirmed', 'Paid')", con))
                    {
                        decimal totalRev = Convert.ToDecimal(cmdRev.ExecuteScalar());
                        litRevenue.Text = "₹" + totalRev.ToString("N0");
                    }

                    // 2. Pending Approvals count
                    using (SqlCommand cmdPend = new SqlCommand("SELECT COUNT(*) FROM booking WHERE bookingstatus = 'Pending'", con))
                    {
                        int pendingCount = Convert.ToInt32(cmdPend.ExecuteScalar());
                        litPending.Text = pendingCount.ToString();
                    }

                    // 3. Total Bookings count
                    using (SqlCommand cmdTotal = new SqlCommand("SELECT COUNT(*) FROM booking", con))
                    {
                        int totalBookings = Convert.ToInt32(cmdTotal.ExecuteScalar());
                        litOccupancy.Text = totalBookings.ToString("N0");
                    }

                    // 4. Confirmed Bookings count
                    using (SqlCommand cmdConf = new SqlCommand("SELECT COUNT(*) FROM booking WHERE bookingstatus IN ('Confirmed', 'Paid')", con))
                    {
                        int confirmedCount = Convert.ToInt32(cmdConf.ExecuteScalar());
                        litNewUsers.Text = confirmedCount.ToString("N0");
                    }
                }
            }
            catch
            {
                litRevenue.Text = "₹0";
                litPending.Text = "0";
                litOccupancy.Text = "0";
                litNewUsers.Text = "0";
            }
        }

        // ============================================================
        // PopulateModalDropdowns: fills User and PG dropdowns for manual booking
        // ============================================================
        private void PopulateModalDropdowns()
        {
            try
            {
                // Users list
                ddlUser.Items.Clear();
                using (SqlConnection con = new SqlConnection(DbHelper.ConnectionString))
                {
                    con.Open();
                    using (SqlCommand cmd = new SqlCommand("SELECT UserID, Username, Email FROM Users ORDER BY Username", con))
                    using (SqlDataReader r = cmd.ExecuteReader())
                    {
                        while (r.Read())
                        {
                            string uName = r["Username"].ToString();
                            string uEmail = r["Email"] != DBNull.Value ? r["Email"].ToString() : "";
                            ddlUser.Items.Add(new ListItem(uName + " (" + uEmail + ")", r["UserID"].ToString()));
                        }
                    }

                    // Properties list
                    ddlProperty.Items.Clear();
                    using (SqlCommand cmd = new SqlCommand("SELECT PGId, PGName, MonthlyRent FROM pgs WHERE IsActive = 1 ORDER BY PGName", con))
                    using (SqlDataReader r = cmd.ExecuteReader())
                    {
                        while (r.Read())
                        {
                            string pName = r["PGName"].ToString();
                            string rent = r["MonthlyRent"] != DBNull.Value ? Convert.ToDecimal(r["MonthlyRent"]).ToString("N0") : "0";
                            ddlProperty.Items.Add(new ListItem(pName + " - ₹" + rent + "/mo", r["PGId"].ToString()));
                        }
                    }
                }

                if (string.IsNullOrEmpty(txtMoveIn.Text))
                {
                    txtMoveIn.Text = DateTime.Today.AddDays(1).ToString("yyyy-MM-dd");
                }
            }
            catch { }
        }

        // ============================================================
        // Search & Filter Events
        // ============================================================
        protected void btnSearch_Click(object sender, EventArgs e)
        {
            CurrentPage = 0;
            LoadBookings();
            LoadSummaryStats();
        }

        protected void Filter_Changed(object sender, EventArgs e)
        {
            CurrentPage = 0;
            LoadBookings();
            LoadSummaryStats();
        }

        protected void btnReset_Click(object sender, EventArgs e)
        {
            txtSearch.Text = string.Empty;
            ddlStatusFilter.SelectedIndex = 0;
            ddlRange.SelectedIndex = 0;
            CurrentPage = 0;
            LoadBookings();
            LoadSummaryStats();
        }

        protected void pager_PageChanged(object sender, Controls.PageChangedEventArgs e)
        {
            CurrentPage = e.PageIndex;
            LoadBookings();
        }

        // ============================================================
        // Repeater Row Commands (View, Confirm, Mark Pending, Cancel, Delete)
        // ============================================================
        protected void rptBookings_ItemCommand(object source, RepeaterCommandEventArgs e)
        {
            int bookingId = Convert.ToInt32(e.CommandArgument);

            switch (e.CommandName)
            {
                case "ViewRow":
                    ShowBookingDetails(bookingId);
                    break;

                case "StatusConfirm":
                    UpdateBookingStatus(bookingId, "Confirmed");
                    UiHelper.ShowToast(this, "Confirmed", "Booking marked as Confirmed.", "success");
                    LoadBookings();
                    LoadSummaryStats();
                    break;

                case "StatusPending":
                    UpdateBookingStatus(bookingId, "Pending");
                    UiHelper.ShowToast(this, "Updated", "Booking marked as Pending.", "info");
                    LoadBookings();
                    LoadSummaryStats();
                    break;

                case "StatusCancel":
                    UpdateBookingStatus(bookingId, "Cancelled");
                    UiHelper.ShowToast(this, "Cancelled", "Booking has been cancelled.", "warning");
                    LoadBookings();
                    LoadSummaryStats();
                    break;

                case "DeleteRow":
                    DeleteBooking(bookingId);
                    UiHelper.ShowToast(this, "Deleted", "Booking deleted successfully.", "success");
                    LoadBookings();
                    LoadSummaryStats();
                    break;
            }
        }

        private void UpdateBookingStatus(int bookingId, string newStatus)
        {
            try
            {
                using (SqlConnection con = new SqlConnection(DbHelper.ConnectionString))
                {
                    con.Open();
                    using (SqlCommand cmd = new SqlCommand("UPDATE booking SET bookingstatus = @s WHERE bookingid = @id", con))
                    {
                        cmd.Parameters.AddWithValue("@s", newStatus);
                        cmd.Parameters.AddWithValue("@id", bookingId);
                        cmd.ExecuteNonQuery();
                    }
                }
            }
            catch { }
        }

        private void DeleteBooking(int bookingId)
        {
            try
            {
                using (SqlConnection con = new SqlConnection(DbHelper.ConnectionString))
                {
                    con.Open();
                    try
                    {
                        using (SqlCommand cmdPay = new SqlCommand("DELETE FROM payments WHERE BookingId = @id", con))
                        {
                            cmdPay.Parameters.AddWithValue("@id", bookingId);
                            cmdPay.ExecuteNonQuery();
                        }
                    }
                    catch { }

                    using (SqlCommand cmd = new SqlCommand("DELETE FROM booking WHERE bookingid = @id", con))
                    {
                        cmd.Parameters.AddWithValue("@id", bookingId);
                        cmd.ExecuteNonQuery();
                    }
                }
            }
            catch { }
        }

        // View Modal Details
        private void ShowBookingDetails(int bookingId)
        {
            try
            {
                using (SqlConnection con = new SqlConnection(DbHelper.ConnectionString))
                {
                    con.Open();
                    string query = @"
                        SELECT TOP 1 
                            b.bookingid AS Id,
                            ISNULL(b.bookingref, '#BK-' + CAST(b.bookingid AS VARCHAR(20))) AS BookingCode,
                            ISNULL(u.Username, 'Tenant') AS UserName,
                            ISNULL(p.PGName, 'PG Accommodation') AS PropertyName,
                            ISNULL(b.roomtype, 'Single Occupancy') AS RoomType,
                            ISNULL(b.movedate, GETDATE()) AS MoveInDate,
                            ISNULL(b.durationmonths, 1) AS DurationMonths,
                            ISNULL(b.totalamount, 0) AS Amount,
                            ISNULL(b.bookingstatus, 'Confirmed') AS Status,
                            ISNULL(b.bookingdate, GETDATE()) AS CreatedDate
                        FROM booking b
                        LEFT JOIN Users u ON b.userid = u.UserID
                        LEFT JOIN pgs p ON b.pgid = p.PGId
                        WHERE b.bookingid = @id";

                    using (SqlCommand cmd = new SqlCommand(query, con))
                    {
                        cmd.Parameters.AddWithValue("@id", bookingId);
                        using (SqlDataReader r = cmd.ExecuteReader())
                        {
                            if (r.Read())
                            {
                                litViewCode.Text = r["BookingCode"].ToString();
                                litViewUser.Text = r["UserName"].ToString();
                                litViewProperty.Text = r["PropertyName"].ToString();
                                litViewRoom.Text = r["RoomType"].ToString();
                                litViewMoveIn.Text = Convert.ToDateTime(r["MoveInDate"]).ToString("dd MMM yyyy");
                                litViewDuration.Text = r["DurationMonths"].ToString() + " Month" + (Convert.ToInt32(r["DurationMonths"]) == 1 ? "" : "s");
                                litViewAmount.Text = "₹" + Convert.ToDecimal(r["Amount"]).ToString("N0");
                                string status = r["Status"].ToString();
                                litViewStatus.Text = string.Format("<span class=\"badge {0}\">{1}</span>", GetStatusBadgeClass(status), status);
                                litViewCreated.Text = Convert.ToDateTime(r["CreatedDate"]).ToString("dd MMM yyyy, hh:mm tt");
                                pnlView.Visible = true;
                            }
                        }
                    }
                }
            }
            catch { }
        }

        protected void btnViewClose_Click(object sender, EventArgs e)
        {
            pnlView.Visible = false;
        }

        // ============================================================
        // Manual Booking Modal Events
        // ============================================================
        protected void btnManual_Click(object sender, EventArgs e)
        {
            PopulateModalDropdowns();
            lblModalError.Visible = false;
            pnlModal.Visible = true;
        }

        protected void btnCancel_Click(object sender, EventArgs e)
        {
            pnlModal.Visible = false;
        }

        protected void btnSave_Click(object sender, EventArgs e)
        {
            try
            {
                if (ddlUser.Items.Count == 0 || ddlProperty.Items.Count == 0)
                {
                    lblModalError.Text = "No user or property available to create a booking.";
                    lblModalError.Visible = true;
                    pnlModal.Visible = true;
                    return;
                }

                int userId = Convert.ToInt32(ddlUser.SelectedValue);
                int propertyId = Convert.ToInt32(ddlProperty.SelectedValue);
                string roomType = ddlRoom.SelectedValue;
                DateTime moveIn;
                if (!DateTime.TryParse(txtMoveIn.Text, out moveIn))
                {
                    moveIn = DateTime.Today.AddDays(1);
                }
                int duration = Convert.ToInt32(ddlDuration.SelectedValue);
                decimal amount = 0m;
                decimal.TryParse(txtAmount.Text, out amount);
                if (amount <= 0)
                {
                    lblModalError.Text = "Please enter a valid total booking amount.";
                    lblModalError.Visible = true;
                    pnlModal.Visible = true;
                    return;
                }
                string status = ddlStatus.SelectedValue;
                string bookingRef = "#PGF-" + DateTime.Now.Year + "-" + new Random().Next(1000, 9999);

                using (SqlConnection con = new SqlConnection(DbHelper.ConnectionString))
                {
                    con.Open();
                    string insertSql = @"
                        INSERT INTO booking (bookingref, userid, pgid, roomtype, movedate, durationmonths, monthlyrent, totalamount, bookingstatus, bookingdate)
                        VALUES (@ref, @u, @p, @room, @move, @dur, @rent, @amt, @s, GETDATE())";

                    using (SqlCommand cmd = new SqlCommand(insertSql, con))
                    {
                        cmd.Parameters.AddWithValue("@ref", bookingRef);
                        cmd.Parameters.AddWithValue("@u", userId);
                        cmd.Parameters.AddWithValue("@p", propertyId);
                        cmd.Parameters.AddWithValue("@room", roomType);
                        cmd.Parameters.AddWithValue("@move", moveIn);
                        cmd.Parameters.AddWithValue("@dur", duration);
                        cmd.Parameters.AddWithValue("@rent", Math.Round(amount / duration, 2));
                        cmd.Parameters.AddWithValue("@amt", amount);
                        cmd.Parameters.AddWithValue("@s", status);
                        cmd.ExecuteNonQuery();
                    }
                }

                pnlModal.Visible = false;
                UiHelper.ShowToast(this, "Success", "Manual booking created successfully!", "success");

                LoadBookings();
                LoadSummaryStats();
            }
            catch (Exception ex)
            {
                lblModalError.Text = "Error saving booking: " + ex.Message;
                lblModalError.Visible = true;
                pnlModal.Visible = true;
            }
        }

        // ============================================================
        // Helper methods for Repeater formatting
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
    }
}
