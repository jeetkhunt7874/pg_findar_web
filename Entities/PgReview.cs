using System;

namespace pg_findar.Entities
{
    [Serializable]
    public class PgReview : BaseEntity
    {
        private int _rating = 5;

        public int UserId { get; set; }
        public int PropertyId { get; set; }
        public string UserName { get; set; }
        public string PropertyName { get; set; }
        public string Comment { get; set; }

        /// <summary>Encapsulation: rating is always clamped to the 1..5 range.</summary>
        public int Rating
        {
            get { return _rating; }
            set { _rating = Math.Max(1, Math.Min(5, value)); }
        }

        public bool IsCritical { get { return Rating <= 2; } }

        public string CardCssClass { get { return IsCritical ? "review-card critical" : "review-card"; } }

        public override string DisplayName { get { return UserName; } }

        public override string StatusText { get { return Rating + "/5"; } }

        public override string StatusCssClass { get { return IsCritical ? "badge badge-red" : "badge badge-green"; } }
    }
}
