using System;
using System.Collections.Generic;
using System.Data;
using System.Globalization;
using System.Text;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using pg_findar.Data;
using pg_findar.Helpers;
using pg_findar.Models;

namespace pg_findar.Pages
{
    public partial class Booking : Page
    {
        public string SelectedPGName = "Green Nest PG";
        public string SelectedPGLocation = "Rajkot, Gujarat";
        public string SelectedPGRent = "₹6,500";
        public decimal BaseRentNumeric = 6500m;
        public decimal SelectedPGDeposit = 5000m;
        public string SelectedPGImage = "~/images/Green Nest PG.png";
        public string RoomRentMapJson = "{}";
        private int ResolvedPGId = 1;
        private readonly Dictionary<string, decimal> _roomRents = new Dictionary<string, decimal>(StringComparer.OrdinalIgnoreCase);

        protected void Page_Load(object sender, EventArgs e)
        {
            DbInitializer.EnsureReady();
            if (Session["IsLoggedIn"] == null || !(bool)Session["IsLoggedIn"])
            {
                Response.Redirect("~/Pages/Login.aspx?ReturnUrl=" + HttpUtility.UrlEncode(Request.RawUrl));
                return;
            }

            LoadSelectedPG();
            LoadRoomsForPG(ResolvedPGId);

            if (!IsPostBack)
            {
                txtMoveInDate.Attributes["min"] = DateTime.Today.ToString("yyyy-MM-dd");

                DateTime qDate;
                if (!string.IsNullOrEmpty(Request.QueryString["date"]) && DateTime.TryParse(Request.QueryString["date"], out qDate) && qDate.Date >= DateTime.Today)
                    txtMoveInDate.Text = qDate.ToString("yyyy-MM-dd");
                else if (string.IsNullOrEmpty(txtMoveInDate.Text))
                    txtMoveInDate.Text = DateTime.Today.AddDays(1).ToString("yyyy-MM-dd");

                LoadTenantDetails();

                if (Session["CurrentBooking"] is BookingModel existingBooking && existingBooking.PGId == ResolvedPGId)
                {
                    if (!string.IsNullOrEmpty(existingBooking.MoveInDate)) txtMoveInDate.Text = existingBooking.MoveInDate;
                    if (ddlDuration.Items.FindByValue(existingBooking.DurationMonths.ToString()) != null)
                        ddlDuration.SelectedValue = existingBooking.DurationMonths.ToString();
                    if (ddlRoomType.Items.FindByValue(existingBooking.RoomType) != null)
                        ddlRoomType.SelectedValue = existingBooking.RoomType;
                }

                litInitialRent.Text = HttpUtility.HtmlEncode(SelectedPGRent);
            }
        }

        private void LoadTenantDetails()
        {
            int userId = DbHelper.ResolveUserId(Session);
            try
            {
                DataTable dt = DbHelper.GetDataTable(
                    "SELECT TOP 1 Username, phone, Email, gender FROM Users WHERE UserID = @u",
                    DbHelper.Param("@u", userId));

                if (dt.Rows.Count > 0)
                {
                    DataRow r = dt.Rows[0];
                    txtFullName.Text = r["Username"] != DBNull.Value ? r["Username"].ToString() : "";
                    txtEmail.Text = r["Email"] != DBNull.Value ? r["Email"].ToString() : "";
                    txtPhone.Text = r["phone"] != DBNull.Value ? r["phone"].ToString() : "";
                    string gen = r["gender"] != DBNull.Value ? r["gender"].ToString() : "Male";
                    if (ddlGender.Items.FindByValue(gen) != null) ddlGender.SelectedValue = gen;
                }
            }
            catch
            {
                if (Session["UserName"] != null) txtFullName.Text = Session["UserName"].ToString();
                if (Session["UserEmail"] != null) txtEmail.Text = Session["UserEmail"].ToString();
                if (Session["UserPhone"] != null) txtPhone.Text = Session["UserPhone"].ToString();
                if (Session["UserGender"] != null && ddlGender.Items.FindByValue(Session["UserGender"].ToString()) != null)
                    ddlGender.SelectedValue = Session["UserGender"].ToString();
            }
        }

