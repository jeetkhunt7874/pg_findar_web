using System;
using System.Collections.Generic;
using System.Data;
using pg_findar.Data;
using pg_findar.Entities;

namespace pg_findar.Repositories
{
    public class ReviewRepository : BaseRepository<PgReview>
    {
        protected override string TableName { get { return "Reviews"; } }
        protected override string KeyName { get { return "ReviewId"; } }
        protected override string KeyAlias { get { return "r.ReviewId"; } }
        protected override string DefaultOrder { get { return " ORDER BY r.CreatedDate DESC, r.ReviewId DESC"; } }
        protected override string SelectSql
        {
            get
            {
                return "SELECT r.ReviewId, r.UserId, r.PropertyId, u.FullName AS UserName, p.Name AS PropertyName, " +
                       "r.Rating, r.Comment, r.CreatedDate " +
                       "FROM Reviews r " +
                       "INNER JOIN Users u ON u.UserId = r.UserId " +
                       "INNER JOIN Properties p ON p.PropertyId = r.PropertyId";
            }
        }

        protected override PgReview Map(IDataRecord r)
        {
            return new PgReview
            {
                Id = DbHelper.Int(r, "ReviewId"),
                UserId = DbHelper.Int(r, "UserId"),
                PropertyId = DbHelper.Int(r, "PropertyId"),
                UserName = DbHelper.Str(r, "UserName"),
                PropertyName = DbHelper.Str(r, "PropertyName"),
                Rating = DbHelper.Int(r, "Rating"),
                Comment = DbHelper.Str(r, "Comment"),
                CreatedDate = DbHelper.Date(r, "CreatedDate")
            };
        }

        public override int Insert(PgReview v)
        {
            const string sql =
                "INSERT INTO Reviews (UserId, PropertyId, Rating, Comment, CreatedDate) " +
                "VALUES (@u, @p, @r, @c, @d); SELECT CAST(SCOPE_IDENTITY() AS INT);";
            return DbHelper.Scalar<int>(sql,
                DbHelper.Param("@u", v.UserId), DbHelper.Param("@p", v.PropertyId), DbHelper.Param("@r", v.Rating),
                DbHelper.Param("@c", v.Comment), DbHelper.Param("@d", v.CreatedDate == DateTime.MinValue ? DateTime.Now : v.CreatedDate));
        }

        public override bool Update(PgReview v)
        {
            return DbHelper.Execute("UPDATE Reviews SET Rating=@r, Comment=@c WHERE ReviewId=@id",
                DbHelper.Param("@r", v.Rating), DbHelper.Param("@c", v.Comment), DbHelper.Param("@id", v.Id)) > 0;
        }

        public double AverageRating()
        {
            return DbHelper.Scalar<double>("SELECT AVG(CAST(Rating AS FLOAT)) FROM Reviews");
        }
    }
}
