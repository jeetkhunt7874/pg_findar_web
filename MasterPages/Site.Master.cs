using System;
using System.Data.SqlClient;
using System.IO;
using System.Web;
using System.Web.UI;

namespace pg_findar.MasterPages
{
    public partial class Site : System.Web.UI.MasterPage
    {
        private string connStr = System.Configuration.ConfigurationManager
                                    .ConnectionStrings["PgFindarDB"].ConnectionString;

        protected void Page_Load(object sender, EventArgs e)
        {
            CheckLoginStatus();
        }

        private void CheckLoginStatus()
        {
            bool isLoggedIn = Session["IsLoggedIn"] != null && (bool)Session["IsLoggedIn"];

            if (isLoggedIn)
            {
                phAnonymous.Visible = false;
                phLoggedIn.Visible = true;

                // -------------------------------------------------------------
                // Dynamic Profile Picture:
                // 1. Check Session["UserPic"]
                // 2. If empty, dynamically query profilePic from database
                // 3. Fallback to default avatar if none uploaded
                // -------------------------------------------------------------
                string userPic = Session["UserPic"] != null ? Session["UserPic"].ToString() : "";

                if (string.IsNullOrEmpty(userPic))
                {
                    try
                    {
                        using (SqlConnection con = new SqlConnection(connStr))
                        {
                            con.Open();
                            string sql = "SELECT TOP 1 profilePic FROM Users WHERE ";
                            if (Session["UserID"] != null)
                                sql += "UserID = " + Convert.ToInt32(Session["UserID"]);
                            else if (Session["UserEmail"] != null)
                                sql += "Email = @em";
                            else
                                sql += "UserID = 1";

                            using (SqlCommand cmd = new SqlCommand(sql, con))
                            {
                                if (Session["UserID"] == null && Session["UserEmail"] != null)
                                    cmd.Parameters.AddWithValue("@em", Session["UserEmail"].ToString());

                                object val = cmd.ExecuteScalar();
                                if (val != null && val != DBNull.Value && !string.IsNullOrEmpty(val.ToString()))
                                {
                                    userPic = val.ToString().Trim();
                                    Session["UserPic"] = userPic;
                                }
                            }
                        }
                    }
                    catch { }
                }

                // Check if file exists on server
                if (!string.IsNullOrEmpty(userPic))
                {
                    try
                    {
                        string checkPath = userPic.StartsWith("~") ? Server.MapPath(userPic) : (userPic.StartsWith("/") ? Server.MapPath("~" + userPic) : Server.MapPath("~/images/profile/" + userPic));
                        if (File.Exists(checkPath))
                        {
                            string resolved = userPic.StartsWith("~") || userPic.StartsWith("/") ? userPic : "~/images/profile/" + userPic;
                            imgNavAvatar.ImageUrl = ResolveUrl(resolved);
                            return;
                        }
                    }
                    catch { }
                }

                // Fallback default avatar
                imgNavAvatar.ImageUrl = ResolveUrl("~/images/user-avatar.jpg");
            }
            else
            {
                phAnonymous.Visible = true;
                phLoggedIn.Visible = false;
            }
        }
    }
}
