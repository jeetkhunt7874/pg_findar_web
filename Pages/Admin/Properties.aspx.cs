using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.IO;
using System.Web.UI.WebControls;
using pg_findar.Controls;
using pg_findar.Data;
using pg_findar.Helpers;

namespace pg_findar.AdminPages
{
    public partial class AdminProperties : AdminBasePage
    {
        private const int PageSize = 10;
        private static readonly string[] AllStatuses = { "Active", "Occupied", "Under Maintenance", "Inactive" };

        private class PropertyItem
        {
            public int Id { get; set; }
            public string Code { get; set; }
            public string Name { get; set; }
            public string Location { get; set; }
            public decimal Rent { get; set; }
            public decimal Deposit { get; set; }
            public int Rooms { get; set; }
            public string StatusText { get; set; }
            public string PropertyType { get; set; }
            public string Gender { get; set; }
            public bool FoodIncluded { get; set; }
            public string ContactPhone { get; set; }
            public string ImageUrl { get; set; }
            public bool HasImage { get { return !string.IsNullOrWhiteSpace(ImageUrl); } }
            public string StatusCssClass
            {
                get
                {
                    switch (StatusText)
                    {
                        case "Active": return "badge badge-warm";
                        case "Occupied": return "badge badge-green";
                        case "Under Maintenance": return "badge badge-red";
                        default: return "badge badge-muted";
                    }
                }
            }
        }

        protected void Page_Load(object sender, EventArgs e)
        {
            DbInitializer.EnsureReady();
            if (IsPostBack) return;
            FillList(ddlStatusFilter, AllStatuses, "All statuses");
            FillList(ddlStatus, AllStatuses, null);
            FillImageList();
            BindGrid();
            if (Request.QueryString["action"] == "add") OpenModal(null);
        }

        private void FillImageList()
        {
            ddlImage.Items.Clear();
            ddlImage.Items.Add(new ListItem("(no photo)", string.Empty));
            string folder = Server.MapPath("~/images");
            if (!Directory.Exists(folder)) return;

            var files = new List<string>();
            foreach (string path in Directory.GetFiles(folder))
            {
                string ext = Path.GetExtension(path);
                if (string.Equals(ext, ".png", StringComparison.OrdinalIgnoreCase) ||
                    string.Equals(ext, ".jpg", StringComparison.OrdinalIgnoreCase))
                {
                    files.Add(Path.GetFileName(path));
                }
            }
            files.Sort(StringComparer.OrdinalIgnoreCase);
            foreach (string file in files)
                ddlImage.Items.Add(new ListItem(file, "~/images/" + file));
        }

        private List<PropertyItem> FetchProperties(string searchText, string statusFilter)
        {
            var where = new List<string>();
            var ps = new List<SqlParameter>();

            if (!string.IsNullOrWhiteSpace(searchText))
            {
                string q = searchText.Trim();
                where.Add("(p.PGName LIKE @q OR p.City LIKE @q OR p.Address LIKE @q OR CAST(p.PGId AS VARCHAR(20)) LIKE @id)");
                ps.Add(DbHelper.Param("@q", "%" + q + "%"));
                ps.Add(DbHelper.Param("@id", "%" + q.TrimStart('#') + "%"));
            }
            if (string.Equals(statusFilter, "Active", StringComparison.OrdinalIgnoreCase))
                where.Add("ISNULL(p.IsActive, 1) = 1");
            else if (string.Equals(statusFilter, "Inactive", StringComparison.OrdinalIgnoreCase) ||
                     string.Equals(statusFilter, "Under Maintenance", StringComparison.OrdinalIgnoreCase))
                where.Add("ISNULL(p.IsActive, 1) = 0");

            string sql =
                "SELECT p.PGId, p.PGName, ISNULL(p.City, 'Rajkot') AS City, ISNULL(p.Address, '') AS Address, " +
                "ISNULL(p.MonthlyRent, 0) AS MonthlyRent, ISNULL(p.SecurityDeposit, 5000) AS SecurityDeposit, " +
                "ISNULL(p.GenderAllowed, 'All') AS GenderAllowed, ISNULL(p.FoodIncluded, 1) AS FoodIncluded, " +
                "ISNULL(p.ContactPhone, '+91 98765 43210') AS ContactPhone, " +
                "ISNULL(p.PropertyType, 'PG') AS PropertyType, ISNULL(p.TotalRooms, 1) AS TotalRooms, " +
                "ISNULL(p.IsActive, 1) AS IsActive, " +
                "(SELECT TOP 1 img.ImageUrl FROM pgimages img WHERE img.PGId = p.PGId ORDER BY img.IsPrimary DESC, img.ImageId ASC) AS ImageUrl " +
                "FROM pgs p" + (where.Count > 0 ? " WHERE " + string.Join(" AND ", where) : "") +
                " ORDER BY p.PGId ASC";

            DataTable dt = DbHelper.GetDataTable(sql, ps.ToArray());
            var list = new List<PropertyItem>();
            foreach (DataRow r in dt.Rows)
            {
                int id = Convert.ToInt32(r["PGId"]);
                string name = r["PGName"] != DBNull.Value ? r["PGName"].ToString() : "PG Accommodation";
                string city = r["City"].ToString();
                string addr = r["Address"].ToString();
                string loc = string.IsNullOrEmpty(addr) ? city : (addr.IndexOf(city, StringComparison.OrdinalIgnoreCase) >= 0 ? addr : city + ", " + addr);
                bool active = Convert.ToBoolean(r["IsActive"]);
                string dbImg = r["ImageUrl"] != DBNull.Value ? r["ImageUrl"].ToString() : "";

                list.Add(new PropertyItem
                {
                    Id = id,
                    Code = "PG-" + (1000 + id),
                    Name = name,
                    Location = loc,
                    Rent = Convert.ToDecimal(r["MonthlyRent"]),
                    Deposit = Convert.ToDecimal(r["SecurityDeposit"]),
                    Rooms = Convert.ToInt32(r["TotalRooms"]),
                    StatusText = active ? "Active" : "Under Maintenance",
                    PropertyType = r["PropertyType"].ToString(),
                    Gender = r["GenderAllowed"].ToString(),
                    FoodIncluded = Convert.ToBoolean(r["FoodIncluded"]),
                    ContactPhone = r["ContactPhone"].ToString(),
                    ImageUrl = string.IsNullOrWhiteSpace(dbImg) ? ("~/images/" + name + ".png") : dbImg
                });
            }
            return list;
        }

