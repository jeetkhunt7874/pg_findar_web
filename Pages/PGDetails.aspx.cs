using System;
using System.Data.SqlClient;
using System.Web;
using System.Web.UI;
using pg_findar.Models;

namespace pg_findar.Pages
{
    public partial class PGDetails : System.Web.UI.Page
    {
        public string PGName = "Green Nest PG";
        public string PGLocation = "Rajkot, Gujarat";
        public string PGRent = "₹6,500";
        public string PGDescription = "Green Nest PG offers you a comfortable and peaceful living...";
        public string PGContact = "+91 9876543210";
        public string PGRating = "4.5";

        protected void Page_Load(object sender, EventArgs e)
        {
            if (Session["IsLoggedIn"] == null || !(bool)Session["IsLoggedIn"])
            {
                string targetUrl = Request.RawUrl;
                Response.Redirect("~/Pages/Login.aspx?ReturnUrl=" + HttpUtility.UrlEncode(targetUrl));
                return;
            }

            if (!IsPostBack)
            {
                LoadPGData();
            }
        }

        private void LoadPGData()
        {
            int pgId = 1;
            if (!string.IsNullOrEmpty(Request.QueryString["id"]))
            {
                int.TryParse(Request.QueryString["id"], out pgId);
                if (pgId < 1) pgId = 1;
            }

            try
            {
                SqlConnection con = new SqlConnection(DbHelper.ConnectionString);
                con.Open();
                string query = "SELECT Pgname, city, address, monthlyrent, contactphone, description, rating FROM Pgs WHERE PgId = " + pgId;
                SqlCommand cmd = new SqlCommand(query, con);
                SqlDataReader reader = cmd.ExecuteReader();
                if (reader.Read())
                {
                    PGName = reader["Pgname"].ToString();
                    PGLocation = reader["city"].ToString() + ", " + reader["address"].ToString();
                    PGRent = "₹" + Convert.ToDecimal(reader["monthlyrent"]).ToString("N0");
                    PGDescription = reader["description"].ToString();
                    PGContact = reader["contactphone"].ToString();
                    PGRating = Convert.ToDecimal(reader["rating"]).ToString("0.0");
                }
                reader.Close();
                con.Close();
            }
            catch { }
        }

        protected void btnSaveWishlist_Click(object sender, EventArgs e)
        {
            int userId = 1;
            if (Session["UserID"] != null)
            {
                int.TryParse(Session["UserID"].ToString(), out userId);
            }

            int pgId = 1;
            if (!string.IsNullOrEmpty(Request.QueryString["id"]))
            {
                int.TryParse(Request.QueryString["id"], out pgId);
                if (pgId < 1) pgId = 1;
            }

            try
            {
                SqlConnection con = new SqlConnection(DbHelper.ConnectionString);
                con.Open();

                // Check if already in wishlist
                string checkQuery = "SELECT COUNT(*) FROM savedPGS WHERE userId = " + userId + " AND PgId = " + pgId;
                SqlCommand checkCmd = new SqlCommand(checkQuery, con);
                int count = Convert.ToInt32(checkCmd.ExecuteScalar());

                if (count == 0)
                {
                    string query = "INSERT INTO savedPGS (userId, PgId, SavedDate) VALUES (" + userId + ", " + pgId + ", GETDATE())";
                    SqlCommand cmd = new SqlCommand(query, con);
                    cmd.ExecuteNonQuery();
                    Response.Write("<script>alert('PG Saved to your Wishlist Successfully!');</script>");
                }
                else
                {
                    Response.Write("<script>alert('This PG is already in your Wishlist.');</script>");
                }
                con.Close();
            }
            catch (Exception ex)
            {
                Response.Write("<script>alert('Error: " + ex.Message.Replace("'", "") + "');</script>");
            }
        }

        protected void btnScheduleVisit_Click(object sender, EventArgs e)
        {
            int userId = 1;
            if (Session["UserID"] != null)
            {
                int.TryParse(Session["UserID"].ToString(), out userId);
            }

            int pgId = 1;
            if (!string.IsNullOrEmpty(Request.QueryString["id"]))
            {
                int.TryParse(Request.QueryString["id"], out pgId);
                if (pgId < 1) pgId = 1;
            }

            try
            {
                SqlConnection con = new SqlConnection(DbHelper.ConnectionString);
                con.Open();
                string query = "INSERT INTO VisitRequests (userid, pgid, visitdate, timeslot, status, createdAt) VALUES (" + userId + ", " + pgId + ", DATEADD(day, 1, CAST(GETDATE() AS DATE)), '11:00 AM - 01:00 PM', 'Pending', GETDATE())";
                SqlCommand cmd = new SqlCommand(query, con);
                cmd.ExecuteNonQuery();
                Response.Write("<script>alert('Visit Scheduled Successfully! Our manager will contact you soon.');</script>");
                con.Close();
            }
            catch (Exception ex)
            {
                Response.Write("<script>alert('Error: " + ex.Message.Replace("'", "") + "');</script>");
            }
        }
    }
}