        protected void btnProceedPay_Click(object sender, EventArgs e)
        {
            // Read static tenant details (from read-only textboxes or database)
            string fullName = txtFullName.Text.Trim();
            string phone = txtPhone.Text.Trim();
            string email = txtEmail.Text.Trim();
            string gender = ddlGender.SelectedValue;

            // If empty, re-fetch from database to ensure tenant details are present
            if (string.IsNullOrEmpty(fullName) || string.IsNullOrEmpty(email))
            {
                LoadTenantDetails();
                fullName = txtFullName.Text.Trim();
                phone = txtPhone.Text.Trim();
                email = txtEmail.Text.Trim();
                gender = ddlGender.SelectedValue;
            }

            string moveInDate = txtMoveInDate.Text.Trim();
            string roomType = ddlRoomType.SelectedValue;

            int duration = 1;
            int.TryParse(ddlDuration.SelectedValue, out duration);
            if (duration < 1) duration = 1;

            DateTime parsedMoveIn;
            if (!DateTime.TryParse(moveInDate, out parsedMoveIn) || parsedMoveIn.Date < DateTime.Today)
            {
                lblBookingError.Text = "Please select a valid move-in date (today or later).";
                lblBookingError.Visible = true;
                return;
            }

            if (string.IsNullOrWhiteSpace(fullName) || string.IsNullOrWhiteSpace(phone) || string.IsNullOrWhiteSpace(email))
            {
                lblBookingError.Text = "Tenant details not found. Please complete your profile first.";
                lblBookingError.Visible = true;
                return;
            }

            lblBookingError.Visible = false;

            // Determine monthly rent from DB room type pricing or sharing formula
            decimal calculatedRent;
            if (!_roomRents.TryGetValue(roomType, out calculatedRent) || calculatedRent <= 0)
            {
                calculatedRent = BaseRentNumeric;
                if (roomType == "Double Sharing")
                    calculatedRent = Math.Round(BaseRentNumeric / 2m, 0);
                else if (roomType == "Triple Sharing")
                    calculatedRent = Math.Round(BaseRentNumeric / 3m, 0);
            }

            BookingModel booking = new BookingModel
            {
                PGId = ResolvedPGId,
                PGName = SelectedPGName,
                PGLocation = SelectedPGLocation,
                MonthlyRent = calculatedRent > 0 ? calculatedRent : 6500m,
                Deposit = SelectedPGDeposit > 0 ? SelectedPGDeposit : 5000m,
                FullName = fullName,
                Phone = phone,
                Email = email,
                Gender = gender,
                RoomType = roomType,
                MoveInDate = parsedMoveIn.ToString("yyyy-MM-dd"),
                DurationMonths = duration
            };

            Session["CurrentBooking"] = booking;

            Response.Redirect("~/Pages/Payment.aspx?duration=" + duration);
        }