        private PropertyItem GetPropertyById(int id)
        {
            DataTable dt = DbHelper.GetDataTable(
                "SELECT TOP 1 p.PGId, p.PGName, ISNULL(p.City, 'Rajkot') AS City, ISNULL(p.Address, '') AS Address, " +
                "ISNULL(p.MonthlyRent, 0) AS MonthlyRent, ISNULL(p.SecurityDeposit, 5000) AS SecurityDeposit, " +
                "ISNULL(p.GenderAllowed, 'Boys') AS GenderAllowed, ISNULL(p.FoodIncluded, 1) AS FoodIncluded, " +
                "ISNULL(p.ContactPhone, '+91 98765 43210') AS ContactPhone, " +
                "ISNULL(p.PropertyType, 'PG') AS PropertyType, ISNULL(p.TotalRooms, 1) AS TotalRooms, ISNULL(p.IsActive, 1) AS IsActive, " +
                "(SELECT TOP 1 img.ImageUrl FROM pgimages img WHERE img.PGId = p.PGId ORDER BY img.IsPrimary DESC, img.ImageId ASC) AS ImageUrl " +
                "FROM pgs p WHERE p.PGId = @id", DbHelper.Param("@id", id));
            if (dt.Rows.Count == 0) return null;

            DataRow r = dt.Rows[0];
            string city = r["City"].ToString();
            string addr = r["Address"].ToString();
            string name = r["PGName"].ToString();
            bool active = Convert.ToBoolean(r["IsActive"]);
            string dbImg = r["ImageUrl"] != DBNull.Value ? r["ImageUrl"].ToString() : "";

            return new PropertyItem
            {
                Id = id,
                Code = "PG-" + (1000 + id),
                Name = name,
                Location = string.IsNullOrEmpty(addr) ? city : (addr.IndexOf(city, StringComparison.OrdinalIgnoreCase) >= 0 ? addr : city + ", " + addr),
                Rent = Convert.ToDecimal(r["MonthlyRent"]),
                Deposit = Convert.ToDecimal(r["SecurityDeposit"]),
                Rooms = Convert.ToInt32(r["TotalRooms"]),
                StatusText = active ? "Active" : "Under Maintenance",
                PropertyType = r["PropertyType"].ToString(),
                Gender = r["GenderAllowed"].ToString(),
                FoodIncluded = Convert.ToBoolean(r["FoodIncluded"]),
                ContactPhone = r["ContactPhone"].ToString(),
                ImageUrl = string.IsNullOrWhiteSpace(dbImg) ? ("~/images/" + name + ".png") : dbImg
            };
        }

