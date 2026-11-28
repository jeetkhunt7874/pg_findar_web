using System;
using System.Collections.Generic;
using System.Data;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using pg_findar.Data;
using pg_findar.Helpers;

namespace pg_findar
{
    public partial class Default : Page
    {
        public class PopularPGItem
        {
            public int Id { get; set; }
            public string Name { get; set; }
            public string Location { get; set; }
            public decimal Rent { get; set; }
            public string Rating { get; set; }
            public string ImageUrl { get; set; }
            public bool HasImage { get; set; }
        }

        public class TestimonialItem
        {
            public string UserName { get; set; }
            public string RatingText { get; set; }
            public string Comment { get; set; }
            public string StarsHtml { get; set; }
        }

        protected void Page_Load(object sender, EventArgs e)
        {
            DbInitializer.EnsureReady();
            if (!IsPostBack)
            {
                LoadSearchFilters();
                LoadPopularPGs();
                LoadTestimonials();
            }
        }

        private void LoadSearchFilters()
        {
            txtMoveInDate.Attributes["min"] = DateTime.Today.ToString("yyyy-MM-dd");
            if (string.IsNullOrEmpty(txtMoveInDate.Text))
                txtMoveInDate.Text = DateTime.Today.ToString("yyyy-MM-dd");

            ddlLocation.Items.Clear();
            ddlLocation.Items.Add(new ListItem("All Locations", "All"));

            ddlGender.Items.Clear();
            ddlGender.Items.Add(new ListItem("Any Gender", "all"));

            try
            {
                DataTable cities = DbHelper.GetDataTable(
                    "SELECT DISTINCT LTRIM(RTRIM(City)) AS City FROM pgs " +
                    "WHERE ISNULL(IsActive, 1) = 1 AND City IS NOT NULL AND LTRIM(RTRIM(City)) <> '' " +
                    "ORDER BY City");
                foreach (DataRow row in cities.Rows)
                {
                    string city = row["City"].ToString();
                    ddlLocation.Items.Add(new ListItem(city, city));
                }

                DataTable genders = DbHelper.GetDataTable(
                    "SELECT DISTINCT LTRIM(RTRIM(GenderAllowed)) AS GenderAllowed FROM pgs " +
                    "WHERE ISNULL(IsActive, 1) = 1 AND GenderAllowed IS NOT NULL AND LTRIM(RTRIM(GenderAllowed)) <> '' " +
                    "ORDER BY GenderAllowed");
                var addedValues = new HashSet<string>(StringComparer.OrdinalIgnoreCase) { "all" };
                foreach (DataRow row in genders.Rows)
                {
                    string raw = row["GenderAllowed"].ToString();
                    string val = NormalizeGenderValue(raw);
                    string label = FormatGenderLabel(raw);
                    if (addedValues.Add(val))
                        ddlGender.Items.Add(new ListItem(label, val));
                }
            }
            catch
            {
                // Fallback if DB has not yet initialized
            }

            if (ddlGender.Items.Count == 1)
            {
                ddlGender.Items.Add(new ListItem("Male / Boys", "boys"));
                ddlGender.Items.Add(new ListItem("Female / Girls", "girls"));
                ddlGender.Items.Add(new ListItem("Unisex / Co-ed", "unisex"));
            }
        }

        private static string NormalizeGenderValue(string raw)
        {
            if (string.Equals(raw, "Boys", StringComparison.OrdinalIgnoreCase) || string.Equals(raw, "Male", StringComparison.OrdinalIgnoreCase))
                return "boys";
            if (string.Equals(raw, "Girls", StringComparison.OrdinalIgnoreCase) || string.Equals(raw, "Female", StringComparison.OrdinalIgnoreCase))
                return "girls";
            if (string.Equals(raw, "All", StringComparison.OrdinalIgnoreCase) || raw.IndexOf("Unisex", StringComparison.OrdinalIgnoreCase) >= 0 || raw.IndexOf("Co-ed", StringComparison.OrdinalIgnoreCase) >= 0)
                return "unisex";
            return raw.ToLowerInvariant();
        }

        private static string FormatGenderLabel(string raw)
        {
            if (string.Equals(raw, "Boys", StringComparison.OrdinalIgnoreCase) || string.Equals(raw, "Male", StringComparison.OrdinalIgnoreCase))
                return "Male / Boys";
            if (string.Equals(raw, "Girls", StringComparison.OrdinalIgnoreCase) || string.Equals(raw, "Female", StringComparison.OrdinalIgnoreCase))
                return "Female / Girls";
            if (string.Equals(raw, "All", StringComparison.OrdinalIgnoreCase) || raw.IndexOf("Unisex", StringComparison.OrdinalIgnoreCase) >= 0)
                return "Unisex / Co-ed";
            return raw;
        }

