using System.Web.SessionState;
using pg_findar.Entities;

namespace pg_findar.Helpers
{
    /// <summary>All Session keys used by the admin area live here (state management in one place).</summary>
    public static class AdminSession
    {
        public const string KeyIsAdmin = "IsAdmin";
        public const string KeyId = "AdminId";
        public const string KeyName = "AdminName";
        public const string KeyEmail = "AdminEmail";
        public const string KeyFlash = "AdminFlash";
        public const string KeyFlashOk = "AdminFlashOk";

        public static void SignIn(HttpSessionState session, AppUser admin)
        {
            session[KeyIsAdmin] = true;
            session[KeyId] = admin.Id;
            session[KeyName] = admin.FullName;
            session[KeyEmail] = admin.Email;

            // Keep the public-site header working for the signed-in admin as well.
            session["IsLoggedIn"] = true;
            session["UserName"] = admin.FullName;
            session["UserEmail"] = admin.Email;
        }

        public static bool IsSignedIn(HttpSessionState session)
        {
            return session != null && session[KeyIsAdmin] is bool && (bool)session[KeyIsAdmin];
        }
    }
}