        private void BindGrid()
        {
            int active = 0, inactive = 0, occupied = 0;
            try
            {
                active = DbHelper.ScalarInt("SELECT COUNT(*) FROM pgs WHERE ISNULL(IsActive, 1) = 1");
                inactive = DbHelper.ScalarInt("SELECT COUNT(*) FROM pgs WHERE ISNULL(IsActive, 1) = 0");
                occupied = DbHelper.ScalarInt("SELECT COUNT(DISTINCT pgid) FROM booking WHERE bookingstatus IN ('Confirmed', 'Paid')");
            }
            catch { }

            litTotal.Text = (active + inactive).ToString("N0");
            litActive.Text = active.ToString("N0");
            litOccupied.Text = occupied.ToString("N0");
            litMaintenance.Text = inactive.ToString("N0");

            List<PropertyItem> all = FetchProperties(txtSearch.Text, ddlStatusFilter.SelectedValue);
            int total = all.Count;
            int totalPages = Math.Max(1, (int)Math.Ceiling((double)total / PageSize));
            if (CurrentPage >= totalPages) CurrentPage = totalPages - 1;
            if (CurrentPage < 0) CurrentPage = 0;

            int start = CurrentPage * PageSize;
            int count = Math.Min(PageSize, Math.Max(0, total - start));
            List<PropertyItem> pageItems = all.GetRange(start, count);

            rptProperties.DataSource = pageItems;
            rptProperties.DataBind();
            rptProperties.Visible = pageItems.Count > 0;
            pnlEmpty.Visible = pageItems.Count == 0;
            pager.Bind(CurrentPage, PageSize, total, "properties");
        }

        protected void btnSearch_Click(object sender, EventArgs e) { CurrentPage = 0; BindGrid(); }
        protected void Filter_Changed(object sender, EventArgs e) { CurrentPage = 0; BindGrid(); }
        protected void btnReset_Click(object sender, EventArgs e)
        {
            txtSearch.Text = string.Empty;
            ddlStatusFilter.SelectedIndex = 0;
            CurrentPage = 0;
            BindGrid();
        }

        protected void pager_PageChanged(object sender, PageChangedEventArgs e)
        {
            CurrentPage = e.PageIndex;
            BindGrid();
        }

        protected void rptProperties_ItemCommand(object source, RepeaterCommandEventArgs e)
        {
            int id;
            if (!int.TryParse(Convert.ToString(e.CommandArgument), out id)) return;
            if (e.CommandName == "EditRow")
            {
                PropertyItem p = GetPropertyById(id);
                if (p != null) OpenModal(p);
            }
            else if (e.CommandName == "DeleteRow")
            {
                if (DeleteProperty(id))
                    UiHelper.ShowToast(this, "Deleted", "Property deleted successfully.", "success");
                BindGrid();
            }
        }

        private static bool DeleteProperty(int id)
        {
            try
            {
                DbHelper.Execute("DELETE FROM SavedPGs WHERE PGId = @id", DbHelper.Param("@id", id));
                DbHelper.Execute("DELETE FROM pgimages WHERE PGId = @id", DbHelper.Param("@id", id));
                DbHelper.Execute("DELETE FROM payments WHERE BookingId IN (SELECT BookingId FROM booking WHERE PGId = @id)", DbHelper.Param("@id", id));
                DbHelper.Execute("DELETE FROM booking WHERE PGId = @id", DbHelper.Param("@id", id));
                DbHelper.Execute("DELETE FROM reviews WHERE PGId = @id", DbHelper.Param("@id", id));
                DbHelper.Execute("DELETE FROM rooms WHERE PGId = @id", DbHelper.Param("@id", id));
                DbHelper.Execute("DELETE FROM pgs WHERE PGId = @id", DbHelper.Param("@id", id));
                return true;
            }
            catch { return false; }
        }

        protected void btnAdd_Click(object sender, EventArgs e) { OpenModal(null); }
        protected void btnCancel_Click(object sender, EventArgs e) { pnlModal.Visible = false; }

