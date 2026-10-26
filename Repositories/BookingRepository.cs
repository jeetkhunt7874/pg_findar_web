using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using pg_findar.Data;
using pg_findar.Entities;

namespace pg_findar.Repositories
{
    public class BookingRepository : BaseRepository<PgBooking>
    {
        public const string RangeAll = "all";
        public const string RangeNext30 = "next30";
        public const string RangeLast30 = "last30";
        public const string RangeYear = "year";

        protected override string TableName { get { return "Bookings"; } }
        protected override string KeyName { get { return "BookingId"; } }
        protected override string KeyAlias { get { return "b.BookingId"; } }
        protected override string DefaultOrder { get { return " ORDER BY b.CreatedDate DESC, b.BookingId DESC"; } }
        protected override string SelectSql
        {
            get
            {
                return "SELECT b.BookingId, b.UserId, b.PropertyId, u.FullName AS UserName, p.Name AS PropertyName, " +
                       "b.RoomType, b.MoveInDate, b.DurationMonths, b.Amount, b.Status, b.CreatedDate " +
                       "FROM Bookings b " +
                       "INNER JOIN Users u ON u.UserId = b.UserId " +
                       "INNER JOIN Properties p ON p.PropertyId = b.PropertyId";
            }
        }

        protected override PgBooking Map(IDataRecord r)
        {
            return new PgBooking
            {
                Id = DbHelper.Int(r, "BookingId"),
                UserId = DbHelper.Int(r, "UserId"),
                PropertyId = DbHelper.Int(r, "PropertyId"),
                UserName = DbHelper.Str(r, "UserName"),
                PropertyName = DbHelper.Str(r, "PropertyName"),
                RoomType = DbHelper.Str(r, "RoomType"),
                MoveInDate = DbHelper.Date(r, "MoveInDate"),
                DurationMonths = DbHelper.Int(r, "DurationMonths"),
                Amount = DbHelper.Dec(r, "Amount"),
                Status = DbHelper.Str(r, "Status"),
                CreatedDate = DbHelper.Date(r, "CreatedDate")
            };
        }

        public override int Insert(PgBooking b)
        {
            const string sql =
                "INSERT INTO Bookings (UserId, PropertyId, RoomType, MoveInDate, DurationMonths, Amount, Status, CreatedDate) " +
                "VALUES (@u, @p, @room, @move, @dur, @amt, @s, @c); SELECT CAST(SCOPE_IDENTITY() AS INT);";
            return DbHelper.Scalar<int>(sql,
                DbHelper.Param("@u", b.UserId), DbHelper.Param("@p", b.PropertyId), DbHelper.Param("@room", b.RoomType),
                DbHelper.Param("@move", b.MoveInDate), DbHelper.Param("@dur", b.DurationMonths), DbHelper.Param("@amt", b.Amount),
                DbHelper.Param("@s", b.Status), DbHelper.Param("@c", b.CreatedDate == DateTime.MinValue ? DateTime.Now : b.CreatedDate));
        }

        public override bool Update(PgBooking b)
        {
            const string sql =
                "UPDATE Bookings SET UserId=@u, PropertyId=@p, RoomType=@room, MoveInDate=@move, DurationMonths=@dur, Amount=@amt, Status=@s WHERE BookingId=@id";
            return DbHelper.Execute(sql,
                DbHelper.Param("@u", b.UserId), DbHelper.Param("@p", b.PropertyId), DbHelper.Param("@room", b.RoomType),
                DbHelper.Param("@move", b.MoveInDate), DbHelper.Param("@dur", b.DurationMonths), DbHelper.Param("@amt", b.Amount),
                DbHelper.Param("@s", b.Status), DbHelper.Param("@id", b.Id)) > 0;
        }

        public bool UpdateStatus(int id, string status)
        {
            return DbHelper.Execute("UPDATE Bookings SET Status=@s WHERE BookingId=@id",
                DbHelper.Param("@s", status), DbHelper.Param("@id", id)) > 0;
        }

        public List<PgBooking> GetRecent(int count)
        {
            string sql = "SELECT TOP (" + Math.Max(1, count) + ") " + SelectSql.Substring("SELECT ".Length) + DefaultOrder;
            return DbHelper.Query<PgBooking>(sql, Map);
        }

        public List<PgBooking> Search(string text, string status, string range)
        {
            var where = new List<string>();
            var ps = new List<SqlParameter>();

            if (!string.IsNullOrWhiteSpace(text))
            {
                where.Add("(u.FullName LIKE @q OR p.Name LIKE @q OR CAST(b.BookingId + 10000 AS NVARCHAR(20)) LIKE @id)");
                ps.Add(DbHelper.Param("@q", "%" + text.Trim() + "%"));
                ps.Add(DbHelper.Param("@id", "%" + text.Trim().TrimStart('#') + "%"));
            }
            if (!string.IsNullOrEmpty(status))
            {
                where.Add("b.Status = @s");
                ps.Add(DbHelper.Param("@s", status));
            }

            DateTime today = DateTime.Today;
            switch (range)
            {
                case RangeNext30:
                    where.Add("b.MoveInDate >= @from AND b.MoveInDate <= @to");
                    ps.Add(DbHelper.Param("@from", today));
                    ps.Add(DbHelper.Param("@to", today.AddDays(30)));
                    break;
                case RangeLast30:
                    where.Add("b.CreatedDate >= @from");
                    ps.Add(DbHelper.Param("@from", today.AddDays(-30)));
                    break;
                case RangeYear:
                    where.Add("YEAR(b.CreatedDate) = @year");
                    ps.Add(DbHelper.Param("@year", today.Year));
                    break;
            }
            return Filtered(where, ps);
        }

        // ---- Aggregates used by the dashboard / bookings stat cards ----
        public decimal RevenueBetween(DateTime from, DateTime to)
        {
            return DbHelper.Scalar<decimal>(
                "SELECT SUM(Amount) FROM Bookings WHERE Status = 'Confirmed' AND CreatedDate >= @f AND CreatedDate < @t",
                DbHelper.Param("@f", from), DbHelper.Param("@t", to));
        }

        public decimal TotalRevenue()
        {
            return DbHelper.Scalar<decimal>("SELECT SUM(Amount) FROM Bookings WHERE Status = 'Confirmed'");
        }

        public decimal RevenueThisMonth()
        {
            DateTime first = new DateTime(DateTime.Today.Year, DateTime.Today.Month, 1);
            return RevenueBetween(first, DateTime.Today.AddDays(1));
        }

        public int CountByStatus(string status)
        {
            return DbHelper.Scalar<int>("SELECT COUNT(*) FROM Bookings WHERE Status = @s", DbHelper.Param("@s", status));
        }
    }
}
