using System;
using System.Data.SqlClient;
using System.Web.UI;
using pg_findar.Models;

namespace pg_findar.Pages
{
    public partial class Reviews : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                // Simple load logic if needed
            }
        }

        // Delete Review 1 using ADO.NET Delete Query
        protected void btnDeleteReview1_Click(object sender, EventArgs e)
        {
            try
            {
                SqlConnection con = new SqlConnection(DbHelper.ConnectionString);
                con.Open();
                string query = "DELETE FROM reviews WHERE pgId = 1";
                SqlCommand cmd = new SqlCommand(query, con);
                cmd.ExecuteNonQuery();
                Response.Write("<script>alert('Record Delete Successfully')</script>");
                con.Close();

                pnlReview1.Visible = false;
                lblReviewStatus.Text = "Review for Green Nest PG was deleted successfully.";
                lblReviewStatus.Visible = true;
            }
            catch (Exception ex)
            {
                lblReviewStatus.Text = "Error: " + ex.Message;
                lblReviewStatus.Visible = true;
            }
        }

        // Delete Review 2 using ADO.NET Delete Query
        protected void btnDeleteReview2_Click(object sender, EventArgs e)
        {
            try
            {
                SqlConnection con = new SqlConnection(DbHelper.ConnectionString);
                con.Open();
                string query = "DELETE FROM reviews WHERE pgId = 2";
                SqlCommand cmd = new SqlCommand(query, con);
                cmd.ExecuteNonQuery();
                Response.Write("<script>alert('Record Delete Successfully')</script>");
                con.Close();

                pnlReview2.Visible = false;
                lblReviewStatus.Text = "Review for Urban Heights was deleted successfully.";
                lblReviewStatus.Visible = true;
            }
            catch (Exception ex)
            {
                lblReviewStatus.Text = "Error: " + ex.Message;
                lblReviewStatus.Visible = true;
            }
        }
    }
}
