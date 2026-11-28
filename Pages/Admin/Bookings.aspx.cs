using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Web.UI.WebControls;
using pg_findar.Controls;
using pg_findar.Data;
using pg_findar.Helpers;

namespace pg_findar.AdminPages
{
    public partial class AdminBookings : AdminBasePage
    {
        private const int PageSize = 10;

        protected void Page_Load(object sender, EventArgs e)
        {
            DbInitializer.EnsureReady();
            if (IsPostBack) return;

            string statusParam = Request.QueryString["status"];
            if (!string.IsNullOrEmpty(statusParam) && ddlStatusFilter.Items.FindByValue(statusParam) != null)
                ddlStatusFilter.SelectedValue = statusParam;

            LoadBookings();
            LoadSummaryStats();
            PopulateModalDropdowns();
        }

        private void LoadBookings()
        {
            try
            {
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

                List<SqlParameter> ps = new List<SqlParameter>();
                string text = txtSearch.Text.Trim();
                string status = ddlStatusFilter.SelectedValue;
                string range = ddlRange.SelectedValue;

                if (!string.IsNullOrEmpty(text))
                {
                    query += " AND (u.Username LIKE @q OR p.PGName LIKE @q OR b.bookingref LIKE @q OR CAST(b.bookingid AS VARCHAR(20)) LIKE @q)";
                    ps.Add(DbHelper.Param("@q", "%" + text + "%"));
                }
                if (!string.IsNullOrEmpty(status))
                {
                    query += " AND b.bookingstatus = @status";
                    ps.Add(DbHelper.Param("@status", status));
                }
                if (range == "next30")
                {
                    query += " AND b.movedate >= @today AND b.movedate <= @next30";
                    ps.Add(DbHelper.Param("@today", DateTime.Today));
                    ps.Add(DbHelper.Param("@next30", DateTime.Today.AddDays(30)));
                }
                else if (range == "last30")
                {
                    query += " AND b.bookingdate >= @last30";
                    ps.Add(DbHelper.Param("@last30", DateTime.Today.AddDays(-30)));
                }
                else if (range == "year")
                {
                    query += " AND YEAR(b.bookingdate) = YEAR(GETDATE())";
                }

                query += " ORDER BY b.bookingid DESC";
                DataTable dt = DbHelper.GetDataTable(query, ps.ToArray());

                int totalCount = dt.Rows.Count;
                if (CurrentPage * PageSize >= totalCount && CurrentPage > 0) CurrentPage = 0;

                rptBookings.DataSource = DbHelper.SlicePage(dt, CurrentPage, PageSize);
                rptBookings.DataBind();
                rptBookings.Visible = totalCount > 0;
                pnlEmpty.Visible = totalCount == 0;
                pager.Bind(CurrentPage, PageSize, totalCount, "bookings");
            }
            catch
            {
                rptBookings.Visible = false;
                pnlEmpty.Visible = true;
                pager.Bind(0, PageSize, 0, "bookings");
            }
        }

        private void LoadSummaryStats()
        {
            try
            {
                litRevenue.Text = "₹" + DbHelper.ScalarDecimal("SELECT ISNULL(SUM(totalamount), 0) FROM booking WHERE bookingstatus IN ('Confirmed', 'Paid')").ToString("N0");
                litPending.Text = DbHelper.ScalarInt("SELECT COUNT(*) FROM booking WHERE bookingstatus = 'Pending'").ToString();
                litOccupancy.Text = DbHelper.ScalarInt("SELECT COUNT(*) FROM booking").ToString("N0");
                litNewUsers.Text = DbHelper.ScalarInt("SELECT COUNT(*) FROM booking WHERE bookingstatus IN ('Confirmed', 'Paid')").ToString("N0");
            }
            catch
            {
                litRevenue.Text = "₹0";
                litPending.Text = "0";
                litOccupancy.Text = "0";
                litNewUsers.Text = "0";
            }
        }

