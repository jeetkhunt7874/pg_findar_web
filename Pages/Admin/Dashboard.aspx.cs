using System;
using System.Linq;
using System.Web.UI.WebControls;
using pg_findar.Entities;
using pg_findar.Helpers;
using pg_findar.Repositories;

namespace pg_findar.AdminPages
{
    public partial class AdminDashboard : AdminBasePage
    {
        private readonly BookingRepository _bookings = new BookingRepository();

        protected string AdminInitials
        {
            get
            {
                string[] parts = AdminName.Split(new[] { ' ' }, StringSplitOptions.RemoveEmptyEntries);
                return parts.Length == 0 ? "A" : string.Concat(parts.Take(2).Select(p => p.Substring(0, 1))).ToUpperInvariant();
            }
        }

        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack) LoadData();
        }

        protected override void LoadData()
        {
            DashboardStats stats = new DashboardService().Load();

            litUsers.Text = stats.TotalUsers.ToString("N0");
            litProperties.Text = stats.TotalProperties.ToString("N0");
            litBookings.Text = stats.TotalBookings.ToString("N0");
            litRevenue.Text = UiHelper.Money(stats.TotalRevenue);

            ShowGrowth(lblUsersGrowth, stats.UsersGrowth);
            ShowGrowth(lblPropertiesGrowth, stats.PropertiesGrowth);
            ShowGrowth(lblBookingsGrowth, stats.BookingsGrowth);
            ShowGrowth(lblRevenueGrowth, stats.RevenueGrowth);

            var recent = _bookings.GetRecent(5);
            rptRecent.DataSource = recent;
            rptRecent.DataBind();
            rptRecent.Visible = recent.Count > 0;
            pnlEmpty.Visible = recent.Count == 0;

            int pending = _bookings.CountByStatus(BookingStatus.Pending);
            lblBell.Text = pending.ToString();
            lblBell.Visible = pending > 0;
        }

        private static void ShowGrowth(Label label, double percent)
        {
            label.Text = UiHelper.GrowthText(percent);
            label.CssClass = UiHelper.GrowthCss(percent);
        }

        protected void btnReports_Click(object sender, EventArgs e)
        {
            // "Reports" quick action: download every booking as a CSV file.
            var rows = _bookings.GetAll().Select(b => new[]
            {
                b.BookingCode, b.UserName, b.PropertyName, b.RoomType,
                b.MoveInDate.ToString("yyyy-MM-dd"), b.DurationMonths.ToString(), b.Amount.ToString("0.00"), b.Status
            });
            CsvExporter.Send(Response, "bookings-report-" + DateTime.Today.ToString("yyyyMMdd") + ".csv",
                new[] { "Booking ID", "User", "Property", "Room Type", "Move-in", "Months", "Amount", "Status" }, rows);
        }
    }
}