        private void OpenModal(PropertyItem p)
        {
            EditingId = p == null ? 0 : p.Id;
            litModalTitle.Text = p == null ? "Add Property" : "Edit Property";
            txtName.Text = p == null ? string.Empty : p.Name;
            txtLocation.Text = p == null ? "Rajkot, Gujarat" : p.Location;
            txtRent.Text = p == null ? string.Empty : p.Rent.ToString("0");
            txtDeposit.Text = p == null ? "5000" : p.Deposit.ToString("0");
            txtRooms.Text = p == null ? "1" : p.Rooms.ToString();
            txtContactPhone.Text = p == null ? "+91 98765 43210" : p.ContactPhone;
            ddlFoodIncluded.SelectedValue = (p == null || p.FoodIncluded) ? "1" : "0";
            ddlStatus.SelectedValue = p == null ? "Active" : p.StatusText;

            ddlPropertyType.ClearSelection();
            if (p != null && ddlPropertyType.Items.FindByValue(p.PropertyType) != null)
                ddlPropertyType.SelectedValue = p.PropertyType;

            ddlGender.ClearSelection();
            if (p != null)
            {
                string gVal = string.Equals(p.Gender, "All", StringComparison.OrdinalIgnoreCase) ? "Unisex" : p.Gender;
                if (ddlGender.Items.FindByValue(gVal) != null)
                    ddlGender.SelectedValue = gVal;
            }

            FillImageList();
            ddlImage.ClearSelection();
            ListItem img = p == null ? null : ddlImage.Items.FindByValue(p.ImageUrl ?? string.Empty);
            if (img != null) img.Selected = true;
            ShowError(lblModalError, null);
            pnlModal.Visible = true;
        }

        protected void btnSave_Click(object sender, EventArgs e)
        {
            decimal rent = 0m;
            int rooms = 1;
            string name = txtName.Text.Trim();
            string location = txtLocation.Text.Trim();
            string error = null;

            if (name.Length < 2) error = "Please enter the property name.";
            else if (location.Length < 2) error = "Please enter the location.";
            else if (!decimal.TryParse(txtRent.Text, out rent) || rent <= 0) error = "Rent must be a number greater than zero.";
            else if (!int.TryParse(txtRooms.Text, out rooms) || rooms < 1) error = "Rooms must be a whole number of at least 1.";

            string imageUrl = ResolveUploadedImage(ref error);
            if (error != null)
            {
                ShowError(lblModalError, error);
                UiHelper.ShowToast(this, "Validation Error", error, "error");
                return;
            }

            decimal.TryParse(txtRent.Text, out rent);
            decimal deposit = 5000m;
            if (!decimal.TryParse(txtDeposit.Text, out deposit) || deposit < 0) deposit = rent;
            int.TryParse(txtRooms.Text, out rooms);
            if (rooms < 1) rooms = 1;
            string contactPhone = string.IsNullOrWhiteSpace(txtContactPhone.Text) ? "+91 98765 43210" : txtContactPhone.Text.Trim();
            bool foodIncluded = ddlFoodIncluded.SelectedValue == "1";

            string city = location, address = location;
            if (location.Contains(","))
            {
                string[] parts = location.Split(',');
                city = parts[0].Trim();
                address = location.Trim();
            }
            string gender = string.IsNullOrWhiteSpace(ddlGender.SelectedValue) ? "Boys" : ddlGender.SelectedValue;
            string propertyType = string.IsNullOrWhiteSpace(ddlPropertyType.SelectedValue) ? "PG" : ddlPropertyType.SelectedValue;
            bool isActive = !string.Equals(ddlStatus.SelectedValue, "Inactive", StringComparison.OrdinalIgnoreCase) &&
                            !string.Equals(ddlStatus.SelectedValue, "Under Maintenance", StringComparison.OrdinalIgnoreCase);

            if (EditingId == 0)
            {
                int newId = DbHelper.ScalarInt(
                    "INSERT INTO pgs (PGName, City, Address, GenderAllowed, PropertyType, TotalRooms, MonthlyRent, SecurityDeposit, FoodIncluded, ContactPhone, Description, Rating, IsActive) " +
                    "VALUES (@n, @c, @a, @g, @pt, @rm, @r, @d, @f, @cp, 'Comfortable, verified PG accommodation with modern amenities, WiFi, and quality service.', 4.5, @act); " +
                    "SELECT CAST(SCOPE_IDENTITY() AS INT);",
                    DbHelper.Param("@n", name), DbHelper.Param("@c", city), DbHelper.Param("@a", address),
                    DbHelper.Param("@g", gender), DbHelper.Param("@pt", propertyType), DbHelper.Param("@rm", rooms),
                    DbHelper.Param("@r", rent), DbHelper.Param("@d", deposit), DbHelper.Param("@f", foodIncluded),
                    DbHelper.Param("@cp", contactPhone), DbHelper.Param("@act", isActive));
                SavePrimaryImage(newId, imageUrl);
                SyncRoomPricing(newId, rent);
                UiHelper.ShowToast(this, "Added Successfully", "New PG property '" + name + "' has been added!", "success");
            }
            else
            {
                DbHelper.Execute(
                    "UPDATE pgs SET PGName = @n, City = @c, Address = @a, GenderAllowed = @g, PropertyType = @pt, TotalRooms = @rm, MonthlyRent = @r, SecurityDeposit = @d, FoodIncluded = @f, ContactPhone = @cp, IsActive = @act WHERE PGId = @id",
                    DbHelper.Param("@n", name), DbHelper.Param("@c", city), DbHelper.Param("@a", address),
                    DbHelper.Param("@g", gender), DbHelper.Param("@pt", propertyType), DbHelper.Param("@rm", rooms),
                    DbHelper.Param("@r", rent), DbHelper.Param("@d", deposit), DbHelper.Param("@f", foodIncluded),
                    DbHelper.Param("@cp", contactPhone), DbHelper.Param("@act", isActive), DbHelper.Param("@id", EditingId));
                SavePrimaryImage(EditingId, imageUrl);
                SyncRoomPricing(EditingId, rent);
                UiHelper.ShowToast(this, "Updated", "PG property '" + name + "' has been updated!", "success");
            }

            pnlModal.Visible = false;
            BindGrid();
        }

