using System;
using System.IO;
using System.Web.UI;
using pg_findar.Data;

namespace pg_findar.Pages
{
    public partial class Settings : Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            if (Session["IsLoggedIn"] == null || !(bool)Session["IsLoggedIn"])
            {
                Response.Redirect("~/Pages/Login.aspx?ReturnUrl=" + System.Web.HttpUtility.UrlEncode(Request.RawUrl));
                return;
            }
        }

        protected void btnDeleteAccount_Click(object sender, EventArgs e)
        {
            int userId = Session["UserID"] != null ? Convert.ToInt32(Session["UserID"]) : 0;
            if (userId == 0)
            {
                Response.Redirect("~/Pages/Login.aspx");
                return;
            }

            try
            {
                string oldPic = DbHelper.ScalarString("SELECT profilePic FROM Users WHERE UserID = @id", DbHelper.Param("@id", userId));

                DbHelper.Execute("DELETE FROM payments WHERE UserId = @id OR BookingId IN (SELECT BookingId FROM booking WHERE UserId = @id)", DbHelper.Param("@id", userId));
                DbHelper.Execute("DELETE FROM booking WHERE UserId = @id", DbHelper.Param("@id", userId));
                DbHelper.Execute("DELETE FROM reviews WHERE UserId = @id", DbHelper.Param("@id", userId));
                DbHelper.Execute("DELETE FROM SavedPGs WHERE UserId = @id", DbHelper.Param("@id", userId));
                DbHelper.Execute("DELETE FROM Users WHERE UserID = @id", DbHelper.Param("@id", userId));

                if (!string.IsNullOrEmpty(oldPic) && oldPic.Contains("profile_"))
                {
                    try
                    {
                        string fullPath = Server.MapPath(oldPic);
                        if (File.Exists(fullPath)) File.Delete(fullPath);
                    }
                    catch { }
                }

                Session.Clear();
                Session.Abandon();
                Response.Redirect("~/Pages/Login.aspx");
            }
            catch (Exception ex)
            {
                lblStatusMessage.Text = "Could not delete account. Error: " + ex.Message;
                lblStatusMessage.CssClass = "alert-box alert-danger";
                lblStatusMessage.Visible = true;
            }
        }
    }
}
