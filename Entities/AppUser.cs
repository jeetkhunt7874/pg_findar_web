using System;

namespace pg_findar.Entities
{
    [Serializable]
    public class AppUser : BaseEntity
    {
        private string _email = string.Empty;

        public string Username { get; set; } = string.Empty;
        public string FullName
        {
            get { return Username; }
            set { Username = value; }
        }

        public string Phone { get; set; } = string.Empty;
        public string Password { get; set; } = string.Empty;
        public string PasswordHash
        {
            get { return Password; }
            set { Password = value; }
        }

        public string UserRole { get; set; } = "User";
        public string Role
        {
            get { return UserRole; }
            set { UserRole = value; }
        }

        public string Gender { get; set; } = "Male";
        public string ProfilePic { get; set; } = string.Empty;
        public string AvatarUrl
        {
            get { return ProfilePic; }
            set { ProfilePic = value; }
        }

        public bool IsActive { get; set; } = true;

        public DateTime CreatedAt { get; set; } = DateTime.Now;
        public new DateTime CreatedDate
        {
            get { return CreatedAt; }
            set { CreatedAt = value; }
        }

        /// <summary>Encapsulation: e-mail is always stored trimmed and lower-case.</summary>
        public string Email
        {
            get { return _email; }
            set { _email = (value ?? string.Empty).Trim().ToLowerInvariant(); }
        }

        public bool IsAdmin
        {
            get
            {
                return string.Equals(UserRole, "Admin", StringComparison.OrdinalIgnoreCase) ||
                       string.Equals(Role, "Admin", StringComparison.OrdinalIgnoreCase);
            }
        }

        public string RoleCssClass
        {
            get { return IsAdmin ? "role-admin" : "role-user"; }
        }

        public override string DisplayName
        {
            get
            {
                if (!string.IsNullOrWhiteSpace(Username)) return Username;
                if (!string.IsNullOrWhiteSpace(FullName)) return FullName;
                return Email;
            }
        }

        public override string StatusText { get { return IsActive ? "Active" : "Inactive"; } }

        public override string StatusCssClass { get { return IsActive ? "dot-active" : "dot-inactive"; } }
    }
}
