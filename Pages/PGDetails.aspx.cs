using System;
using System.Collections.Generic;
using System.Data;
using System.Web;
using System.Web.UI;
using pg_findar.Data;
using pg_findar.Helpers;

namespace pg_findar.Pages
{
    public partial class PGDetails : Page
    {
        public string PGName = "Green Nest PG";
        public string PGLocation = "Rajkot, Gujarat";
        public string PGRent = "₹6,500";
        public string PGDescription = "";
        public string PGContact = "+91 9876543210";
        public string PGRating = "4.5";
        public string PGImage = "";
        public bool HasPGImage = false;
        public int ReviewTotal = 0;
        public bool FoodIncluded = true;
        public string BookNowUrl = "Booking.aspx?id=1";

        public class AmenityItem
        {
            public string Name { get; set; }
            public string IconClass { get; set; }
        }

        public class ReviewViewItem
        {
            public string ReviewerName { get; set; }
            public string Initials { get; set; }
            public string AvatarCss { get; set; }
            public string DateText { get; set; }
            public string StarsHtml { get; set; }
            public string Comment { get; set; }
        }

        protected void Page_Load(object sender, EventArgs e)
        {
            DbInitializer.EnsureReady();
            if (Session["IsLoggedIn"] == null || !(bool)Session["IsLoggedIn"])
            {
                Response.Redirect("~/Pages/Login.aspx?ReturnUrl=" + HttpUtility.UrlEncode(Request.RawUrl));
                return;
            }

            int pgId = ResolvePGId();
            string date = Request.QueryString["date"];
            BookNowUrl = "Booking.aspx?id=" + pgId + (!string.IsNullOrEmpty(date) ? "&date=" + HttpUtility.UrlEncode(date) : "");

            LoadPGData(pgId);
            LoadAmenities();
            LoadPGReviews(pgId);

            if (!IsPostBack)
                CheckWishlistStatus(pgId);
        }

        private int ResolvePGId()
        {
            int pgId;
            if (int.TryParse(Request.QueryString["id"], out pgId) && pgId > 0)
                return pgId;

            try
            {
                int first = DbHelper.ScalarInt("SELECT TOP 1 PGId FROM pgs ORDER BY PGId ASC");
                return first > 0 ? first : 1;
            }
            catch
            {
                return 1;
            }
        }

        private void CheckWishlistStatus(int pgId)
        {
            int userId = DbHelper.ResolveUserId(Session);
            if (userId <= 0 || pgId <= 0) return;

            try
            {
                int count = DbHelper.ScalarInt(
                    "SELECT COUNT(*) FROM SavedPGs WHERE UserId = @u AND PGId = @p",
                    DbHelper.Param("@u", userId), DbHelper.Param("@p", pgId));

                if (count > 0)
                {
                    btnSaveWishlist.Text = "Saved in Wishlist";
                    btnSaveWishlist.CssClass = "btn-contact-owner saved-wishlist";
                }
                else
                {
                    btnSaveWishlist.Text = "Save to Wishlist";
                    btnSaveWishlist.CssClass = "btn-contact-owner";
                }
            }
            catch { }
        }

        private void LoadPGData(int pgId)
        {
            string dbImg = null;
            try
            {
                DataTable dt = DbHelper.GetDataTable(
                    "SELECT TOP 1 p.PGName, p.City, p.Address, p.MonthlyRent, ISNULL(p.FoodIncluded, 1) AS FoodIncluded, p.ContactPhone, p.Description, p.Rating, " +
                    "(SELECT TOP 1 img.ImageUrl FROM pgimages img WHERE img.PGId = p.PGId ORDER BY img.IsPrimary DESC, img.ImageId ASC) AS ImageUrl " +
                    "FROM pgs p WHERE p.PGId = @id",
                    DbHelper.Param("@id", pgId));

                if (dt.Rows.Count > 0)
                {
                    DataRow r = dt.Rows[0];
                    PGName = r["PGName"] != DBNull.Value ? r["PGName"].ToString() : PGName;
                    string city = r["City"] != DBNull.Value ? r["City"].ToString() : "Rajkot";
                    string address = r["Address"] != DBNull.Value ? r["Address"].ToString() : "Gujarat";
                    PGLocation = string.IsNullOrEmpty(address) ? city : city + ", " + address;
                    PGRent = "₹" + (r["MonthlyRent"] != DBNull.Value ? Convert.ToDecimal(r["MonthlyRent"]).ToString("N0") : "6,500");
                    FoodIncluded = r["FoodIncluded"] == DBNull.Value || Convert.ToBoolean(r["FoodIncluded"]);
                    PGDescription = r["Description"] != DBNull.Value ? r["Description"].ToString() : "";
                    PGContact = r["ContactPhone"] != DBNull.Value ? r["ContactPhone"].ToString() : PGContact;
                    PGRating = r["Rating"] != DBNull.Value ? Convert.ToDecimal(r["Rating"]).ToString("0.0") : "4.5";
                    dbImg = r["ImageUrl"] != DBNull.Value ? r["ImageUrl"].ToString() : null;
                    Title = PGName + " Details";
                }
            }
            catch { }

            PGImage = UiHelper.ResolvePGImage(this, PGName, dbImg);
            HasPGImage = !string.IsNullOrWhiteSpace(PGImage);
        }

