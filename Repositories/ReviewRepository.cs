using System;
using System.Collections.Generic;
using System.Data;
using pg_findar.Data;
using pg_findar.Entities;

namespace pg_findar.Repositories
{
    public class ReviewRepository : BaseRepository<PgReview>
    {
        protected override string TableName { get { return "reviews"; } }
        protected override string KeyName { get { return "ReviewId"; } }
        protected override string KeyAlias { get { return "r.ReviewId"; } }
        protected override string DefaultOrder { get { return " ORDER BY r.ReviewDate DESC, r.ReviewId DESC"; } }
        protected override string SelectSql
        {
            get
            {
                return "SELECT r.ReviewId, r.UserId, r.PGId AS PropertyId, " +
                       "ISNULL(u.Username, 'Anonymous') AS UserName, " +
                       "ISNULL(p.PGName, 'PG Accommodation') AS PropertyName, " +
                       "r.Rating, r.ReviewComment AS Comment, r.ReviewDate AS CreatedDate " +
                       "FROM reviews r " +
                       "LEFT JOIN Users u ON u.UserID = r.UserId " +
                       "LEFT JOIN pgs p ON p.PGId = r.PGId";
            }
        }

        protected override PgReview Map(IDataRecord r)
        {
            return new PgReview
            {
                Id = DbHelper.Int(r, "ReviewId"),
                UserId = DbHelper.Int(r, "UserId"),
                PropertyId = DbHelper.Int(r, "PropertyId"),
                UserName = DbHelper.Str(r, "UserName") ?? "Anonymous",
                PropertyName = DbHelper.Str(r, "PropertyName") ?? "PG Accommodation",
                Rating = DbHelper.Int(r, "Rating"),
                Comment = DbHelper.Str(r, "Comment") ?? "",
                CreatedDate = DbHelper.Date(r, "CreatedDate")
            };
        }

        public override int Insert(PgReview v)
        {
            const string sql =
                "INSERT INTO reviews (UserId, PGId, Rating, ReviewComment, ReviewDate) " +
                "VALUES (@u, @p, @r, @c, @d); SELECT CAST(SCOPE_IDENTITY() AS INT);";
            return DbHelper.Scalar<int>(sql,
                DbHelper.Param("@u", v.UserId), DbHelper.Param("@p", v.PropertyId), DbHelper.Param("@r", v.Rating),
                DbHelper.Param("@c", v.Comment), DbHelper.Param("@d", v.CreatedDate == DateTime.MinValue ? DateTime.Now : v.CreatedDate));
        }

        public override bool Update(PgReview v)
        {
            return DbHelper.Execute("UPDATE reviews SET Rating=@r, ReviewComment=@c WHERE ReviewId=@id",
                DbHelper.Param("@r", v.Rating), DbHelper.Param("@c", v.Comment), DbHelper.Param("@id", v.Id)) > 0;
        }

        public double AverageRating()
        {
            return DbHelper.Scalar<double>("SELECT ISNULL(AVG(CAST(Rating AS FLOAT)), 0.0) FROM reviews");
        }
    }
}