        // ============================================================
        // LoadSelectedPG: loads dynamic PG details from URL id or first active PG
        // ============================================================
        private void LoadSelectedPG()
        {
            string pgParam = Request.QueryString["id"] ?? Request.QueryString["pgId"];
            int pgId;
            int.TryParse(pgParam, out pgId);

            try
            {
                DataTable dt = pgId > 0
                    ? DbHelper.GetDataTable(
                        "SELECT TOP 1 p.PGId, p.PGName, p.City, p.Address, p.MonthlyRent, ISNULL(p.SecurityDeposit, 5000) AS SecurityDeposit, " +
                        "(SELECT TOP 1 img.ImageUrl FROM pgimages img WHERE img.PGId = p.PGId ORDER BY img.IsPrimary DESC, img.ImageId ASC) AS ImageUrl " +
                        "FROM pgs p WHERE p.PGId = @id",
                        DbHelper.Param("@id", pgId))
                    : DbHelper.GetDataTable(
                        "SELECT TOP 1 p.PGId, p.PGName, p.City, p.Address, p.MonthlyRent, ISNULL(p.SecurityDeposit, 5000) AS SecurityDeposit, " +
                        "(SELECT TOP 1 img.ImageUrl FROM pgimages img WHERE img.PGId = p.PGId ORDER BY img.IsPrimary DESC, img.ImageId ASC) AS ImageUrl " +
                        "FROM pgs p WHERE ISNULL(p.IsActive, 1) = 1 ORDER BY p.PGId ASC");

                if (dt.Rows.Count == 0 && pgId > 0)
                {
                    dt = DbHelper.GetDataTable(
                        "SELECT TOP 1 p.PGId, p.PGName, p.City, p.Address, p.MonthlyRent, ISNULL(p.SecurityDeposit, 5000) AS SecurityDeposit, " +
                        "(SELECT TOP 1 img.ImageUrl FROM pgimages img WHERE img.PGId = p.PGId ORDER BY img.IsPrimary DESC, img.ImageId ASC) AS ImageUrl " +
                        "FROM pgs p WHERE ISNULL(p.IsActive, 1) = 1 ORDER BY p.PGId ASC");
                }

                if (dt.Rows.Count == 0) return;

                DataRow r = dt.Rows[0];
                ResolvedPGId = Convert.ToInt32(r["PGId"]);
                SelectedPGName = r["PGName"] != DBNull.Value ? r["PGName"].ToString() : SelectedPGName;
                string city = r["City"] != DBNull.Value ? r["City"].ToString() : "Rajkot";
                string addr = r["Address"] != DBNull.Value ? r["Address"].ToString() : "Gujarat";
                SelectedPGLocation = string.IsNullOrEmpty(addr) ? city : city + ", " + addr;

                if (r["MonthlyRent"] != DBNull.Value)
                    BaseRentNumeric = Convert.ToDecimal(r["MonthlyRent"]);
                if (r["SecurityDeposit"] != DBNull.Value)
                    SelectedPGDeposit = Convert.ToDecimal(r["SecurityDeposit"]);

                SelectedPGRent = "₹" + BaseRentNumeric.ToString("N0");
                string dbImgUrl = r["ImageUrl"] != DBNull.Value ? r["ImageUrl"].ToString() : null;
                SelectedPGImage = UiHelper.ResolvePGImage(this, SelectedPGName, dbImgUrl);
            }
            catch { }
        }

        private void LoadRoomsForPG(int pgId)
        {
            string prevSelected = ddlRoomType.SelectedValue;
            _roomRents.Clear();

            try
            {
                DataTable dt = DbHelper.GetDataTable(
                    "SELECT RoomType, MonthlyRent FROM rooms WHERE PGId = @id AND ISNULL(IsAvailable, 1) = 1 ORDER BY RoomId ASC",
                    DbHelper.Param("@id", pgId));

                if (dt.Rows.Count > 0)
                {
                    foreach (DataRow row in dt.Rows)
                    {
                        string rt = row["RoomType"] != DBNull.Value ? row["RoomType"].ToString().Trim() : "";
                        decimal rRent = row["MonthlyRent"] != DBNull.Value ? Convert.ToDecimal(row["MonthlyRent"]) : 0m;
                        if (!string.IsNullOrEmpty(rt) && rRent > 0 && !_roomRents.ContainsKey(rt))
                            _roomRents[rt] = rRent;
                    }
                }
            }
            catch { }

            if (_roomRents.Count == 0)
            {
                _roomRents["Single Occupancy"] = BaseRentNumeric;
                _roomRents["Double Sharing"] = Math.Round(BaseRentNumeric / 2m, 0);
                _roomRents["Triple Sharing"] = Math.Round(BaseRentNumeric / 3m, 0);
            }

            if (!IsPostBack || ddlRoomType.Items.Count == 0)
            {
                ddlRoomType.Items.Clear();
                foreach (KeyValuePair<string, decimal> kvp in _roomRents)
                    ddlRoomType.Items.Add(new ListItem(kvp.Key, kvp.Key));
                if (!string.IsNullOrEmpty(prevSelected) && ddlRoomType.Items.FindByValue(prevSelected) != null)
                    ddlRoomType.SelectedValue = prevSelected;
            }

            StringBuilder json = new StringBuilder("{");
            bool first = true;
            foreach (KeyValuePair<string, decimal> kvp in _roomRents)
            {
                if (!first) json.Append(",");
                first = false;
                json.Append("\"").Append(HttpUtility.JavaScriptStringEncode(kvp.Key)).Append("\":")
                    .Append(kvp.Value.ToString("0", CultureInfo.InvariantCulture));
            }
            json.Append("}");
            RoomRentMapJson = json.ToString();
        }
    }
}
