using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.IO;
using System.Linq;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using pg_findar.Data;
using pg_findar.Entities;
using pg_findar.Helpers;
using pg_findar.Repositories;

namespace pg_findar.Pages
{
    public partial class PGs : System.Web.UI.Page
    {
        public DataTable PGsTable = new DataTable();
        private readonly PropertyRepository _properties = new PropertyRepository();
        private const int PageSize = 6;

        public class PGDisplayItem
        {
            public int Id { get; set; }
            public string Name { get; set; }
            public string Location { get; set; }
            public decimal Rent { get; set; }
            public string Rating { get; set; }
            public string ImageUrl { get; set; }
            public bool HasImage { get; set; }
            public string PropertyType { get; set; }
            public string Gender { get; set; }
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

        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                string searchLocation = Request.QueryString["location"];
                if (!string.IsNullOrEmpty(searchLocation))
                {
                    var item = ddlFilterLocation.Items.FindByValue(searchLocation);
                    if (item != null)
                    {
                        ddlFilterLocation.ClearSelection();
                        item.Selected = true;
                    }
                }

                string qGender = Request.QueryString["gender"];
                if (!string.IsNullOrEmpty(qGender))
                {
                    qGender = qGender.ToLowerInvariant();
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
                    else
                    {
                        chkGenderAll.Checked = true;
                        chkGenderBoys.Checked = false;
                        chkGenderGirls.Checked = false;
                    }
                }

                string qType = Request.QueryString["type"];
                if (!string.IsNullOrEmpty(qType))
                {
                    qType = qType.ToLowerInvariant();
                    chkTypePG.Checked = qType.Contains("pg");
                    chkTypeHostel.Checked = qType.Contains("hostel");
                    chkTypeRoom.Checked = qType.Contains("room");
                    chkTypeApartment.Checked = qType.Contains("apartment") || qType.Contains("flat");
                }

                LoadPGs();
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
            CurrentPage = 1;
            LoadPGs();
        }

        protected void btnClearAll_Click(object sender, EventArgs e)
        {
            ddlFilterLocation.SelectedIndex = 0; // All Locations
            hfMaxPrice.Value = "15000";
            chkGenderAll.Checked = true;
            chkGenderBoys.Checked = false;
            chkGenderGirls.Checked = false;
            chkTypePG.Checked = true;
            chkTypeHostel.Checked = true;
            chkTypeRoom.Checked = true;
            chkTypeApartment.Checked = true;
            chkFood.Checked = false;
            ddlSort.SelectedIndex = 0;
            CurrentPage = 1;
            LoadPGs();
        }

        protected void rptPager_ItemCommand(object source, RepeaterCommandEventArgs e)
        {
            if (e.CommandName == "GoPage")
            {
                CurrentPage = Convert.ToInt32(e.CommandArgument);
                LoadPGs();
            }
        }

        // Helper to get current UserID from Session (with DB lookup fallback)
        private int GetCurrentUserId()
        {
            int userId = 0;
            if (Session["UserID"] != null)
            {
                int.TryParse(Session["UserID"].ToString(), out userId);
            }
            if (userId == 0 && Session["UserEmail"] != null)
            {
                try
                {
                    string connStr = System.Configuration.ConfigurationManager.ConnectionStrings["PgFindarDB"].ConnectionString;
                    using (SqlConnection con = new SqlConnection(connStr))
                    {
                        con.Open();
                        using (SqlCommand cmd = new SqlCommand("SELECT TOP 1 UserID FROM Users WHERE Email = @em", con))
                        {
                            cmd.Parameters.AddWithValue("@em", Session["UserEmail"].ToString());
                            object val = cmd.ExecuteScalar();
                            if (val != null && val != DBNull.Value)
                            {
                                userId = Convert.ToInt32(val);
                                Session["UserID"] = userId;
                            }
                        }
                    }
                }
                catch { }
            }
            if (userId == 0)
            {
                try
                {
                    string connStr = System.Configuration.ConfigurationManager.ConnectionStrings["PgFindarDB"].ConnectionString;
                    using (SqlConnection con = new SqlConnection(connStr))
                    {
                        con.Open();
                        using (SqlCommand cmd = new SqlCommand("SELECT TOP 1 UserID FROM Users ORDER BY UserID ASC", con))
                        {
                            object val = cmd.ExecuteScalar();
                            if (val != null && val != DBNull.Value)
                            {
                                userId = Convert.ToInt32(val);
                                Session["UserID"] = userId;
                            }
                        }
                    }
                }
                catch { }
            }
            if (userId == 0)
            {
                userId = 1;
                Session["UserID"] = userId;
            }
            return userId;
        }

