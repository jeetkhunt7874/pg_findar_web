using System;

namespace pg_findar.Entities
{
    [Serializable]
    public class PgProperty : BaseEntity
    {
        public string Code { get; set; }
        public string Name { get; set; }
        public string Location { get; set; }
        public decimal Rent { get; set; }
        public int Rooms { get; set; }
        public string Status { get; set; }
        public string ImageUrl { get; set; }
        public string PropertyType { get; set; }
        public string Gender { get; set; }

        public override string DisplayName { get { return Name; } }

        public override string StatusText { get { return Status; } }

        public override string StatusCssClass
        {
            get
            {
                switch (Status)
                {
                    case PropertyStatus.Active: return "badge badge-warm";
                    case PropertyStatus.Occupied: return "badge badge-green";
                    case PropertyStatus.UnderMaintenance: return "badge badge-red";
                    default: return "badge badge-muted";
                }
            }
        }

        public bool HasImage
        {
            get { return !string.IsNullOrWhiteSpace(ImageUrl); }
        }
    }
}