        private void PopulateModalDropdowns()
        {
            try
            {
                ddlUser.Items.Clear();
                DataTable users = DbHelper.GetDataTable("SELECT UserID, Username, ISNULL(Email, '') AS Email FROM Users ORDER BY Username");
                foreach (DataRow r in users.Rows)
                    ddlUser.Items.Add(new ListItem(r["Username"] + " (" + r["Email"] + ")", r["UserID"].ToString()));

                ddlProperty.Items.Clear();
                DataTable pgs = DbHelper.GetDataTable("SELECT PGId, PGName, ISNULL(MonthlyRent, 0) AS MonthlyRent FROM pgs WHERE ISNULL(IsActive, 1) = 1 ORDER BY PGName");
                foreach (DataRow r in pgs.Rows)
                    ddlProperty.Items.Add(new ListItem(r["PGName"] + " - ₹" + Convert.ToDecimal(r["MonthlyRent"]).ToString("N0") + "/mo", r["PGId"].ToString()));

                if (string.IsNullOrEmpty(txtMoveIn.Text))
                    txtMoveIn.Text = DateTime.Today.AddDays(1).ToString("yyyy-MM-dd");
            }
            catch { }
        }

        protected void btnSearch_Click(object sender, EventArgs e) { CurrentPage = 0; LoadBookings(); LoadSummaryStats(); }
        protected void Filter_Changed(object sender, EventArgs e) { CurrentPage = 0; LoadBookings(); LoadSummaryStats(); }

        protected void btnReset_Click(object sender, EventArgs e)
        {
            txtSearch.Text = string.Empty;
            ddlStatusFilter.SelectedIndex = 0;
            ddlRange.SelectedIndex = 0;
            CurrentPage = 0;
            LoadBookings();
            LoadSummaryStats();
        }

        protected void pager_PageChanged(object sender, PageChangedEventArgs e)
        {
            CurrentPage = e.PageIndex;
            LoadBookings();
        }

        protected void rptBookings_ItemCommand(object source, RepeaterCommandEventArgs e)
        {
            int bookingId;
            if (!int.TryParse(Convert.ToString(e.CommandArgument), out bookingId)) return;

            switch (e.CommandName)
            {
                case "ViewRow":
                    ShowBookingDetails(bookingId);
                    break;
                case "StatusConfirm":
                    ChangeStatus(bookingId, "Confirmed", "Confirmed", "Booking marked as Confirmed.", "success");
                    break;
                case "StatusPending":
                    ChangeStatus(bookingId, "Pending", "Updated", "Booking marked as Pending.", "info");
                    break;
                case "StatusCancel":
                    ChangeStatus(bookingId, "Cancelled", "Cancelled", "Booking has been cancelled.", "warning");
                    break;
                case "DeleteRow":
                    DeleteBooking(bookingId);
                    UiHelper.ShowToast(this, "Deleted", "Booking deleted successfully.", "success");
                    LoadBookings();
                    LoadSummaryStats();
                    break;
            }
        }

        private void ChangeStatus(int bookingId, string newStatus, string title, string msg, string toastType)
        {
            try
            {
                DbHelper.Execute("UPDATE booking SET bookingstatus = @s WHERE bookingid = @id",
                    DbHelper.Param("@s", newStatus), DbHelper.Param("@id", bookingId));
            }
            catch { }
            UiHelper.ShowToast(this, title, msg, toastType);
            LoadBookings();
            LoadSummaryStats();
        }

        private static void DeleteBooking(int bookingId)
        {
            try { DbHelper.Execute("DELETE FROM payments WHERE BookingId = @id", DbHelper.Param("@id", bookingId)); } catch { }
            try { DbHelper.Execute("DELETE FROM booking WHERE bookingid = @id", DbHelper.Param("@id", bookingId)); } catch { }
        }