        // ============================================================
        // rptPGs_ItemCommand: handles like/wishlist heart button clicks
        // ============================================================
        protected void rptPGs_ItemCommand(object source, RepeaterCommandEventArgs e)
        {
            if (e.CommandName == "ToggleLike")
            {
                int userId = GetCurrentUserId();
                int pgId = Convert.ToInt32(e.CommandArgument);

                string connStr = System.Configuration.ConfigurationManager.ConnectionStrings["PgFindarDB"].ConnectionString;
                try
                {
                    using (SqlConnection con = new SqlConnection(connStr))
                    {
                        con.Open();
                        // 1. Check if this PG is already in SavedPGs table
                        string checkSql = "SELECT COUNT(*) FROM SavedPGs WHERE UserId = @u AND PGId = @p";
                        using (SqlCommand checkCmd = new SqlCommand(checkSql, con))
                        {
                            checkCmd.Parameters.AddWithValue("@u", userId);
                            checkCmd.Parameters.AddWithValue("@p", pgId);
                            int count = Convert.ToInt32(checkCmd.ExecuteScalar());

                            if (count > 0)
                            {
                                // Remove from SavedPGs
                                string delSql = "DELETE FROM SavedPGs WHERE UserId = @u AND PGId = @p";
                                using (SqlCommand delCmd = new SqlCommand(delSql, con))
                                {
                                    delCmd.Parameters.AddWithValue("@u", userId);
                                    delCmd.Parameters.AddWithValue("@p", pgId);
                                    delCmd.ExecuteNonQuery();
                                }
                                UiHelper.ShowToast(this, "Removed from Favorites", "PG removed from your favorites.", "info");
                            }
                            else
                            {
                                // Insert into SavedPGs
                                string insSql = "INSERT INTO SavedPGs (UserId, PGId, SavedDate) VALUES (@u, @p, GETDATE())";
                                using (SqlCommand insCmd = new SqlCommand(insSql, con))
                                {
                                    insCmd.Parameters.AddWithValue("@u", userId);
                                    insCmd.Parameters.AddWithValue("@p", pgId);
                                    insCmd.ExecuteNonQuery();
                                }
                                UiHelper.ShowToast(this, "Saved to Favorites!", "PG added to your favorites successfully!", "success");
                            }
                        }
                    }
                }
                catch (Exception ex)
                {
                    UiHelper.ShowToast(this, "Error", "Error updating favorites: " + ex.Message, "error");
                }

                // Refresh the list to reflect the updated heart icon
                LoadPGs();
            }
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

        // ============================================================
        // LoadPGs: reads all active PGs directly from database using ADO.NET
        // ============================================================
        private void LoadPGs()
        {
            try
            {
                if (lblError != null) lblError.Visible = false;

                string loc = ddlFilterLocation != null ? ddlFilterLocation.SelectedValue : "All";
                decimal maxBudget = 15000m;
                if (hfMaxPrice != null && !string.IsNullOrEmpty(hfMaxPrice.Value))
                {
                    decimal.TryParse(hfMaxPrice.Value, out maxBudget);
                }
                if (maxBudget <= 0) maxBudget = 15000m;

                bool filterBoys = chkGenderBoys != null && chkGenderBoys.Checked;
                bool filterGirls = chkGenderGirls != null && chkGenderGirls.Checked;
                bool filterGenderAll = chkGenderAll == null || chkGenderAll.Checked || (filterBoys && filterGirls) || (!filterBoys && !filterGirls);

                bool typePG = chkTypePG == null || chkTypePG.Checked;
                bool typeHostel = chkTypeHostel != null && chkTypeHostel.Checked;
                bool typeRoom = chkTypeRoom != null && chkTypeRoom.Checked;
                bool typeApt = chkTypeApartment != null && chkTypeApartment.Checked;
                bool filterAnyType = typePG || typeHostel || typeRoom || typeApt;

                bool requireFood = chkFood != null && chkFood.Checked;

                var list = new List<PGDisplayItem>();

                string connStr = System.Configuration.ConfigurationManager.ConnectionStrings["PgFindarDB"].ConnectionString;
                DataTable dt = new DataTable();

                using (SqlConnection con = new SqlConnection(connStr))
                {
                    con.Open();
                    // SELECT * safely fetches all columns from pgs without guessing column names
                    using (SqlDataAdapter da = new SqlDataAdapter("SELECT * FROM pgs", con))
                    {
                        da.Fill(dt);
                    }
                }

                // Check which columns exist in the database table
                bool hasIsActive = dt.Columns.Contains("IsActive");
                bool hasGender   = dt.Columns.Contains("GenderAllowed") || dt.Columns.Contains("Gender");
                string genderCol = dt.Columns.Contains("GenderAllowed") ? "GenderAllowed" : (dt.Columns.Contains("Gender") ? "Gender" : null);
                bool hasRating   = dt.Columns.Contains("Rating");
                bool hasFood     = dt.Columns.Contains("FoodIncluded");
                bool hasCity     = dt.Columns.Contains("City");
                bool hasAddress  = dt.Columns.Contains("Address");
                string rentCol   = dt.Columns.Contains("MonthlyRent") ? "MonthlyRent" : (dt.Columns.Contains("Rent") ? "Rent" : null);
                string nameCol   = dt.Columns.Contains("PGName") ? "PGName" : (dt.Columns.Contains("Name") ? "Name" : null);

                // Get saved PG IDs for the logged-in user so heart button displays correctly
                int currentUserId = GetCurrentUserId();
                var savedPgIds = new HashSet<int>();
                if (currentUserId > 0)
                {
                    try
                    {
                        using (SqlConnection conSaved = new SqlConnection(connStr))
                        {
                            conSaved.Open();
                            using (SqlCommand cmdSaved = new SqlCommand("SELECT PGId FROM SavedPGs WHERE UserId = @uid", conSaved))
                            {
                                cmdSaved.Parameters.AddWithValue("@uid", currentUserId);
                                using (SqlDataReader sRdr = cmdSaved.ExecuteReader())
                                {
                                    while (sRdr.Read())
                                    {
                                        savedPgIds.Add(Convert.ToInt32(sRdr["PGId"]));
                                    }
                                }
                            }
                        }
                    }
                    catch { }
                }

                foreach (DataRow row in dt.Rows)
                {
                    // Filter inactive if IsActive column exists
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
                    decimal rating = (hasRating && row["Rating"] != DBNull.Value) ? Convert.ToDecimal(row["Rating"]) : 4.5m;
                    int food = (hasFood && row["FoodIncluded"] != DBNull.Value) ? Convert.ToInt32(row["FoodIncluded"]) : 1;

                    // 1. Location filter (only filter when user selects a specific city other than 'All')
                    if (!string.IsNullOrEmpty(loc) && !string.Equals(loc, "All", StringComparison.OrdinalIgnoreCase))
                    {
                        bool matchesLoc = fullLocation.IndexOf(loc, StringComparison.OrdinalIgnoreCase) >= 0 ||
                                          city.IndexOf(loc, StringComparison.OrdinalIgnoreCase) >= 0 ||
                                          addr.IndexOf(loc, StringComparison.OrdinalIgnoreCase) >= 0;
                        if (!matchesLoc)
                            continue;
                    }

                    // 2. Price / Budget filter
                    if (maxBudget > 0 && rent > maxBudget)
                        continue;

                    // 3. Gender filter
                    if (!filterGenderAll)
                    {
                        if (filterBoys && string.Equals(gender, "Girls", StringComparison.OrdinalIgnoreCase))
                            continue;
                        if (filterGirls && string.Equals(gender, "Boys", StringComparison.OrdinalIgnoreCase))
                            continue;
                    }

                    // 4. Food filter
                    if (requireFood && food != 1)
                        continue;

                    // 5. Image resolution
                    string img = GetPGImage(name);

                    list.Add(new PGDisplayItem
                    {
                        Id = id,
                        Name = name,
                        Location = fullLocation,
                        Rent = rent,
                        Rating = rating.ToString("0.0"),
                        ImageUrl = img,
                        HasImage = true,
                        PropertyType = "PG",
                        Gender = gender,
                        IsSaved = savedPgIds.Contains(id)
                    });
                }

                // 6. Sorting
                string sort = ddlSort != null ? ddlSort.SelectedValue : "popularity";
                if (string.Equals(sort, "price-low", StringComparison.OrdinalIgnoreCase))
                {
                    list = list.OrderBy(x => x.Rent).ToList();
                }
                else if (string.Equals(sort, "price-high", StringComparison.OrdinalIgnoreCase))
                {
                    list = list.OrderByDescending(x => x.Rent).ToList();
                }
                else if (string.Equals(sort, "rating", StringComparison.OrdinalIgnoreCase))
                {
                    list = list.OrderByDescending(x => Convert.ToDecimal(x.Rating)).ToList();
                }

                int totalCount = list.Count;
                TotalPages = (int)Math.Ceiling((double)totalCount / PageSize);
                if (TotalPages < 1) TotalPages = 1;

                if (CurrentPage > TotalPages) CurrentPage = TotalPages;
                if (CurrentPage < 1) CurrentPage = 1;

                // Slice items for current page
                var pagedList = list.Skip((CurrentPage - 1) * PageSize).Take(PageSize).ToList();

                rptPGs.DataSource = pagedList;
                rptPGs.DataBind();

                litPGCount.Text = totalCount + " PG" + (totalCount == 1 ? "" : "s") + " found";
                pnlNoPGs.Visible = totalCount == 0;
                rptPGs.Visible = totalCount > 0;

                // Pagination
                if (TotalPages > 1)
                {
                    pnlPagination.Visible = true;
                    var pagerItems = new List<PagerItem>();
                    for (int i = 1; i <= TotalPages; i++)
                    {
                        pagerItems.Add(new PagerItem
                        {
                            PageNumber = i,
                            IsActive = (i == CurrentPage)
                        });
                    }
                    rptPager.DataSource = pagerItems;
                    rptPager.DataBind();

                    btnPrevPage.Enabled = (CurrentPage > 1);
                    btnPrevPage.CssClass = CurrentPage > 1 ? "page-btn" : "page-btn disabled";

                    btnNextPage.Enabled = (CurrentPage < TotalPages);
                    btnNextPage.CssClass = CurrentPage < TotalPages ? "page-btn" : "page-btn disabled";
                }
                else
                {
                    pnlPagination.Visible = false;
                }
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

        // ============================================================
        // Helper: returns the image URL for the PG based on its name
        // ============================================================
        public string GetPGImage(object pgNameObj)
        {
            if (pgNameObj == null || pgNameObj == DBNull.Value)
                return ResolveUrl("~/images/Green Nest PG.png");

            string pgName = pgNameObj.ToString().Trim();
            string png = "~/images/" + pgName + ".png";
            string jpg = "~/images/" + pgName + ".jpg";

            try
            {
                if (File.Exists(Server.MapPath(png)))
                    return ResolveUrl(png);

                if (File.Exists(Server.MapPath(jpg)))
                    return ResolveUrl(jpg);
            }
            catch
            {
                // Fallback to default image
            }

            return ResolveUrl("~/images/Green Nest PG.png");
        }
    }
}
