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
        protected override string TableName { get { return "pgs"; } }
        protected override string KeyName { get { return "PGId"; } }
        protected override string KeyAlias { get { return "p.PGId"; } }
        protected override string DefaultOrder { get { return " ORDER BY p.PGId ASC"; } }
        protected override string SelectSql
        {
            get
            {
                return "SELECT p.PGId AS PropertyId, " +
                       "'PG-' + CAST(1000 + p.PGId AS VARCHAR(20)) AS Code, " +
                       "p.PGName AS Name, " +
                       "ISNULL(p.City, 'Rajkot') + ', ' + ISNULL(p.Address, '') AS Location, " +
                       "p.MonthlyRent AS Rent, " +
                       "1 AS Rooms, " +
                       "CASE WHEN p.PGId > 0 THEN 'Active' ELSE 'Inactive' END AS Status, " +
                       "'' AS ImageUrl, " +
                       "GETDATE() AS CreatedDate, " +
                       "'PG' AS PropertyType, " +
                       "'All' AS Gender " +
                       "FROM pgs p";
            }
        }

        protected override PgProperty Map(IDataRecord r)
        {
            string name = DbHelper.Str(r, "Name") ?? DbHelper.Str(r, "PGName") ?? "";
            string img = DbHelper.Str(r, "ImageUrl");
            if (string.IsNullOrWhiteSpace(img))
            {
                img = "~/images/" + name + ".png";
            }

            return new PgProperty
            {
                Id = DbHelper.Int(r, "PropertyId") != 0 ? DbHelper.Int(r, "PropertyId") : DbHelper.Int(r, "PGId"),
                Code = DbHelper.Str(r, "Code") ?? ("PG-" + (1000 + DbHelper.Int(r, "PGId"))),
                Name = name,
                Location = DbHelper.Str(r, "Location") ?? DbHelper.Str(r, "Address") ?? "",
                Rent = DbHelper.Dec(r, "Rent") != 0 ? DbHelper.Dec(r, "Rent") : DbHelper.Dec(r, "MonthlyRent"),
                Rooms = DbHelper.Int(r, "Rooms") > 0 ? DbHelper.Int(r, "Rooms") : 1,
                Status = DbHelper.Str(r, "Status") ?? "Active",
                ImageUrl = img,
                CreatedDate = DbHelper.Date(r, "CreatedDate"),
                PropertyType = DbHelper.Str(r, "PropertyType") ?? "PG",
                Gender = DbHelper.Str(r, "Gender") ?? DbHelper.Str(r, "GenderAllowed") ?? "All"
            };
        }

        public override int Insert(PgProperty p)
        {
            string gender = string.IsNullOrWhiteSpace(p.Gender) ? "Boys" : p.Gender;
            string city = "Rajkot";
            string address = p.Location ?? "Rajkot";
            if (!string.IsNullOrEmpty(p.Location) && p.Location.Contains(","))
            {
                var parts = p.Location.Split(',');
                city = parts[0].Trim();
                address = parts[parts.Length - 1].Trim();
            }
            bool isActive = !string.Equals(p.Status, "Inactive", StringComparison.OrdinalIgnoreCase);

            const string pgsSql = @"
                INSERT INTO pgs (PGName, City, Address, GenderAllowed, MonthlyRent, SecurityDeposit, FoodIncluded, ContactPhone, Description, Rating, IsActive)
                VALUES (@name, @city, @addr, @gender, @rent, @deposit, 1, '+91 98765 43210', @desc, 4.5, @active);
                SELECT CAST(SCOPE_IDENTITY() AS INT);";

            int newPgId = DbHelper.Scalar<int>(pgsSql,
                DbHelper.Param("@name", p.Name),
                DbHelper.Param("@city", city),
                DbHelper.Param("@addr", address),
                DbHelper.Param("@gender", gender),
                DbHelper.Param("@rent", p.Rent),
                DbHelper.Param("@deposit", p.Rent),
                DbHelper.Param("@desc", "Comfortable, verified PG accommodation with modern amenities, WiFi, and healthy food."),
                DbHelper.Param("@active", isActive));

            if (newPgId > 0 && !string.IsNullOrWhiteSpace(p.ImageUrl))
            {
                try
                {
                    DbHelper.Execute(
                        "INSERT INTO pgimages (PGId, ImageUrl, Caption, IsPrimary) VALUES (@pgId, @url, 'Main Photo', 1)",
                        DbHelper.Param("@pgId", newPgId),
                        DbHelper.Param("@url", p.ImageUrl));
                }
                catch { }
            }

            return newPgId;
        }

        public override bool Update(PgProperty p)
        {
            string gender = string.IsNullOrWhiteSpace(p.Gender) ? "Boys" : p.Gender;
            string city = "Rajkot";
            string address = p.Location ?? "Rajkot";
            if (!string.IsNullOrEmpty(p.Location) && p.Location.Contains(","))
            {
                var parts = p.Location.Split(',');
                city = parts[0].Trim();
                address = parts[parts.Length - 1].Trim();
            }
            bool isActive = !string.Equals(p.Status, "Inactive", StringComparison.OrdinalIgnoreCase);

            const string sql = @"
                UPDATE pgs 
                SET PGName = @name, City = @city, Address = @addr, GenderAllowed = @gender, MonthlyRent = @rent, IsActive = @active 
                WHERE PGId = @id";

            bool ok = DbHelper.Execute(sql,
                DbHelper.Param("@name", p.Name),
                DbHelper.Param("@city", city),
                DbHelper.Param("@addr", address),
                DbHelper.Param("@gender", gender),
                DbHelper.Param("@rent", p.Rent),
                DbHelper.Param("@active", isActive),
                DbHelper.Param("@id", p.Id)) > 0;

            if (ok && !string.IsNullOrWhiteSpace(p.ImageUrl))
            {
                try
                {
                    int imgCount = DbHelper.Scalar<int>("SELECT COUNT(*) FROM pgimages WHERE PGId = @id", DbHelper.Param("@id", p.Id));
                    if (imgCount > 0)
                    {
                        DbHelper.Execute("UPDATE pgimages SET ImageUrl = @url WHERE PGId = @id AND IsPrimary = 1",
                            DbHelper.Param("@url", p.ImageUrl), DbHelper.Param("@id", p.Id));
                    }
                    else
                    {
                        DbHelper.Execute("INSERT INTO pgimages (PGId, ImageUrl, Caption, IsPrimary) VALUES (@id, @url, 'Main Photo', 1)",
                            DbHelper.Param("@id", p.Id), DbHelper.Param("@url", p.ImageUrl));
                    }
                }
                catch { }
            }

            return ok;
        }

        public override bool Delete(int id)
        {
            try
            {
                DbHelper.Execute("DELETE FROM SavedPGs WHERE PGId = @id", DbHelper.Param("@id", id));
                DbHelper.Execute("DELETE FROM pgimages WHERE PGId = @id", DbHelper.Param("@id", id));
                DbHelper.Execute("DELETE FROM payments WHERE BookingId IN (SELECT BookingId FROM booking WHERE PGId = @id)", DbHelper.Param("@id", id));
                DbHelper.Execute("DELETE FROM booking WHERE PGId = @id", DbHelper.Param("@id", id));
                DbHelper.Execute("DELETE FROM reviews WHERE PGId = @id", DbHelper.Param("@id", id));
                DbHelper.Execute("DELETE FROM rooms WHERE PGId = @id", DbHelper.Param("@id", id));
                DbHelper.Execute("DELETE FROM pgs WHERE PGId = @id", DbHelper.Param("@id", id));
                return true;
            }
            catch
            {
                return false;
            }
        }

        public List<PgProperty> Search(string text, string status)
        {
            var where = new List<string>();
            var ps = new List<SqlParameter>();
            if (!string.IsNullOrWhiteSpace(text))
            {
                where.Add("(p.PGName LIKE @q OR p.City LIKE @q OR p.Address LIKE @q OR CAST(p.PGId AS VARCHAR(20)) LIKE @id)");
                ps.Add(DbHelper.Param("@q", "%" + text.Trim() + "%"));
                ps.Add(DbHelper.Param("@id", "%" + text.Trim().TrimStart('#') + "%"));
            }
            if (!string.IsNullOrEmpty(status))
            {
                if (string.Equals(status, "Active", StringComparison.OrdinalIgnoreCase))
                {
                    where.Add("p.IsActive = 1");
                }
                else if (string.Equals(status, "Inactive", StringComparison.OrdinalIgnoreCase) ||
                         string.Equals(status, "Under Maintenance", StringComparison.OrdinalIgnoreCase))
                {
                    where.Add("p.IsActive = 0");
                }
            }
            return Filtered(where, ps);
        }

        /// <summary>Status name -> number of properties.</summary>
        public Dictionary<string, int> GetStatusCounts()
        {
            var counts = new Dictionary<string, int>();
            foreach (string s in PropertyStatus.All) counts[s] = 0;

            try
            {
                int active = DbHelper.Scalar<int>("SELECT COUNT(*) FROM pgs WHERE IsActive = 1");
                int inactive = DbHelper.Scalar<int>("SELECT COUNT(*) FROM pgs WHERE IsActive = 0");
                counts[PropertyStatus.Active] = active;
                counts[PropertyStatus.UnderMaintenance] = inactive;
            }
            catch { }

            return counts;
        }
    }
}
