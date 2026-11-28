using System.Web.SessionState;

namespace pg_findar.Helpers
{
    public static class AdminSession
    {
        public const string KeyIsAdmin = "IsAdmin";
        public const string KeyId = "AdminId";
        public const string KeyName = "AdminName";
        public const string KeyEmail = "AdminEmail";

        public static void SignIn(HttpSessionState session, int adminId, string fullName, string email)
        {
            if (session == null) return;

            session[KeyIsAdmin] = true;
            session[KeyId] = adminId;
            session[KeyName] = fullName;
            session[KeyEmail] = email;

            session["IsLoggedIn"] = true;
            session["UserID"] = adminId;
            session["UserName"] = fullName;
            session["UserEmail"] = email;
            session["UserRole"] = "Admin";
        }
    }
}
