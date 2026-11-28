using System;
using System.Collections.Generic;
using System.Data;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using pg_findar.Data;
using pg_findar.Helpers;

namespace pg_findar.Pages
{
    public partial class PGs : Page
    {
        private const int PageSize = 6;

        public class PGDisplayItem
        {
            public int Id { get; set; }
            public string Name { get; set; }
            public string Location { get; set; }
            public decimal Rent { get; set; }
            public decimal RatingValue { get; set; }
            public string Rating { get; set; }
            public string ImageUrl { get; set; }
            public string PropertyType { get; set; }
            public string Gender { get; set; }
            public bool FoodIncluded { get; set; }
            public bool IsSaved { get; set; }
        }

        public class PagerItem
        {
            public int PageNumber { get; set; }
            public bool IsActive { get; set; }
        }

        protected int CurrentPage
        {
            get { return ViewState["CurrentPage"] != null ? (int)ViewState["CurrentPage"] : 1; }
            set { ViewState["CurrentPage"] = value; }
        }

        protected int TotalPages
        {
            get { return ViewState["TotalPages"] != null ? (int)ViewState["TotalPages"] : 1; }
            set { ViewState["TotalPages"] = value; }
        }

        protected bool OnlyUnisex
        {
            get { return ViewState["OnlyUnisex"] != null && (bool)ViewState["OnlyUnisex"]; }
            set { ViewState["OnlyUnisex"] = value; }
        }

        protected bool IsUserLoggedIn
        {
            get { return Session["IsLoggedIn"] != null && (bool)Session["IsLoggedIn"]; }
        }

        protected void Page_Load(object sender, EventArgs e)
        {
            DbInitializer.EnsureReady();
            pnlFilters.Visible = IsUserLoggedIn;
            if (IsPostBack) return;

            LoadLocations();
            ApplyQueryFilters();
            LoadPGs();
        }

        private void LoadLocations()
        {
            ddlFilterLocation.Items.Clear();
            ddlFilterLocation.Items.Add(new ListItem("All Locations", "All"));

            try
            {
                DataTable dt = DbHelper.GetDataTable(
                    "SELECT DISTINCT LTRIM(RTRIM(City)) AS City FROM pgs " +
                    "WHERE ISNULL(IsActive, 1) = 1 AND City IS NOT NULL AND LTRIM(RTRIM(City)) <> '' ORDER BY City");
                foreach (DataRow row in dt.Rows)
                {
                    string city = row["City"].ToString();
                    ddlFilterLocation.Items.Add(new ListItem(city, city));
                }
            }
            catch { }
        }

        private void ApplyQueryFilters()
        {
            string searchLocation = Request.QueryString["location"];
            if (!string.IsNullOrEmpty(searchLocation))
            {
                foreach (ListItem item in ddlFilterLocation.Items)
                {
                    if (string.Equals(item.Value, searchLocation.Trim(), StringComparison.OrdinalIgnoreCase))
                    {
                        ddlFilterLocation.ClearSelection();
                        item.Selected = true;
                        break;
                    }
                }
            }

            string qGender = (Request.QueryString["gender"] ?? "").Trim().ToLowerInvariant();
            OnlyUnisex = false;
            if (qGender == "boys" || qGender == "male")
            {
                chkGenderBoys.Checked = true;
                chkGenderGirls.Checked = false;
                chkGenderAll.Checked = false;
            }
            else if (qGender == "girls" || qGender == "female")
            {
                chkGenderGirls.Checked = true;
                chkGenderBoys.Checked = false;
                chkGenderAll.Checked = false;
            }
            else if (qGender == "unisex" || qGender == "co-ed")
            {
                OnlyUnisex = true;
                chkGenderAll.Checked = true;
                chkGenderBoys.Checked = false;
                chkGenderGirls.Checked = false;
            }

            string qType = (Request.QueryString["type"] ?? "").ToLowerInvariant();
            if (!string.IsNullOrEmpty(qType))
            {
                chkTypePG.Checked = qType.Contains("pg");
                chkTypeHostel.Checked = qType.Contains("hostel");
                chkTypeRoom.Checked = qType.Contains("room");
                chkTypeApartment.Checked = qType.Contains("apartment") || qType.Contains("flat");
            }
        }

        protected void ddlFilterLocation_SelectedIndexChanged(object sender, EventArgs e)
        {
            CurrentPage = 1;
            LoadPGs();
        }

        protected void ddlSort_SelectedIndexChanged(object sender, EventArgs e)
        {
            CurrentPage = 1;
            LoadPGs();
        }

        protected void btnApplyFilters_Click(object sender, EventArgs e)
        {
            OnlyUnisex = false;
            CurrentPage = 1;
            LoadPGs();
        }

