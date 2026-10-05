using System;
using pg_findar.Helpers;

namespace pg_findar.Repositories
{
    /// <summary>Plain data object holding everything the dashboard stat cards need.</summary>
    public class DashboardStats
    {
        public int TotalUsers { get; set; }
        public int TotalProperties { get; set; }
        public int TotalBookings { get; set; }
        public decimal TotalRevenue { get; set; }
        public double UsersGrowth { get; set; }
        public double PropertiesGrowth { get; set; }
        public double BookingsGrowth { get; set; }
        public double RevenueGrowth { get; set; }
    }

    /// <summary>Composes the repositories to compute the dashboard numbers (last 30 days vs the 30 before).</summary>
    public class DashboardService
    {
        private readonly UserRepository _users = new UserRepository();
        private readonly PropertyRepository _properties = new PropertyRepository();
        private readonly BookingRepository _bookings = new BookingRepository();

        public DashboardStats Load()
        {
            DateTime tomorrow = DateTime.Today.AddDays(1);
            DateTime d30 = tomorrow.AddDays(-30);
            DateTime d60 = tomorrow.AddDays(-60);

            return new DashboardStats
            {
                TotalUsers = _users.Count(),
                TotalProperties = _properties.Count(),
                TotalBookings = _bookings.Count(),
                TotalRevenue = _bookings.TotalRevenue(),
                UsersGrowth = UiHelper.GrowthPercent(_users.CountCreatedBetween(d30, tomorrow), _users.CountCreatedBetween(d60, d30)),
                PropertiesGrowth = UiHelper.GrowthPercent(_properties.CountCreatedBetween(d30, tomorrow), _properties.CountCreatedBetween(d60, d30)),
                BookingsGrowth = UiHelper.GrowthPercent(_bookings.CountCreatedBetween(d30, tomorrow), _bookings.CountCreatedBetween(d60, d30)),
                RevenueGrowth = UiHelper.GrowthPercent(_bookings.RevenueBetween(d30, tomorrow), _bookings.RevenueBetween(d60, d30))
            };
        }
    }
}
