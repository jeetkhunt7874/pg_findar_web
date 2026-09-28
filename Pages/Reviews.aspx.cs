using System;
using System.Web.UI;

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

        // Simple event handler to delete Review 1
        protected void btnDeleteReview1_Click(object sender, EventArgs e)
        {
            pnlReview1.Visible = false;
            lblReviewStatus.Text = "Review for Green Nest PG was deleted successfully.";
            lblReviewStatus.Visible = true;
        }

        // Simple event handler to delete Review 2
        protected void btnDeleteReview2_Click(object sender, EventArgs e)
        {
            pnlReview2.Visible = false;
            lblReviewStatus.Text = "Review for Urban Heights was deleted successfully.";
            lblReviewStatus.Visible = true;
        }
    }
}
