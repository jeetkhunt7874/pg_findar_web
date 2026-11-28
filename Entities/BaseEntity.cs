using System;

namespace pg_findar.Entities
{
    /// <summary>Anything that can be shown as a coloured status badge in the admin UI.</summary>
    public interface IStatusBadge
    {
        string StatusText { get; }
        string StatusCssClass { get; }
    }

    /// <summary>
    /// Abstract parent of every database entity (Abstraction + Inheritance).
    /// Child classes MUST supply DisplayName / StatusText and MAY override the CSS and initials logic (Polymorphism).
    /// </summary>
    [Serializable]
    public abstract class BaseEntity : IStatusBadge
    {
        public int Id { get; set; }
        public DateTime CreatedDate { get; set; }

        public abstract string DisplayName { get; }
        public abstract string StatusText { get; }

        public virtual string StatusCssClass
        {
            get { return "badge badge-muted"; }
        }

        public virtual string Initials
        {
            get
            {
                string name = (DisplayName ?? string.Empty).Trim();
                if (name.Length == 0) return "?";
                string[] parts = name.Split(new[] { ' ' }, StringSplitOptions.RemoveEmptyEntries);
                if (parts.Length == 1) return parts[0].Substring(0, 1).ToUpperInvariant();
                return (parts[0].Substring(0, 1) + parts[1].Substring(0, 1)).ToUpperInvariant();
            }
        }

        /// <summary>Picks one of five avatar colours so the same person always gets the same colour.</summary>
        public string AvatarCssClass
        {
            get { return "av-" + (Math.Abs(Id) % 5); }
        }

        public virtual string GetSummary()
        {
            return DisplayName + " (#" + Id + ")";
        }
    }

    // Allowed values kept in one place so pages / repositories never hard-code strings twice.
    public static class UserRoles
    {
        public const string User = "User";
        public const string Admin = "Admin";
        public static readonly string[] All = { User, Admin };
    }

    public static class PropertyStatus
    {
        public const string Active = "Active";
        public const string Occupied = "Occupied";
        public const string UnderMaintenance = "Under Maintenance";
        public const string Inactive = "Inactive";
        public static readonly string[] All = { Active, Occupied, UnderMaintenance, Inactive };
    }

    public static class BookingStatus
    {
        public const string Confirmed = "Confirmed";
        public const string Pending = "Pending";
        public const string Cancelled = "Cancelled";
        public static readonly string[] All = { Confirmed, Pending, Cancelled };
    }

    public static class RoomTypes
    {
        public static readonly string[] All = { "Single Sharing", "Double Sharing", "Triple Sharing", "Private Room" };
    }
}
