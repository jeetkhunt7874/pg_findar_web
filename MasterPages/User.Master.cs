using System;
using System.Data.SqlClient;
using System.Web;
using System.Web.UI;

namespace pg_findar.MasterPages
{
    public partial class User : System.Web.UI.MasterPage
    {
        // Database connection string for PG_Finder_DB
        private string connStr = System.Configuration.ConfigurationManager
                                    .ConnectionStrings["PgFindarDB"].ConnectionString;

        protected void Page_Load(object sender, EventArgs e)
        {
            // Simple check: default user session if not set so page displays smoothly
            if (Session["UserName"] == null)
            {
                Session["UserName"] = "Rahul Mehta";
                Session["UserEmail"] = "rahulmehta@gmail.com";
                Session["UserPhone"] = "9876543210";
                Session["UserAddress"] = "123 North Street, Rajkot, Gujarat";
                Session["UserGender"] = "Male";
                Session["IsLoggedIn"] = true;
            }

            // Ensure UserID is set in Session for saved PGs and bookings
            if (Session["UserID"] == null)
            {
                Session["UserID"] = ResolveUserId();
            }

            // Ensure UserPic is loaded from database into Session
            if (Session["UserPic"] == null && Session["UserID"] != null)
            {
                ResolveUserPic();
            }
        }

        // Helper to load profilePic from database
        private void ResolveUserPic()
        {
            try
            {
                using (SqlConnection con = new SqlConnection(connStr))
                {
                    con.Open();
                    using (SqlCommand cmd = new SqlCommand("SELECT profilePic FROM Users WHERE UserID = @id", con))
                    {
                        cmd.Parameters.AddWithValue("@id", Convert.ToInt32(Session["UserID"]));
                        object val = cmd.ExecuteScalar();
                        if (val != null && val != DBNull.Value)
                        {
                            Session["UserPic"] = val.ToString().Trim();
                        }
                    }
                }
            }
            catch { }
        }

        // Helper to find existing UserID from Users table using email or first user
        private int ResolveUserId()
        {
            int userId = 0;
            try
            {
                using (SqlConnection con = new SqlConnection(connStr))
                {
                    con.Open();
                    if (Session["UserEmail"] != null)
                    {
                        using (SqlCommand cmd = new SqlCommand("SELECT TOP 1 UserID FROM Users WHERE Email = @em", con))
                        {
                            cmd.Parameters.AddWithValue("@em", Session["UserEmail"].ToString());
                            object val = cmd.ExecuteScalar();
                            if (val != null && val != DBNull.Value)
                                userId = Convert.ToInt32(val);
                        }
                    }

                    if (userId == 0)
                    {
                        using (SqlCommand cmd = new SqlCommand("SELECT TOP 1 UserID FROM Users ORDER BY UserID ASC", con))
                        {
                            object val = cmd.ExecuteScalar();
                            if (val != null && val != DBNull.Value)
                                userId = Convert.ToInt32(val);
                        }
                    }
                }
            }
            catch { }

            return userId > 0 ? userId : 1;
        }

        protected void lnkLogout_Click(object sender, EventArgs e)
        {
            // Clear user session and redirect to Login page
            Session.Clear();
            Session.Abandon();
            Response.Redirect("~/Pages/Login.aspx");
        }
    }
}