        private string ResolveUploadedImage(ref string error)
        {
            if (error != null) return null;
            if (fuImage.HasFile)
            {
                string ext = Path.GetExtension(fuImage.FileName).ToLowerInvariant();
                if (ext != ".jpg" && ext != ".jpeg" && ext != ".png" && ext != ".webp")
                {
                    error = "Invalid image format. Allowed formats are: JPG, JPEG, PNG, and WEBP.";
                    return null;
                }
                if (fuImage.PostedFile.ContentLength > 5 * 1024 * 1024)
                {
                    error = "Image size exceeds 5 MB. Please upload an image under 5 MB.";
                    return null;
                }
                string clean = Path.GetFileNameWithoutExtension(fuImage.FileName);
                clean = string.Concat(clean.Split(Path.GetInvalidFileNameChars())).Replace(" ", "_");
                string fileName = "PG_" + DateTime.Now.ToString("yyyyMMdd_HHmmss") + "_" + clean + ext;
                string folder = Server.MapPath("~/images");
                if (!Directory.Exists(folder)) Directory.CreateDirectory(folder);
                fuImage.SaveAs(Path.Combine(folder, fileName));
                return "~/images/" + fileName;
            }
            if (!string.IsNullOrEmpty(ddlImage.SelectedValue)) return ddlImage.SelectedValue;
            if (EditingId > 0)
            {
                PropertyItem existing = GetPropertyById(EditingId);
                if (existing != null && !string.IsNullOrEmpty(existing.ImageUrl)) return existing.ImageUrl;
            }
            error = "Please upload or select an image for this PG property.";
            return null;
        }

        private static void SavePrimaryImage(int pgId, string imageUrl)
        {
            if (pgId <= 0 || string.IsNullOrWhiteSpace(imageUrl)) return;
            try
            {
                int count = DbHelper.ScalarInt("SELECT COUNT(*) FROM pgimages WHERE PGId = @id", DbHelper.Param("@id", pgId));
                if (count > 0)
                    DbHelper.Execute(
                        "UPDATE pgimages SET ImageUrl = @url, IsPrimary = 1 WHERE ImageId = (SELECT TOP 1 ImageId FROM pgimages WHERE PGId = @id ORDER BY IsPrimary DESC, ImageId ASC)",
                        DbHelper.Param("@url", imageUrl), DbHelper.Param("@id", pgId));
                else
                    DbHelper.Execute("INSERT INTO pgimages (PGId, ImageUrl, Caption, IsPrimary) VALUES (@id, @url, 'Main Photo', 1)", DbHelper.Param("@id", pgId), DbHelper.Param("@url", imageUrl));
            }
            catch { }
        }

        private static void SyncRoomPricing(int pgId, decimal baseRent)
        {
            if (pgId <= 0 || baseRent <= 0) return;
            try
            {
                DbHelper.Execute("DELETE FROM rooms WHERE PGId = @id", DbHelper.Param("@id", pgId));
                DbHelper.Execute(
                    "INSERT INTO rooms (PGId, RoomType, MonthlyRent, AvailableBeds, IsAvailable) VALUES " +
                    "(@id, 'Single Occupancy', @r1, 2, 1), " +
                    "(@id, 'Double Sharing', @r2, 4, 1), " +
                    "(@id, 'Triple Sharing', @r3, 6, 1)",
                    DbHelper.Param("@id", pgId),
                    DbHelper.Param("@r1", Math.Round(baseRent, 0)),
                    DbHelper.Param("@r2", Math.Round(baseRent / 2m, 0)),
                    DbHelper.Param("@r3", Math.Round(baseRent / 3m, 0)));
            }
            catch { }
        }
    }
}