        protected void btnClearAll_Click(object sender, EventArgs e)
        {
            OnlyUnisex = false;
            if (ddlFilterLocation.Items.Count > 0) ddlFilterLocation.SelectedIndex = 0;
            hfMaxPrice.Value = "15000";
            chkGenderAll.Checked = true;
            chkGenderBoys.Checked = false;
            chkGenderGirls.Checked = false;
            chkTypePG.Checked = true;
            chkTypeHostel.Checked = true;
            chkTypeRoom.Checked = true;
            chkTypeApartment.Checked = true;
            chkFood.Checked = false;
            if (ddlSort.Items.Count > 0) ddlSort.SelectedIndex = 0;
            CurrentPage = 1;
            LoadPGs();
        }

        protected void rptPager_ItemCommand(object source, RepeaterCommandEventArgs e)
        {
            if (e.CommandName == "GoPage")
            {
                int pageNum;
                if (int.TryParse(Convert.ToString(e.CommandArgument), out pageNum))
                {
                    CurrentPage = pageNum;
                    LoadPGs();
                }
            }
        }

        protected void rptPGs_ItemCommand(object source, RepeaterCommandEventArgs e)
        {
            if (e.CommandName != "ToggleLike") return;

            if (!IsUserLoggedIn)
            {
                Response.Redirect("~/Pages/Login.aspx?ReturnUrl=" + HttpUtility.UrlEncode(Request.RawUrl));
                return;
            }

            int userId = DbHelper.ResolveUserId(Session);
            int pgId;
            if (!int.TryParse(Convert.ToString(e.CommandArgument), out pgId)) return;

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
                    UiHelper.ShowToast(this, "Removed from Favorites", "PG removed from your favorites.", "info");
                }
                else
                {
                    DbHelper.Execute(
                        "INSERT INTO SavedPGs (UserId, PGId, SavedDate) VALUES (@u, @p, GETDATE())",
                        DbHelper.Param("@u", userId), DbHelper.Param("@p", pgId));
                    UiHelper.ShowToast(this, "Saved to Favorites!", "PG added to your favorites successfully!", "success");
                }
            }
            catch (Exception ex)
            {
                UiHelper.ShowToast(this, "Error", "Error updating favorites: " + ex.Message, "error");
            }

