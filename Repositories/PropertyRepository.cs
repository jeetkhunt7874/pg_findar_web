using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using pg_findar.Data;
using pg_findar.Entities;

namespace pg_findar.Repositories
{
    public class PropertyRepository : BaseRepository<PgProperty>
    {
        protected override string TableName { get { return "Properties"; } }
        protected override string KeyName { get { return "PropertyId"; } }
        protected override string DefaultOrder { get { return " ORDER BY PropertyId"; } }
        protected override string SelectSql
        {
            get { return "SELECT PropertyId, Code, Name, Location, Rent, Rooms, Status, ImageUrl, CreatedDate FROM Properties"; }
        }

        protected override PgProperty Map(IDataRecord r)
        {
            return new PgProperty
            {
                Id = DbHelper.Int(r, "PropertyId"),
                Code = DbHelper.Str(r, "Code"),
                Name = DbHelper.Str(r, "Name"),
                Location = DbHelper.Str(r, "Location"),
                Rent = DbHelper.Dec(r, "Rent"),
                Rooms = DbHelper.Int(r, "Rooms"),
                Status = DbHelper.Str(r, "Status"),
                ImageUrl = DbHelper.Str(r, "ImageUrl"),
                CreatedDate = DbHelper.Date(r, "CreatedDate")
            };
        }

        public override int Insert(PgProperty p)
        {
            const string sql =
                "INSERT INTO Properties (Code, Name, Location, Rent, Rooms, Status, ImageUrl, CreatedDate) " +
                "VALUES (@code, @n, @l, @rent, @rooms, @s, @img, @c); SELECT CAST(SCOPE_IDENTITY() AS INT);";
            string code = string.IsNullOrWhiteSpace(p.Code) ? NextCode() : p.Code;
            return DbHelper.Scalar<int>(sql,
                DbHelper.Param("@code", code), DbHelper.Param("@n", p.Name), DbHelper.Param("@l", p.Location),
                DbHelper.Param("@rent", p.Rent), DbHelper.Param("@rooms", p.Rooms), DbHelper.Param("@s", p.Status),
                DbHelper.Param("@img", p.ImageUrl), DbHelper.Param("@c", p.CreatedDate == DateTime.MinValue ? DateTime.Now : p.CreatedDate));
        }

        public override bool Update(PgProperty p)
        {
            const string sql =
                "UPDATE Properties SET Name=@n, Location=@l, Rent=@rent, Rooms=@rooms, Status=@s, ImageUrl=@img WHERE PropertyId=@id";
            return DbHelper.Execute(sql,
                DbHelper.Param("@n", p.Name), DbHelper.Param("@l", p.Location), DbHelper.Param("@rent", p.Rent),
                DbHelper.Param("@rooms", p.Rooms), DbHelper.Param("@s", p.Status), DbHelper.Param("@img", p.ImageUrl),
                DbHelper.Param("@id", p.Id)) > 0;
        }

        /// <summary>Next free code in the PG-1024, PG-1025 ... sequence.</summary>
        private string NextCode()
        {
            int max = DbHelper.Scalar<int>("SELECT ISNULL(MAX(CAST(SUBSTRING(Code, 4, 10) AS INT)), 1023) FROM Properties");
            return "PG-" + (max + 1);
        }

        public List<PgProperty> Search(string text, string status)
        {
            var where = new List<string>();
            var ps = new List<SqlParameter>();
            if (!string.IsNullOrWhiteSpace(text))
            {
                where.Add("(Name LIKE @q OR Location LIKE @q OR Code LIKE @q)");
                ps.Add(DbHelper.Param("@q", "%" + text.Trim() + "%"));
            }
            if (!string.IsNullOrEmpty(status))
            {
                where.Add("Status = @s");
                ps.Add(DbHelper.Param("@s", status));
            }
            return Filtered(where, ps);
        }

        /// <summary>Status name -> number of properties. Every known status is present (0 if none).</summary>
        public Dictionary<string, int> GetStatusCounts()
        {
            var counts = new Dictionary<string, int>();
            foreach (string s in PropertyStatus.All) counts[s] = 0;

            var rows = DbHelper.Query<KeyValuePair<string, int>>(
                "SELECT Status, COUNT(*) AS Total FROM Properties GROUP BY Status",
                r => new KeyValuePair<string, int>(DbHelper.Str(r, "Status"), DbHelper.Int(r, "Total")));
            foreach (var row in rows) counts[row.Key] = row.Value;
            return counts;
        }
    }
}