        private void LoadAmenities()
        {
            var items = new List<AmenityItem>();
            try
            {
                DataTable dt = DbHelper.GetDataTable("SELECT AmenityName, IconClass FROM Amenities ORDER BY AmenityId ASC");
                foreach (DataRow row in dt.Rows)
                {
                    string name = row["AmenityName"] != DBNull.Value ? row["AmenityName"].ToString() : "";
                    if (!FoodIncluded && name.IndexOf("Food", StringComparison.OrdinalIgnoreCase) >= 0)
                        continue;

                    string icon = row["IconClass"] != DBNull.Value ? row["IconClass"].ToString() : "bi-check-circle";
                    items.Add(new AmenityItem { Name = name, IconClass = icon });
                }
            }
            catch { }

            rptAmenities.DataSource = items;
            rptAmenities.DataBind();
        }

        private void LoadPGReviews(int pgId)
        {
            var reviews = new List<ReviewViewItem>();
            double ratingSum = 0;

            try
            {
                DataTable dt = DbHelper.GetDataTable(
                    "SELECT r.ReviewId, ISNULL(r.Rating, 5) AS Rating, ISNULL(r.ReviewComment, '') AS ReviewComment, r.ReviewDate, " +
                    "ISNULL(NULLIF(LTRIM(RTRIM(u.Username)), ''), 'Resident User') AS ReviewerName " +
                    "FROM reviews r LEFT JOIN Users u ON u.UserID = r.UserId " +
                    "WHERE r.PGId = @id ORDER BY r.ReviewDate DESC, r.ReviewId DESC",
                    DbHelper.Param("@id", pgId));

                for (int i = 0; i < dt.Rows.Count; i++)
                {
                    DataRow row = dt.Rows[i];
                    int rating = Math.Max(1, Math.Min(5, Convert.ToInt32(row["Rating"])));
                    ratingSum += rating;
                    string name = row["ReviewerName"].ToString();
                    string comment = row["ReviewComment"].ToString().Trim();

                    reviews.Add(new ReviewViewItem
                    {
                        ReviewerName = name,
                        Initials = UiHelper.GetInitials(name),
                        AvatarCss = UiHelper.GetAvatarClass(i),
                        DateText = UiHelper.FormatDate(row["ReviewDate"], "dd MMM yyyy"),
                        StarsHtml = UiHelper.Stars(rating),
                        Comment = string.IsNullOrEmpty(comment) ? "Verified PG resident review." : comment
                    });
                }
            }
            catch { }

            ReviewTotal = reviews.Count;
            if (ReviewTotal > 0)
                PGRating = (ratingSum / ReviewTotal).ToString("0.0");

            litReviewCount.Text = ReviewTotal.ToString();
            litViewAllCount.Text = ReviewTotal.ToString();
            litModalReviewMeta.Text = PGRating + " average rating • " + ReviewTotal + (ReviewTotal == 1 ? " verified review" : " verified reviews");

            int previewCount = Math.Min(2, reviews.Count);
            rptTopReviews.DataSource = reviews.GetRange(0, previewCount);
            rptTopReviews.DataBind();

            rptAllReviews.DataSource = reviews;
            rptAllReviews.DataBind();

            pnlNoReviews.Visible = reviews.Count == 0;
            pnlModalNoReviews.Visible = reviews.Count == 0;
        }

        protected void btnSaveWishlist_Click(object sender, EventArgs e)
        {
            int userId = DbHelper.ResolveUserId(Session);
            int pgId = ResolvePGId();
            if (userId <= 0 || pgId <= 0) return;

            try
            {
                int count = DbHelper.ScalarInt(
                    "SELECT COUNT(*) FROM SavedPGs WHERE UserId = @u AND PGId = @p",
                    DbHelper.Param("@u", userId), DbHelper.Param("@p", pgId));

                if (count > 0)
                {
                    DbHelper.Execute(
                        "DELETE FROM SavedPGs WHERE UserId = @u AND PGId = @p",
                        DbHelper.Param("@u", userId), DbHelper.Param("@p", pgId));
                    btnSaveWishlist.Text = "Save to Wishlist";
                    btnSaveWishlist.CssClass = "btn-contact-owner";
                    UiHelper.ShowToast(this, "Removed from Wishlist", "This PG has been removed from your saved list.", "info");
                }
                else
                {
                    DbHelper.Execute(
                        "INSERT INTO SavedPGs (UserId, PGId, SavedDate) VALUES (@u, @p, GETDATE())",
                        DbHelper.Param("@u", userId), DbHelper.Param("@p", pgId));
                    btnSaveWishlist.Text = "Saved in Wishlist";
                    btnSaveWishlist.CssClass = "btn-contact-owner saved-wishlist";
                    UiHelper.ShowToast(this, "Saved to Wishlist!", "This PG has been added to your saved list.", "success");
                }
            }
            catch (Exception ex)
            {
                UiHelper.ShowToast(this, "Error", "Error updating wishlist: " + ex.Message, "error");
            }
        }
    }
}
