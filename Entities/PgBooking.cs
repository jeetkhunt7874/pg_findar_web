using System;

namespace pg_findar.Entities
{
    [Serializable]
    public class PgBooking : BaseEntity
    {
        public int UserId { get; set; }
        public int PropertyId { get; set; }
        public string UserName { get; set; }
        public string PropertyName { get; set; }
        public string RoomType { get; set; }
        public DateTime MoveInDate { get; set; }
        public int DurationMonths { get; set; }
        public decimal Amount { get; set; }
        public string Status { get; set; }

        /// <summary>Public booking reference shown to the admin, e.g. #10928.</summary>
        public string BookingCode { get { return "#" + (10000 + Id); } }

        public string DurationText
        {
            get { return DurationMonths + (DurationMonths == 1 ? " Month" : " Months"); }
        }

        // Booking's "display name" is the tenant, so avatars show the tenant's initials.
        public override string DisplayName { get { return UserName; } }

        public override string StatusText { get { return Status; } }

        public override string StatusCssClass
        {
            get
            {
                switch (Status)
                {
                    case BookingStatus.Confirmed: return "badge badge-green";
                    case BookingStatus.Pending: return "badge badge-amber";
                    case BookingStatus.Cancelled: return "badge badge-red";
                    default: return "badge badge-muted";
                }
            }
        }
    }
}
