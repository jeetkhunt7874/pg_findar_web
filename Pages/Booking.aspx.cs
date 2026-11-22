using System;
using System.Data.SqlClient;
using System.Web.UI;
using pg_findar.Models;

namespace pg_findar.Pages
{
    public partial class Booking : System.Web.UI.Page
    {
        // Dynamic PG properties loaded from database
        public string SelectedPGName = "Green Nest PG";
        public string SelectedPGLocation = "Rajkot, Gujarat";
        public string SelectedPGRent = "₹6,500";
        public decimal BaseRentNumeric = 6500m;
        public string SelectedPGImage = "~/images/Green Nest PG.png";

        protected void Page_Load(object sender, EventArgs e)
        {
            // Always resolve the selected PG details
            LoadSelectedPG();

            if (!IsPostBack)
            {
                // Set default move-in date if empty
                if (string.IsNullOrEmpty(txtMoveInDate.Text))
                {
                    txtMoveInDate.Text = DateTime.Today.AddDays(1).ToString("yyyy-MM-dd");
                }

                // Load static/read-only tenant details directly from Users table
                LoadTenantDetails();

                // Restore previous booking session duration/room type if present
                if (Session["CurrentBooking"] is BookingModel existingBooking)
                {
                    if (!string.IsNullOrEmpty(existingBooking.MoveInDate)) txtMoveInDate.Text = existingBooking.MoveInDate;

                    if (ddlDuration.Items.FindByValue(existingBooking.DurationMonths.ToString()) != null)
                    {
                        ddlDuration.SelectedValue = existingBooking.DurationMonths.ToString();
                    }

                    if (ddlRoomType.Items.FindByValue(existingBooking.RoomType) != null)
                    {
                        ddlRoomType.SelectedValue = existingBooking.RoomType;
                    }
                }
            }
        }

        // ============================================================
        // LoadTenantDetails: fetches static tenant info from Users table (ADO.NET)
        // These details are displayed read-only so tenant cannot change them here
        // ============================================================
        private void LoadTenantDetails()
        {
            int userId = 0;
            if (Session["UserID"] != null) int.TryParse(Session["UserID"].ToString(), out userId);
            string userEmail = Session["UserEmail"] != null ? Session["UserEmail"].ToString() : "";

            try
            {
                using (SqlConnection con = new SqlConnection(DbHelper.ConnectionString))
                {
                    con.Open();

                    // Query tenant details directly from Users table
                    string query = "SELECT TOP 1 Username, phone, Email, gender FROM Users WHERE ";
                    if (userId > 0)
                        query += "UserID = @u";
                    else if (!string.IsNullOrEmpty(userEmail))
                        query += "Email = @em";
                    else
                        query += "UserID = 1"; // Fallback to first user

                    using (SqlCommand cmd = new SqlCommand(query, con))
                    {
                        if (userId > 0)
                            cmd.Parameters.AddWithValue("@u", userId);
                        else if (!string.IsNullOrEmpty(userEmail))
                            cmd.Parameters.AddWithValue("@em", userEmail);

                        using (SqlDataReader reader = cmd.ExecuteReader())
                        {
                            if (reader.Read())
                            {
                                txtFullName.Text = reader["Username"] != DBNull.Value ? reader["Username"].ToString() : "";
                                txtEmail.Text    = reader["Email"]    != DBNull.Value ? reader["Email"].ToString()    : "";
                                txtPhone.Text    = reader["phone"]    != DBNull.Value ? reader["phone"].ToString()    : "";
                                string gen       = reader["gender"]   != DBNull.Value ? reader["gender"].ToString()   : "Male";

                                if (ddlGender.Items.FindByValue(gen) != null)
                                {
                                    ddlGender.SelectedValue = gen;
                                }
                            }
                        }
                    }
                }
            }
            catch
            {
                // Fallback from session if database query fails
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

            if (string.IsNullOrWhiteSpace(fullName) || string.IsNullOrWhiteSpace(phone) || string.IsNullOrWhiteSpace(email))
            {
                lblBookingError.Text = "Tenant details not found. Please complete your profile first.";
                lblBookingError.Visible = true;
                return;
            }

            lblBookingError.Visible = false;

            string pgParam = Request.QueryString["id"] ?? Request.QueryString["pgId"];
            int pgId = 1;
            if (!string.IsNullOrEmpty(pgParam)) int.TryParse(pgParam, out pgId);
            if (pgId < 1) pgId = 1;

            // Calculate monthly rent based on room type sharing:
            // - Single Occupancy = Base rent (e.g., ₹6,500)
            // - Double Sharing   = Base rent divided by 2 (e.g., ₹3,250)
            // - Triple Sharing   = Base rent divided by 3 (e.g., ₹2,167)
            decimal calculatedRent = BaseRentNumeric;
            if (roomType == "Double Sharing")
            {
                calculatedRent = Math.Round(BaseRentNumeric / 2m, 0);
            }
            else if (roomType == "Triple Sharing")
            {
                calculatedRent = Math.Round(BaseRentNumeric / 3m, 0);
            }

            BookingModel booking = new BookingModel
            {
                PGId = pgId,
                PGName = SelectedPGName,
                PGLocation = SelectedPGLocation,
                MonthlyRent = calculatedRent > 0 ? calculatedRent : 6500m,
                FullName = fullName,
                Phone = phone,
                Email = email,
                Gender = gender,
                RoomType = roomType,
                MoveInDate = string.IsNullOrWhiteSpace(moveInDate) ? DateTime.Today.ToString("yyyy-MM-dd") : moveInDate,
                DurationMonths = duration
            };

            Session["CurrentBooking"] = booking;

            Response.Redirect("~/Pages/Payment.aspx?duration=" + duration);
        }

        // ============================================================
        // LoadSelectedPG: loads dynamic PG details if id is passed in URL
        // ============================================================
        private void LoadSelectedPG()
        {
            string pgParam = Request.QueryString["id"] ?? Request.QueryString["pgId"];
            int pgId = 0;
            if (!string.IsNullOrEmpty(pgParam) && int.TryParse(pgParam, out pgId) && pgId > 0)
            {
                try
                {
                    using (SqlConnection con = new SqlConnection(DbHelper.ConnectionString))
                    {
                        con.Open();
                        using (SqlCommand cmd = new SqlCommand("SELECT PGName, City, Address, MonthlyRent FROM pgs WHERE PGId = @id", con))
                        {
                            cmd.Parameters.AddWithValue("@id", pgId);
                            using (SqlDataReader r = cmd.ExecuteReader())
                            {
                                if (r.Read())
                                {
                                    SelectedPGName = r["PGName"].ToString();
                                    string city = r["City"] != DBNull.Value ? r["City"].ToString() : "Rajkot";
                                    string addr = r["Address"] != DBNull.Value ? r["Address"].ToString() : "Gujarat";
                                    SelectedPGLocation = city + ", " + addr;
                                    
                                    if (r["MonthlyRent"] != DBNull.Value)
                                    {
                                        BaseRentNumeric = Convert.ToDecimal(r["MonthlyRent"]);
                                    }
                                    SelectedPGRent = "₹" + BaseRentNumeric.ToString("N0");

                                    string png = "~/images/" + SelectedPGName + ".png";
                                    string jpg = "~/images/" + SelectedPGName + ".jpg";
                                    if (System.IO.File.Exists(Server.MapPath(png)))
                                        SelectedPGImage = png;
                                    else if (System.IO.File.Exists(Server.MapPath(jpg)))
                                        SelectedPGImage = jpg;
                                }
                            }
                        }
                    }
                }
                catch { }
            }
        }
    }
}
