using System;

namespace pg_findar.Entities
{
    [Serializable]
    public class AppUser : BaseEntity
    {
        private string _email = string.Empty;

        public string FullName { get; set; }
        public string Phone { get; set; }
        public string PasswordHash { get; set; }
        public string Role { get; set; }
        public bool IsActive { get; set; }
        public string AvatarUrl { get; set; }

        /// <summary>Encapsulation: e-mail is always stored trimmed and lower-case.</summary>
        public string Email
        {
            get { return _email; }
            set { _email = (value ?? string.Empty).Trim().ToLowerInvariant(); }
        }

        public bool IsAdmin
        {
            get { return string.Equals(Role, UserRoles.Admin, StringComparison.OrdinalIgnoreCase); }
        }

        public string RoleCssClass
        {
            get { return IsAdmin ? "role-admin" : "role-user"; }
        }

        public override string DisplayName { get { return FullName; } }

        public override string StatusText { get { return IsActive ? "Active" : "Inactive"; } }

        public override string StatusCssClass { get { return IsActive ? "dot-active" : "dot-inactive"; } }
    }
}