        private void ShowBookingDetails(int bookingId)
        {
            try
            {
                DataTable dt = DbHelper.GetDataTable(@"
                    SELECT TOP 1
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
                    WHERE b.bookingid = @id",
                    DbHelper.Param("@id", bookingId));

                if (dt.Rows.Count == 0) return;
                DataRow r = dt.Rows[0];
                int months = Convert.ToInt32(r["DurationMonths"]);
                string status = r["Status"].ToString();

                litViewCode.Text = Server.HtmlEncode(r["BookingCode"].ToString());
                litViewUser.Text = Server.HtmlEncode(r["UserName"].ToString());
                litViewProperty.Text = Server.HtmlEncode(r["PropertyName"].ToString());
                litViewRoom.Text = Server.HtmlEncode(r["RoomType"].ToString());
                litViewMoveIn.Text = Convert.ToDateTime(r["MoveInDate"]).ToString("dd MMM yyyy");
                litViewDuration.Text = months + " Month" + (months == 1 ? "" : "s");
                litViewAmount.Text = "₹" + Convert.ToDecimal(r["Amount"]).ToString("N0");
                litViewStatus.Text = string.Format("<span class=\"badge {0}\">{1}</span>", GetStatusBadgeClass(status), Server.HtmlEncode(status));
                litViewCreated.Text = Convert.ToDateTime(r["CreatedDate"]).ToString("dd MMM yyyy, hh:mm tt");
                pnlView.Visible = true;
            }
            catch { }
        }

        protected void btnViewClose_Click(object sender, EventArgs e) { pnlView.Visible = false; }

        protected void btnManual_Click(object sender, EventArgs e)
        {
            PopulateModalDropdowns();
            lblModalError.Visible = false;
            pnlModal.Visible = true;
        }

        protected void btnCancel_Click(object sender, EventArgs e) { pnlModal.Visible = false; }

        protected void btnSave_Click(object sender, EventArgs e)
        {
            try
            {
                if (ddlUser.Items.Count == 0 || ddlProperty.Items.Count == 0)
                {
                    ShowError(lblModalError, "No user or property available to create a booking.");
                    pnlModal.Visible = true;
                    return;
                }

                decimal amount;
                if (!decimal.TryParse(txtAmount.Text, out amount) || amount <= 0)
                {
                    ShowError(lblModalError, "Please enter a valid total booking amount.");
                    pnlModal.Visible = true;
                    return;
                }

                int duration = Convert.ToInt32(ddlDuration.SelectedValue);
                DateTime moveIn;
                if (!DateTime.TryParse(txtMoveIn.Text, out moveIn)) moveIn = DateTime.Today.AddDays(1);
                string bookingRef = "#PGF-" + DateTime.Now.Year + "-" + new Random().Next(1000, 9999);

                DbHelper.Execute(
                    "INSERT INTO booking (bookingref, userid, pgid, roomtype, movedate, durationmonths, monthlyrent, totalamount, bookingstatus, bookingdate) " +
                    "VALUES (@ref, @u, @p, @room, @move, @dur, @rent, @amt, @s, GETDATE())",
                    DbHelper.Param("@ref", bookingRef),
                    DbHelper.Param("@u", Convert.ToInt32(ddlUser.SelectedValue)),
                    DbHelper.Param("@p", Convert.ToInt32(ddlProperty.SelectedValue)),
                    DbHelper.Param("@room", ddlRoom.SelectedValue),
                    DbHelper.Param("@move", moveIn),
                    DbHelper.Param("@dur", duration),
                    DbHelper.Param("@rent", Math.Round(amount / duration, 2)),
                    DbHelper.Param("@amt", amount),
                    DbHelper.Param("@s", ddlStatus.SelectedValue));

                pnlModal.Visible = false;
                UiHelper.ShowToast(this, "Success", "Manual booking created successfully!", "success");
                LoadBookings();
                LoadSummaryStats();
            }
            catch (Exception ex)
            {
                ShowError(lblModalError, "Error saving booking: " + ex.Message);
                pnlModal.Visible = true;
            }
        }

        public string GetInitials(object nameObj) { return UiHelper.GetInitials(nameObj); }
        public string GetAvatarClass(int index) { return UiHelper.GetAvatarClass(index); }
        public string GetStatusBadgeClass(object statusObj) { return UiHelper.GetBookingBadgeClass(statusObj, true); }
    }
}