        private void LoadPopularPGs()
        {
            try
            {
                var list = new List<PopularPGItem>();
                DataTable dt = DbHelper.GetDataTable(
                    "SELECT TOP 6 p.PGId, p.PGName, ISNULL(p.City, 'Rajkot') AS City, ISNULL(p.Address, '') AS Address, " +
                    "p.MonthlyRent, ISNULL(p.Rating, 4.5) AS Rating, " +
                    "(SELECT TOP 1 img.ImageUrl FROM pgimages img WHERE img.PGId = p.PGId ORDER BY img.IsPrimary DESC, img.ImageId ASC) AS ImageUrl " +
                    "FROM pgs p WHERE ISNULL(p.IsActive, 1) = 1 ORDER BY p.Rating DESC, p.PGId ASC");

                foreach (DataRow rdr in dt.Rows)
                {
                    string name = rdr["PGName"] != DBNull.Value ? rdr["PGName"].ToString() : "PG Accommodation";
                    string city = rdr["City"].ToString();
                    string addr = rdr["Address"].ToString();
                    string fullLocation = string.IsNullOrEmpty(city) ? addr : (city + (string.IsNullOrEmpty(addr) ? "" : ", " + addr));
                    decimal rent = rdr["MonthlyRent"] != DBNull.Value ? Convert.ToDecimal(rdr["MonthlyRent"]) : 0m;
                    decimal rating = Convert.ToDecimal(rdr["Rating"]);
                    string dbImg = rdr["ImageUrl"] != DBNull.Value ? rdr["ImageUrl"].ToString() : null;

                    list.Add(new PopularPGItem
                    {
                        Id = Convert.ToInt32(rdr["PGId"]),
                        Name = name,
                        Location = fullLocation,
                        Rent = rent,
                        Rating = rating.ToString("0.0"),
                        ImageUrl = UiHelper.ResolvePGImage(this, name, dbImg),
                        HasImage = true
                    });
                }

                rptPopularPGs.DataSource = list;
                rptPopularPGs.DataBind();

                int activePgCount = DbHelper.ScalarInt("SELECT COUNT(*) FROM pgs WHERE ISNULL(IsActive, 1) = 1");
                int cityCount = DbHelper.ScalarInt("SELECT COUNT(DISTINCT LTRIM(RTRIM(City))) FROM pgs WHERE ISNULL(IsActive, 1) = 1 AND City IS NOT NULL AND LTRIM(RTRIM(City)) <> ''");
                litPopularSubtitle.Text = string.Format(
                    "Explore {0} verified accommodation{1} across {2} cit{3}",
                    activePgCount, activePgCount == 1 ? "" : "s", cityCount, cityCount == 1 ? "y" : "ies");
            }
            catch
            {
                litPopularSubtitle.Text = "Explore verified accommodations across India";
            }
        }

        private void LoadTestimonials()
        {
            var items = new List<TestimonialItem>();
            try
            {
                DataTable dt = DbHelper.GetDataTable(@"
                    SELECT TOP 3
                        r.Rating,
                        ISNULL(NULLIF(LTRIM(RTRIM(r.ReviewComment)), ''), 'Comfortable rooms and great hospitality.') AS ReviewComment,
                        ISNULL(NULLIF(LTRIM(RTRIM(u.Username)), ''), 'PG Resident') AS UserName,
                        ISNULL(NULLIF(LTRIM(RTRIM(p.PGName)), ''), 'Verified PG') AS PGName
                    FROM reviews r
                    LEFT JOIN Users u ON u.UserID = r.UserId
                    LEFT JOIN pgs p ON p.PGId = r.PGId
                    ORDER BY r.Rating DESC, r.ReviewDate DESC, r.ReviewId DESC");

                foreach (DataRow row in dt.Rows)
                {
                    int rating = Math.Max(1, Math.Min(5, Convert.ToInt32(row["Rating"])));
                    items.Add(new TestimonialItem
                    {
                        UserName = row["UserName"].ToString(),
                        RatingText = rating.ToString("0.0"),
                        Comment = row["ReviewComment"].ToString() + " (" + row["PGName"] + ")",
                        StarsHtml = UiHelper.Stars(rating)
                    });
                }
            }
            catch { }

            rptTestimonials.DataSource = items;
            rptTestimonials.DataBind();
        }

        protected void btnSearch_Click(object sender, EventArgs e)
        {
            string location = ddlLocation.SelectedValue;
            string date = txtMoveInDate.Text.Trim();
            string gender = ddlGender.SelectedValue;

            string targetUrl = string.Format("~/Pages/PGs.aspx?location={0}&date={1}&gender={2}",
                HttpUtility.UrlEncode(location),
                HttpUtility.UrlEncode(date),
                HttpUtility.UrlEncode(gender));

            Response.Redirect(targetUrl);
        }
    }
}
