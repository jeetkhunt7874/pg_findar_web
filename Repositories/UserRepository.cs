using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using pg_findar.Data;
using pg_findar.Entities;
using pg_findar.Helpers;

namespace pg_findar.Repositories
{
    public class UserRepository : BaseRepository<AppUser>
    {
        protected override string TableName { get { return "Users"; } }
        protected override string KeyName { get { return "UserId"; } }
        protected override string DefaultOrder { get { return " ORDER BY UserId"; } }
        protected override string SelectSql
        {
            get
            {
                return "SELECT UserId, FullName, Email, Phone, PasswordHash, Role, IsActive, AvatarUrl, CreatedDate FROM Users";
            }
        }

        protected override AppUser Map(IDataRecord r)
        {
            return new AppUser
            {
                Id = DbHelper.Int(r, "UserId"),
                FullName = DbHelper.Str(r, "FullName"),
                Email = DbHelper.Str(r, "Email"),
                Phone = DbHelper.Str(r, "Phone"),
                PasswordHash = DbHelper.Str(r, "PasswordHash"),
                Role = DbHelper.Str(r, "Role"),
                IsActive = DbHelper.Bool(r, "IsActive"),
                AvatarUrl = DbHelper.Str(r, "AvatarUrl"),
                CreatedDate = DbHelper.Date(r, "CreatedDate")
            };
        }

        public override int Insert(AppUser u)
        {
            const string sql =
                "INSERT INTO Users (FullName, Email, Phone, PasswordHash, Role, IsActive, AvatarUrl, CreatedDate) " +
                "VALUES (@n, @e, @p, @h, @r, @a, @img, @c); SELECT CAST(SCOPE_IDENTITY() AS INT);";
            return DbHelper.Scalar<int>(sql,
                DbHelper.Param("@n", u.FullName), DbHelper.Param("@e", u.Email), DbHelper.Param("@p", u.Phone),
                DbHelper.Param("@h", u.PasswordHash), DbHelper.Param("@r", u.Role), DbHelper.Param("@a", u.IsActive),
                DbHelper.Param("@img", u.AvatarUrl), DbHelper.Param("@c", u.CreatedDate == DateTime.MinValue ? DateTime.Now : u.CreatedDate));
        }

        public override bool Update(AppUser u)
        {
            const string sql =
                "UPDATE Users SET FullName=@n, Email=@e, Phone=@p, Role=@r, IsActive=@a WHERE UserId=@id";
            return DbHelper.Execute(sql,
                DbHelper.Param("@n", u.FullName), DbHelper.Param("@e", u.Email), DbHelper.Param("@p", u.Phone),
                DbHelper.Param("@r", u.Role), DbHelper.Param("@a", u.IsActive), DbHelper.Param("@id", u.Id)) > 0;
        }

        public bool UpdatePassword(int id, string passwordHash)
        {
            return DbHelper.Execute("UPDATE Users SET PasswordHash=@h WHERE UserId=@id",
                DbHelper.Param("@h", passwordHash), DbHelper.Param("@id", id)) > 0;
        }

        public AppUser GetByEmail(string email)
        {
            string sql = SelectSql + " WHERE Email = @e";
            return DbHelper.Query<AppUser>(sql, Map, DbHelper.Param("@e", (email ?? "").Trim().ToLowerInvariant())).FirstOrDefault();
        }

        public bool EmailExists(string email, int excludeId)
        {
            return DbHelper.Scalar<int>("SELECT COUNT(*) FROM Users WHERE Email=@e AND UserId<>@id",
                DbHelper.Param("@e", (email ?? "").Trim().ToLowerInvariant()), DbHelper.Param("@id", excludeId)) > 0;
        }

        /// <summary>Returns the admin account for valid credentials, otherwise null.</summary>
        public AppUser ValidateAdmin(string email, string password)
        {
            AppUser user = GetByEmail(email);
            if (user == null || !user.IsAdmin || !user.IsActive) return null;
            return PasswordHelper.Verify(password, user.PasswordHash) ? user : null;
        }

        public List<AppUser> Search(string text, string role, string status)
        {
            var where = new List<string>();
            var ps = new List<SqlParameter>();
            if (!string.IsNullOrWhiteSpace(text))
            {
                where.Add("(FullName LIKE @q OR Email LIKE @q)");
                ps.Add(DbHelper.Param("@q", "%" + text.Trim() + "%"));
            }
            if (!string.IsNullOrEmpty(role))
            {
                where.Add("Role = @role");
                ps.Add(DbHelper.Param("@role", role));
            }
            if (status == "Active" || status == "Inactive")
            {
                where.Add("IsActive = @act");
                ps.Add(DbHelper.Param("@act", status == "Active"));
            }
            return Filtered(where, ps);
        }

        /// <summary>Total / Active / Inactive counts as a dictionary for the stat cards.</summary>
        public Dictionary<string, int> GetStats()
        {
            int total = Count();
            int active = DbHelper.Scalar<int>("SELECT COUNT(*) FROM Users WHERE IsActive = 1");
            return new Dictionary<string, int>
            {
                { "Total", total },
                { "Active", active },
                { "Inactive", total - active }
            };
        }
    }
}