            LoadPGs();
        }

        protected void btnPrevPage_Click(object sender, EventArgs e)
        {
            if (CurrentPage > 1)
            {
                CurrentPage--;
                LoadPGs();
            }
        }

        protected void btnNextPage_Click(object sender, EventArgs e)
        {
            if (CurrentPage < TotalPages)
            {
                CurrentPage++;
                LoadPGs();
            }
        }

        private void LoadPGs()
        {
            try
            {
                if (lblError != null) lblError.Visible = false;

                string loc = ddlFilterLocation != null ? ddlFilterLocation.SelectedValue : "All";
                decimal maxBudget = 15000m;
                if (hfMaxPrice != null && !string.IsNullOrEmpty(hfMaxPrice.Value))
                    decimal.TryParse(hfMaxPrice.Value, out maxBudget);
                if (maxBudget <= 0) maxBudget = 15000m;

                bool filterBoys = chkGenderBoys != null && chkGenderBoys.Checked;
                bool filterGirls = chkGenderGirls != null && chkGenderGirls.Checked;
                bool filterGenderAll = chkGenderAll == null || chkGenderAll.Checked || (filterBoys && filterGirls) || (!filterBoys && !filterGirls);
                bool requireFood = chkFood != null && chkFood.Checked;

                DataTable dt = DbHelper.GetDataTable("SELECT * FROM pgs");
                bool hasIsActive = dt.Columns.Contains("IsActive");
                string genderCol = dt.Columns.Contains("GenderAllowed") ? "GenderAllowed" : (dt.Columns.Contains("Gender") ? "Gender" : null);
                string rentCol = dt.Columns.Contains("MonthlyRent") ? "MonthlyRent" : (dt.Columns.Contains("Rent") ? "Rent" : null);
                string nameCol = dt.Columns.Contains("PGName") ? "PGName" : (dt.Columns.Contains("Name") ? "Name" : null);
                bool hasRating = dt.Columns.Contains("Rating");
                bool hasFood = dt.Columns.Contains("FoodIncluded");
                bool hasCity = dt.Columns.Contains("City");
                bool hasAddress = dt.Columns.Contains("Address");
                bool hasType = dt.Columns.Contains("PropertyType");

                var savedPgIds = IsUserLoggedIn
                    ? LoadSavedPgIds(DbHelper.ResolveUserId(Session))
                    : new HashSet<int>();
                var primaryImages = LoadPrimaryImages();
                var list = new List<PGDisplayItem>();

                foreach (DataRow row in dt.Rows)
                {
                    if (hasIsActive && row["IsActive"] != DBNull.Value)
                    {
                        string actStr = row["IsActive"].ToString();
                        if (actStr == "0" || string.Equals(actStr, "false", StringComparison.OrdinalIgnoreCase))
                            continue;
                    }

                    int id = dt.Columns.Contains("PGId") ? Convert.ToInt32(row["PGId"]) : 0;
                    string name = (nameCol != null && row[nameCol] != DBNull.Value) ? row[nameCol].ToString() : "PG Accommodation";
                    string city = (hasCity && row["City"] != DBNull.Value) ? row["City"].ToString() : "Rajkot";
                    string addr = (hasAddress && row["Address"] != DBNull.Value) ? row["Address"].ToString() : "";
                    string fullLocation = string.IsNullOrEmpty(city) ? addr : (city + (string.IsNullOrEmpty(addr) ? "" : ", " + addr));
                    decimal rent = (rentCol != null && row[rentCol] != DBNull.Value) ? Convert.ToDecimal(row[rentCol]) : 0m;
                    string gender = (genderCol != null && row[genderCol] != DBNull.Value) ? row[genderCol].ToString() : "All";
                    string propType = (hasType && row["PropertyType"] != DBNull.Value) ? row["PropertyType"].ToString() : "PG";
                    decimal rating = (hasRating && row["Rating"] != DBNull.Value) ? Convert.ToDecimal(row["Rating"]) : 4.5m;
                    int food = (hasFood && row["FoodIncluded"] != DBNull.Value) ? Convert.ToInt32(row["FoodIncluded"]) : 1;

                    if (!string.IsNullOrEmpty(loc) && !string.Equals(loc, "All", StringComparison.OrdinalIgnoreCase))
                    {
                        if (fullLocation.IndexOf(loc, StringComparison.OrdinalIgnoreCase) < 0)
                            continue;
                    }

                    if (rent > maxBudget) continue;

                    if (OnlyUnisex)
                    {
                        if (gender.IndexOf("Unisex", StringComparison.OrdinalIgnoreCase) < 0 &&
                            !string.Equals(gender, "All", StringComparison.OrdinalIgnoreCase))
                            continue;
                    }
                    else if (!filterGenderAll)
                    {
                        if (filterBoys && string.Equals(gender, "Girls", StringComparison.OrdinalIgnoreCase)) continue;
                        if (filterGirls && string.Equals(gender, "Boys", StringComparison.OrdinalIgnoreCase)) continue;
                    }

                    if (hasType && !MatchesPropertyType(propType)) continue;
                    if (requireFood && food != 1) continue;

                    string dbImg = primaryImages.ContainsKey(id) ? primaryImages[id] : null;
                    list.Add(new PGDisplayItem
                    {
                        Id = id,
                        Name = name,
                        Location = fullLocation,
                        Rent = rent,
                        RatingValue = rating,
                        Rating = rating.ToString("0.0"),
                        ImageUrl = UiHelper.ResolvePGImage(this, name, dbImg),
                        PropertyType = propType,
                        Gender = gender,
                        FoodIncluded = food == 1,
                        IsSaved = savedPgIds.Contains(id)
                    });
                }

                string sort = ddlSort != null ? ddlSort.SelectedValue : "popularity";
                SortPGList(list, sort);

                BindPagedPGs(list);
            }
            catch (Exception ex)
            {
                if (lblError != null)
                {
                    lblError.Text = "Error loading PGs: " + ex.Message;
                    lblError.Visible = true;
                }
                if (pnlNoPGs != null) pnlNoPGs.Visible = false;
                if (rptPGs != null) rptPGs.Visible = false;
            }
        }

        private static void SortPGList(List<PGDisplayItem> list, string sort)
        {
            for (int i = 0; i < list.Count - 1; i++)
            {
                for (int j = i + 1; j < list.Count; j++)
                {
                    bool swap = false;
                    if (string.Equals(sort, "price-low", StringComparison.OrdinalIgnoreCase))
                        swap = list[j].Rent < list[i].Rent;
                    else if (string.Equals(sort, "price-high", StringComparison.OrdinalIgnoreCase))
                        swap = list[j].Rent > list[i].Rent;
                    else if (string.Equals(sort, "rating", StringComparison.OrdinalIgnoreCase))
                        swap = list[j].RatingValue > list[i].RatingValue;

                    if (swap)
                    {
                        PGDisplayItem temp = list[i];
                        list[i] = list[j];
                        list[j] = temp;
                    }
                }
            }
        }

        private bool MatchesPropertyType(string propType)
        {
            if (chkTypePG == null && chkTypeHostel == null && chkTypeRoom == null && chkTypeApartment == null)
                return true;
            if (chkTypePG.Checked && chkTypeHostel.Checked && chkTypeRoom.Checked && chkTypeApartment.Checked)
                return true;

            string t = (propType ?? "").ToLowerInvariant();
            if (chkTypePG.Checked && t.Contains("pg")) return true;
            if (chkTypeHostel.Checked && t.Contains("hostel")) return true;
            if (chkTypeRoom.Checked && t.Contains("room")) return true;
            if (chkTypeApartment.Checked && (t.Contains("apartment") || t.Contains("flat"))) return true;
            return false;
        }

        protected string GetCardAmenitiesHtml(object foodObj)
        {
            bool foodIncluded = foodObj != null && Convert.ToBoolean(foodObj);
            if (foodIncluded)
            {
                return "<span class=\"amenity-item\"><i class=\"bi bi-wifi\"></i> WiFi</span>" +
                       "<span class=\"amenity-item\"><i class=\"bi bi-cup-hot\"></i> Food Included</span>" +
                       "<span class=\"amenity-item\"><i class=\"bi bi-snow\"></i> AC</span>";
            }
            return "<span class=\"amenity-item\"><i class=\"bi bi-wifi\"></i> WiFi</span>" +
                   "<span class=\"amenity-item\"><i class=\"bi bi-snow\"></i> AC</span>" +
                   "<span class=\"amenity-item\"><i class=\"bi bi-patch-check\"></i> Verified Stay</span>";
        }

        private static Dictionary<int, string> LoadPrimaryImages()
        {
            var map = new Dictionary<int, string>();
            try
            {
                DataTable dt = DbHelper.GetDataTable(
                    "SELECT PGId, ImageUrl FROM pgimages ORDER BY IsPrimary DESC, ImageId ASC");
                foreach (DataRow row in dt.Rows)
                {
                    int pgId = Convert.ToInt32(row["PGId"]);
                    string url = row["ImageUrl"] != DBNull.Value ? row["ImageUrl"].ToString() : "";
                    if (!map.ContainsKey(pgId) && !string.IsNullOrWhiteSpace(url))
                        map[pgId] = url;
                }
            }
            catch { }
            return map;
        }

        private static HashSet<int> LoadSavedPgIds(int userId)
        {
            var ids = new HashSet<int>();
            if (userId <= 0) return ids;
            try
            {
                DataTable dt = DbHelper.GetDataTable("SELECT PGId FROM SavedPGs WHERE UserId = @uid", DbHelper.Param("@uid", userId));
                foreach (DataRow row in dt.Rows)
                    ids.Add(Convert.ToInt32(row["PGId"]));
            }
            catch { }
            return ids;
        }

        private void BindPagedPGs(List<PGDisplayItem> list)
        {
            int totalCount = list.Count;
            TotalPages = Math.Max(1, (int)Math.Ceiling((double)totalCount / PageSize));
            if (CurrentPage > TotalPages) CurrentPage = TotalPages;
            if (CurrentPage < 1) CurrentPage = 1;

            int start = (CurrentPage - 1) * PageSize;
            int count = Math.Min(PageSize, Math.Max(0, totalCount - start));
            rptPGs.DataSource = list.GetRange(start, count);
            rptPGs.DataBind();

            string dateNote = "";
            DateTime moveDate;
            if (!string.IsNullOrEmpty(Request.QueryString["date"]) && DateTime.TryParse(Request.QueryString["date"], out moveDate))
                dateNote = " • Move-in: " + moveDate.ToString("dd MMM yyyy");

            litPGCount.Text = totalCount + " PG" + (totalCount == 1 ? "" : "s") + " found" + dateNote;
            pnlNoPGs.Visible = totalCount == 0;
            rptPGs.Visible = totalCount > 0;

            pnlPagination.Visible = TotalPages > 1;
            if (!pnlPagination.Visible) return;

            var pagerItems = new List<PagerItem>();
            for (int i = 1; i <= TotalPages; i++)
                pagerItems.Add(new PagerItem { PageNumber = i, IsActive = (i == CurrentPage) });

            rptPager.DataSource = pagerItems;
            rptPager.DataBind();
            btnPrevPage.Enabled = CurrentPage > 1;
            btnPrevPage.CssClass = CurrentPage > 1 ? "page-btn" : "page-btn disabled";
            btnNextPage.Enabled = CurrentPage < TotalPages;
            btnNextPage.CssClass = CurrentPage < TotalPages ? "page-btn" : "page-btn disabled";
        }
    }
}
