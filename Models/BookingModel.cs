using System;

namespace pg_findar.Models
{
    [Serializable]
    public class BookingModel
    {
        public string BookingReference { get; set; } = "#PGF-" + DateTime.Now.Year + "-" + new Random().Next(1000, 9999);
        public int PGId { get; set; } = 1;
        public string PGName { get; set; } = "Green Nest PG";
        public string PGLocation { get; set; } = "Rajkot, Gujarat";
        public decimal MonthlyRent { get; set; } = 6500m;
        public decimal Deposit { get; set; } = 5000m;
        public decimal DocFee { get; set; } = 500m;

        public string FullName { get; set; }
        public string Phone { get; set; }
        public string Email { get; set; }
        public string Gender { get; set; } = "Male";
        public string RoomType { get; set; } = "Single Occupancy";
        public string MoveInDate { get; set; } = DateTime.Today.ToString("yyyy-MM-dd");
        public int DurationMonths { get; set; } = 1;
        public string PaymentMethod { get; set; } = "Cash on Delivery (COD)";

        public decimal TotalRent
        {
            get { return DurationMonths * MonthlyRent; }
        }

        public decimal GrandTotal
        {
            get { return TotalRent + Deposit + DocFee; }
        }
    }
}
