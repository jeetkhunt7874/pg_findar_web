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

        protected override string TableName { get { return "booking"; } }
        protected override string KeyName { get { return "bookingid"; } }
        protected override string KeyAlias { get { return "b.bookingid"; } }
        protected override string DefaultOrder { get { return " ORDER BY b.bookingid DESC"; } }
        protected override string SelectSql
        {
            get
            {
                return "SELECT b.bookingid AS BookingId, b.bookingref AS BookingReference, b.userid AS UserId, b.pgid AS PropertyId, " +
                       "ISNULL(u.Username, 'Tenant') AS UserName, " +
                       "ISNULL(p.PGName, 'PG Accommodation') AS PropertyName, " +
                       "b.roomtype AS RoomType, b.movedate AS MoveInDate, b.durationmonths AS DurationMonths, b.totalamount AS Amount, " +
                       "b.bookingstatus AS Status, b.bookingdate AS CreatedDate " +
                       "FROM booking b " +
                       "LEFT JOIN Users u ON u.UserID = b.userid " +
                       "LEFT JOIN pgs p ON p.PGId = b.pgid";
            }
        }

        protected override PgBooking Map(IDataRecord r)
        {
            return new PgBooking
            {
                Id = DbHelper.Int(r, "BookingId"),
                UserId = DbHelper.Int(r, "UserId"),
                PropertyId = DbHelper.Int(r, "PropertyId"),
                UserName = DbHelper.Str(r, "UserName") ?? "Tenant",
                PropertyName = DbHelper.Str(r, "PropertyName") ?? "PG Accommodation",
                RoomType = DbHelper.Str(r, "RoomType") ?? "Single Sharing",
                MoveInDate = DbHelper.Date(r, "MoveInDate"),
                DurationMonths = DbHelper.Int(r, "DurationMonths") > 0 ? DbHelper.Int(r, "DurationMonths") : 1,
                Amount = DbHelper.Dec(r, "Amount"),
                Status = DbHelper.Str(r, "Status") ?? "Confirmed",
                CreatedDate = DbHelper.Date(r, "CreatedDate")
            };
        }

        public override int Insert(PgBooking b)
        {
            string bookingRef = "#PGF-" + DateTime.Now.Year + "-" + new Random().Next(1000, 9999);
            const string sql =
                "INSERT INTO booking (bookingref, userid, pgid, roomtype, movedate, durationmonths, monthlyrent, totalamount, bookingstatus, bookingdate) " +
                "VALUES (@ref, @u, @p, @room, @move, @dur, @rent, @amt, @s, @c); SELECT CAST(SCOPE_IDENTITY() AS INT);";
            return DbHelper.Scalar<int>(sql,
                DbHelper.Param("@ref", bookingRef),
                DbHelper.Param("@u", b.UserId),
                DbHelper.Param("@p", b.PropertyId),
                DbHelper.Param("@room", string.IsNullOrEmpty(b.RoomType) ? "Single Sharing" : b.RoomType),
                DbHelper.Param("@move", b.MoveInDate == DateTime.MinValue ? DateTime.Today.AddDays(1) : b.MoveInDate),
                DbHelper.Param("@dur", b.DurationMonths > 0 ? b.DurationMonths : 1),
                DbHelper.Param("@rent", b.Amount),
                DbHelper.Param("@amt", b.Amount),
                DbHelper.Param("@s", string.IsNullOrEmpty(b.Status) ? "Confirmed" : b.Status),
                DbHelper.Param("@c", b.CreatedDate == DateTime.MinValue ? DateTime.Now : b.CreatedDate));
        }

        public override bool Update(PgBooking b)
        {
            const string sql =
                "UPDATE booking SET userid=@u, pgid=@p, roomtype=@room, movedate=@move, durationmonths=@dur, totalamount=@amt, bookingstatus=@s WHERE bookingid=@id";
            return DbHelper.Execute(sql,
                DbHelper.Param("@u", b.UserId), DbHelper.Param("@p", b.PropertyId), DbHelper.Param("@room", b.RoomType),
                DbHelper.Param("@move", b.MoveInDate), DbHelper.Param("@dur", b.DurationMonths), DbHelper.Param("@amt", b.Amount),
                DbHelper.Param("@s", b.Status), DbHelper.Param("@id", b.Id)) > 0;
        }

        public bool UpdateStatus(int id, string status)
        {
            return DbHelper.Execute("UPDATE booking SET bookingstatus=@s WHERE bookingid=@id",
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
                where.Add("(u.Username LIKE @q OR p.PGName LIKE @q OR b.bookingref LIKE @q OR CAST(b.bookingid AS NVARCHAR(20)) LIKE @id)");
                ps.Add(DbHelper.Param("@q", "%" + text.Trim() + "%"));
                ps.Add(DbHelper.Param("@id", "%" + text.Trim().TrimStart('#') + "%"));
            }
            if (!string.IsNullOrEmpty(status))
            {
                where.Add("b.bookingstatus = @s");
                ps.Add(DbHelper.Param("@s", status));
            }

            DateTime today = DateTime.Today;
            switch (range)
            {
                case RangeNext30:
                    where.Add("b.movedate >= @from AND b.movedate <= @to");
                    ps.Add(DbHelper.Param("@from", today));
                    ps.Add(DbHelper.Param("@to", today.AddDays(30)));
                    break;
                case RangeLast30:
                    where.Add("b.bookingdate >= @from");
                    ps.Add(DbHelper.Param("@from", today.AddDays(-30)));
                    break;
                case RangeYear:
                    where.Add("YEAR(b.bookingdate) = @year");
                    ps.Add(DbHelper.Param("@year", today.Year));
                    break;
            }
            return Filtered(where, ps);
        }

        // ---- Aggregates used by the dashboard / bookings stat cards ----
        public decimal RevenueBetween(DateTime from, DateTime to)
        {
            return DbHelper.Scalar<decimal>(
                "SELECT ISNULL(SUM(totalamount), 0) FROM booking WHERE bookingstatus = 'Confirmed' AND bookingdate >= @f AND bookingdate < @t",
                DbHelper.Param("@f", from), DbHelper.Param("@t", to));
        }

        public decimal TotalRevenue()
        {
            return DbHelper.Scalar<decimal>("SELECT ISNULL(SUM(totalamount), 0) FROM booking WHERE bookingstatus = 'Confirmed'");
        }

        public decimal RevenueThisMonth()
        {
            DateTime first = new DateTime(DateTime.Today.Year, DateTime.Today.Month, 1);
            return RevenueBetween(first, DateTime.Today.AddDays(1));
        }

        public int CountByStatus(string status)
        {
            return DbHelper.Scalar<int>("SELECT COUNT(*) FROM booking WHERE bookingstatus = @s", DbHelper.Param("@s", status));
        }
    }
}
