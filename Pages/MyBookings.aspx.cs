using System;
using System.Data.SqlClient;
using System.Web.UI;
using pg_findar.Models;

namespace pg_findar.Pages
{
    public partial class MyBookings : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                // Load or check user booking state
            }
        }

        // Event handler to cancel pending booking using ADO.NET Delete Query
        protected void btnCancelBooking_Click(object sender, EventArgs e)
        {
            int userId = 1;
            if (Session["UserID"] != null)
            {
                int.TryParse(Session["UserID"].ToString(), out userId);
            }

            try
            {
                SqlConnection con = new SqlConnection(DbHelper.ConnectionString);
                con.Open();

                // Delete booking query matching user reference pattern
                string query = "DELETE FROM booking WHERE userid = " + userId;
                SqlCommand cmd = new SqlCommand(query, con);
                cmd.ExecuteNonQuery();
                con.Close();

                pnlBookingPending.Visible = false;
                Response.Write("<script>alert('Record Delete Successfully');</script>");
            }
            catch (Exception ex)
            {
                Response.Write("<script>alert('Error deleting booking: " + ex.Message.Replace("'", "") + "');</script>");
            }
        }

        // Event handler to submit review to reviews table
        protected void btnSubmitReview_Click(object sender, EventArgs e)
        {
            int userId = 1;
            if (Session["UserID"] != null)
            {
                int.TryParse(Session["UserID"].ToString(), out userId);
            }

            int rating = 4;
            int.TryParse(hfRating.Value, out rating);
            if (rating < 1) rating = 1;
            if (rating > 5) rating = 5;

            string comment = txtReviewContent.Text.Trim();
            if (string.IsNullOrEmpty(comment))
            {
                Response.Write("<script>alert('Please enter your review comment.');</script>");
                return;
            }

            try
            {
                SqlConnection con = new SqlConnection(DbHelper.ConnectionString);
                con.Open();

                string query = "INSERT INTO reviews (pgId, userId, rating, reviewComment, reviewDate) VALUES (1, " + userId + ", " + rating + ", @comment, GETDATE())";
                SqlCommand cmd = new SqlCommand(query, con);
                cmd.Parameters.AddWithValue("@comment", comment);
                cmd.ExecuteNonQuery();
                con.Close();

                // Reset textarea and rating
                txtReviewContent.Text = string.Empty;
                hfRating.Value = "4";

                Response.Write("<script>alert('Review Submitted Successfully');</script>");
            }
            catch (Exception ex)
            {
                Response.Write("<script>alert('Error submitting review: " + ex.Message.Replace("'", "") + "');</script>");
            }
        }
    }
}
