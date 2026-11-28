using System;
using System.IO;
using pg_findar.Data;

namespace pg_findar.MasterPages
{
    public partial class Site : System.Web.UI.MasterPage
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            CheckLoginStatus();
        }

        private void CheckLoginStatus()
        {
            bool isLoggedIn = Session["IsLoggedIn"] != null && (bool)Session["IsLoggedIn"];
            phAnonymous.Visible = !isLoggedIn;
            phLoggedIn.Visible = isLoggedIn;

            if (!isLoggedIn) return;

            string userPic = Session["UserPic"] != null ? Session["UserPic"].ToString() : "";
            if (string.IsNullOrEmpty(userPic))
            {
                try
                {
                    int uid = DbHelper.ResolveUserId(Session);
                    object val = DbHelper.Scalar("SELECT TOP 1 profilePic FROM Users WHERE UserID = @id",
                        DbHelper.Param("@id", uid));
                    if (val != null && val != DBNull.Value && !string.IsNullOrWhiteSpace(val.ToString()))
                    {
                        userPic = val.ToString().Trim();
                        Session["UserPic"] = userPic;
                    }
                }
                catch { }
            }

            if (!string.IsNullOrEmpty(userPic))
            {
                try
                {
                    string resolved = (userPic.StartsWith("~") || userPic.StartsWith("/"))
                        ? userPic
                        : "~/images/profile/" + userPic;
                    string mapTarget = resolved.StartsWith("/") ? "~" + resolved : resolved;
                    if (File.Exists(Server.MapPath(mapTarget)))
                    {
                        imgNavAvatar.ImageUrl = ResolveUrl(resolved);
                        return;
                    }
                }
                catch { }
            }

            imgNavAvatar.ImageUrl = ResolveUrl("~/images/user-avatar.jpg");
        }
    }
}
