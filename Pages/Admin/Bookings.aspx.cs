using System;
using System.Globalization;
using System.Linq;
using System.Web.UI.WebControls;
using pg_findar.Controls;
using pg_findar.Entities;
using pg_findar.Helpers;
using pg_findar.Repositories;

namespace pg_findar.AdminPages
{
    public partial class AdminBookings : AdminBasePage
    {
        private const int PageSize = 4;
        private readonly BookingRepository _bookings = new BookingRepository();
        private readonly UserRepository _users = new UserRepository();
        private readonly PropertyRepository _properties = new PropertyRepository();

        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack) LoadData();
        }

        protected override void LoadData()
        {
            FillList(ddlStatusFilter, BookingStatus.All, "All Statuses");

            ddlRange.Items.Clear();
            ddlRange.Items.Add(new ListItem("All Time", BookingRepository.RangeAll));
            ddlRange.Items.Add(new ListItem("Next 30 Days", BookingRepository.RangeNext30));
            ddlRange.Items.Add(new ListItem("Last 30 Days", BookingRepository.RangeLast30));
            ddlRange.Items.Add(new ListItem("This Year", BookingRepository.RangeYear));

            FillList(ddlRoom, RoomTypes.All, null);
            FillList(ddlStatus, BookingStatus.All, null);
            ddlDuration.Items.Clear();
            foreach (int m in new[] { 1, 3, 6, 9, 12 }) ddlDuration.Items.Add(new ListItem(m + (m == 1 ? " Month" : " Months"), m.ToString()));
            ddlDuration.SelectedValue = "6";

            // QueryString state: the dashboard bell links here with ?status=Pending
            string status = Request.QueryString["status"];
            if (!string.IsNullOrEmpty(status) && ddlStatusFilter.Items.FindByValue(status) != null)
            {
                ddlStatusFilter.SelectedValue = status;
            }

            BindGrid();
        }

        private void BindGrid()
        {
            var all = _bookings.Search(txtSearch.Text, ddlStatusFilter.SelectedValue, ddlRange.SelectedValue);
            var page = PagedResult<PgBooking>.Create(all, CurrentPage, PageSize);
            CurrentPage = page.PageIndex;

            rptBookings.DataSource = page.Items;
            rptBookings.DataBind();
            rptBookings.Visible = page.Items.Count > 0;
            pnlEmpty.Visible = page.Items.Count == 0;
            pager.Bind(page.PageIndex, page.PageSize, page.TotalCount, "bookings");

            BindSummary();
        }

        private void BindSummary()
        {
            litRevenue.Text = UiHelper.Money(_bookings.RevenueThisMonth());
            litPending.Text = _bookings.CountByStatus(BookingStatus.Pending).ToString("N0");
            litNewUsers.Text = _users.CountCreatedBetween(DateTime.Today.AddDays(-6), DateTime.Today.AddDays(1)).ToString("N0");

            // Occupancy = occupied properties out of all properties that can take tenants (Active + Occupied).
            var counts = _properties.GetStatusCounts();
            int bookable = counts[PropertyStatus.Active] + counts[PropertyStatus.Occupied];
            double rate = bookable == 0 ? 0 : counts[PropertyStatus.Occupied] * 100d / bookable;
            litOccupancy.Text = Math.Round(rate).ToString("0", CultureInfo.InvariantCulture) + "%";
        }

        // ---------------- toolbar ----------------
        protected void btnSearch_Click(object sender, EventArgs e) { CurrentPage = 0; BindGrid(); }
        protected void Filter_Changed(object sender, EventArgs e) { CurrentPage = 0; BindGrid(); }

        protected void btnReset_Click(object sender, EventArgs e)
        {
            txtSearch.Text = string.Empty;
            ddlStatusFilter.SelectedIndex = 0;
            ddlRange.SelectedIndex = 0;
            CurrentPage = 0;
            BindGrid();
        }

        protected void pager_PageChanged(object sender, PageChangedEventArgs e)
        {
            CurrentPage = e.PageIndex;
            BindGrid();
        }

        protected void btnExport_Click(object sender, EventArgs e)
        {
            var rows = _bookings.Search(txtSearch.Text, ddlStatusFilter.SelectedValue, ddlRange.SelectedValue)
                .Select(b => new[]
                {
                    b.BookingCode, b.UserName, b.PropertyName, b.RoomType, b.MoveInDate.ToString("yyyy-MM-dd"),
                    b.DurationMonths.ToString(), b.Amount.ToString("0.00"), b.Status
                });
            CsvExporter.Send(Response, "bookings-" + DateTime.Today.ToString("yyyyMMdd") + ".csv",
                new[] { "Booking ID", "User", "Property", "Room Type", "Move-in", "Months", "Amount", "Status" }, rows);
        }

        // ---------------- row actions ----------------
        protected void rptBookings_ItemCommand(object source, RepeaterCommandEventArgs e)
        {
            int id = Convert.ToInt32(e.CommandArgument);

            switch (e.CommandName)
            {
                case "ViewRow":
                    ShowDetails(_bookings.GetById(id));
                    break;
                case BookingStatus.Confirmed:
                case BookingStatus.Pending:
                case BookingStatus.Cancelled:
                    if (_bookings.UpdateStatus(id, e.CommandName)) Flash("Booking marked as " + e.CommandName.ToLower() + ".", true);
                    BindGrid();
                    break;
                case "DeleteRow":
                    if (_bookings.Delete(id)) Flash("Booking deleted.", true);
                    BindGrid();
                    break;
            }
        }

        private void ShowDetails(PgBooking b)
        {
            if (b == null) return;
            litViewCode.Text = b.BookingCode;
            litViewUser.Text = Server.HtmlEncode(b.UserName);
            litViewProperty.Text = Server.HtmlEncode(b.PropertyName);
            litViewRoom.Text = Server.HtmlEncode(b.RoomType);
            litViewMoveIn.Text = b.MoveInDate.ToString("dd MMM yyyy", CultureInfo.InvariantCulture);
            litViewDuration.Text = b.DurationText;
            litViewAmount.Text = UiHelper.Money(b.Amount);
            litViewStatus.Text = "<span class=\"" + b.StatusCssClass + "\">" + Server.HtmlEncode(b.StatusText) + "</span>";
            litViewCreated.Text = b.CreatedDate.ToString("dd MMM yyyy, hh:mm tt", CultureInfo.InvariantCulture);
            pnlView.Visible = true;
        }

        protected void btnViewClose_Click(object sender, EventArgs e) { pnlView.Visible = false; }

        // ---------------- manual booking modal ----------------
        protected void btnManual_Click(object sender, EventArgs e)
        {
            // Dropdowns are filled each time so newly added users / properties always appear.
            ddlUser.Items.Clear();
            foreach (AppUser u in _users.GetAll().Where(x => x.IsActive)) ddlUser.Items.Add(new ListItem(u.FullName + " (" + u.Email + ")", u.Id.ToString()));

            ddlProperty.Items.Clear();
            foreach (PgProperty p in _properties.GetAll().Where(x => x.Status != PropertyStatus.Inactive))
            {
                ddlProperty.Items.Add(new ListItem(p.Name + " - " + UiHelper.Money(p.Rent) + "/mo", p.Id.ToString()));
            }

            txtMoveIn.Text = DateTime.Today.AddDays(7).ToString("yyyy-MM-dd");
            txtAmount.Text = string.Empty;
            ddlStatus.SelectedValue = BookingStatus.Confirmed;
            ShowError(lblModalError, null);
            pnlModal.Visible = true;
        }

        protected void btnCancel_Click(object sender, EventArgs e) { pnlModal.Visible = false; }

        protected void btnSave_Click(object sender, EventArgs e)
        {
            int userId, propertyId, months;
            DateTime moveIn;
            decimal amount = 0m;

            string error = null;
            if (!int.TryParse(ddlUser.SelectedValue, out userId)) error = "Please choose a tenant.";
            else if (!int.TryParse(ddlProperty.SelectedValue, out propertyId)) error = "Please choose a property.";
            else if (!DateTime.TryParse(txtMoveIn.Text, CultureInfo.InvariantCulture, DateTimeStyles.None, out moveIn)) error = "Please choose a valid move-in date.";
            else if (moveIn < DateTime.Today.AddYears(-1)) error = "Move-in date is too far in the past.";
            else if (txtAmount.Text.Trim().Length > 0 && (!decimal.TryParse(txtAmount.Text, out amount) || amount <= 0)) error = "Amount must be a number greater than zero.";

            if (error != null)
            {
                ShowError(lblModalError, error);
                return;
            }

            userId = int.Parse(ddlUser.SelectedValue);
            propertyId = int.Parse(ddlProperty.SelectedValue);
            months = int.Parse(ddlDuration.SelectedValue);
            moveIn = DateTime.Parse(txtMoveIn.Text, CultureInfo.InvariantCulture);

            if (amount <= 0)
            {
                PgProperty property = _properties.GetById(propertyId);
                amount = property == null ? 0m : property.Rent * months;
            }

            _bookings.Insert(new PgBooking
            {
                UserId = userId,
                PropertyId = propertyId,
                RoomType = ddlRoom.SelectedValue,
                MoveInDate = moveIn,
                DurationMonths = months,
                Amount = amount,
                Status = ddlStatus.SelectedValue
            });

            Flash("Booking created.", true);
            pnlModal.Visible = false;
            CurrentPage = 0;
            BindGrid();
        }
    }
}
