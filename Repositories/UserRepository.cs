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
        protected override string KeyName { get { return "UserID"; } }
        protected override string DefaultOrder { get { return " ORDER BY UserID"; } }
        protected override string SelectSql
        {
            get
            {
                return "SELECT UserID, Username, Email, phone, password, gender, profilePic, userRole, createdAt FROM Users";
            }
        }

        protected override AppUser Map(IDataRecord r)
        {
            string uname = DbHelper.Str(r, "Username") ?? DbHelper.Str(r, "FullName") ?? "";
            string role = DbHelper.Str(r, "userRole") ?? DbHelper.Str(r, "Role") ?? "User";
            string pwd = DbHelper.Str(r, "password") ?? DbHelper.Str(r, "PasswordHash") ?? "";
            string phone = DbHelper.Str(r, "phone") ?? DbHelper.Str(r, "Phone") ?? "";
            string pic = DbHelper.Str(r, "profilePic") ?? DbHelper.Str(r, "AvatarUrl") ?? "";
            DateTime dt = DbHelper.Date(r, "createdAt");
            if (dt == DateTime.MinValue) dt = DbHelper.Date(r, "CreatedDate");

            return new AppUser
            {
                Id = DbHelper.Int(r, "UserID") != 0 ? DbHelper.Int(r, "UserID") : DbHelper.Int(r, "UserId"),
                Username = uname,
                Email = DbHelper.Str(r, "Email"),
                Phone = phone,
                Password = pwd,
                UserRole = role,
                Gender = DbHelper.Str(r, "gender") ?? "Male",
                ProfilePic = pic,
                IsActive = true,
                CreatedAt = dt == DateTime.MinValue ? DateTime.Now : dt
            };
        }

        public override int Insert(AppUser u)
        {
            const string sql =
                "INSERT INTO Users (Username, Email, phone, password, gender, profilePic, userRole, createdAt) " +
                "VALUES (@n, @e, @p, @pwd, @g, @img, @r, @c); SELECT CAST(SCOPE_IDENTITY() AS INT);";
            return DbHelper.Scalar<int>(sql,
                DbHelper.Param("@n", u.Username ?? u.FullName),
                DbHelper.Param("@e", u.Email),
                DbHelper.Param("@p", u.Phone),
                DbHelper.Param("@pwd", u.Password ?? u.PasswordHash),
                DbHelper.Param("@g", u.Gender ?? "Male"),
                DbHelper.Param("@img", u.ProfilePic ?? u.AvatarUrl),
                DbHelper.Param("@r", u.UserRole ?? u.Role ?? "User"),
                DbHelper.Param("@c", u.CreatedAt == DateTime.MinValue ? DateTime.Now : u.CreatedAt));
        }

        public override bool Update(AppUser u)
        {
            const string sql =
                "UPDATE Users SET Username=@n, Email=@e, phone=@p, userRole=@r WHERE UserID=@id";
            return DbHelper.Execute(sql,
                DbHelper.Param("@n", u.Username ?? u.FullName),
                DbHelper.Param("@e", u.Email),
                DbHelper.Param("@p", u.Phone),
                DbHelper.Param("@r", u.UserRole ?? u.Role ?? "User"),
                DbHelper.Param("@id", u.Id)) > 0;
        }

        public bool UpdatePassword(int id, string password)
        {
            return DbHelper.Execute("UPDATE Users SET password=@h WHERE UserID=@id",
                DbHelper.Param("@h", password), DbHelper.Param("@id", id)) > 0;
        }

        public AppUser GetByEmail(string email)
        {
            string sql = SelectSql + " WHERE Email = @e";
            return DbHelper.Query<AppUser>(sql, Map, DbHelper.Param("@e", (email ?? "").Trim().ToLowerInvariant())).FirstOrDefault();
        }

        public bool EmailExists(string email, int excludeId)
        {
            return DbHelper.Scalar<int>("SELECT COUNT(*) FROM Users WHERE Email=@e AND UserID<>@id",
                DbHelper.Param("@e", (email ?? "").Trim().ToLowerInvariant()), DbHelper.Param("@id", excludeId)) > 0;
        }

        /// <summary>Returns the admin account for valid credentials, otherwise null.</summary>
        public AppUser ValidateAdmin(string email, string password)
        {
            AppUser user = GetByEmail(email);
            if (user == null || !user.IsAdmin) return null;
            if (string.Equals(user.Password, password, StringComparison.Ordinal) ||
                PasswordHelper.Verify(password, user.Password))
            {
                return user;
            }
            return null;
        }

        public List<AppUser> Search(string text, string role, string status)
        {
            var where = new List<string>();
            var ps = new List<SqlParameter>();
            if (!string.IsNullOrWhiteSpace(text))
            {
                where.Add("(Username LIKE @q OR Email LIKE @q OR phone LIKE @q)");
                ps.Add(DbHelper.Param("@q", "%" + text.Trim() + "%"));
            }
            if (!string.IsNullOrEmpty(role))
            {
                where.Add("userRole = @role");
                ps.Add(DbHelper.Param("@role", role));
            }
            return Filtered(where, ps);
        }

        /// <summary>Total / Active / Inactive counts as a dictionary for the stat cards.</summary>
        public Dictionary<string, int> GetStats()
        {
            int total = Count();
            return new Dictionary<string, int>
            {
                { "total", total },
                { "active", total },
                { "inactive", 0 }
            };
        }
    }
}
