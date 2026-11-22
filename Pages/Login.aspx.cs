using System;
using System.Data.SqlClient;
using System.Web.UI;
using System.Web.UI.WebControls;
using pg_findar.Data;
using pg_findar.Entities;
using pg_findar.Helpers;
using pg_findar.Repositories;

namespace pg_findar.Pages
{
    public partial class Login : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                string returnUrl = Request.QueryString["ReturnUrl"] ?? Request.QueryString["returnUrl"];
                if (!string.IsNullOrEmpty(returnUrl))
                {
                    lblMessage.Text = "<i class=\"bi bi-shield-lock-fill\"></i> Please login first to view PG details.";
                    lblMessage.CssClass = "message-alert info";
                    lblMessage.Visible = true;
                }
            }
        }

        protected void btnLogin_Click(object sender, EventArgs e)
        {
            string email = txtEmail.Text.Trim();
            string password = txtPassword.Text.Trim();

            if (string.IsNullOrEmpty(email) || string.IsNullOrEmpty(password))
            {
                lblMessage.Text = "Please enter both email and password.";
                lblMessage.CssClass = "message-alert error";
                lblMessage.Visible = true;
                return;
            }

            // Ensure DB initialization is safe and ready
            try
            {
                DbInitializer.EnsureReady();
            }
            catch { }

            // Check if admin login through repository
            AppUser admin = null;
            try
            {
                admin = new UserRepository().ValidateAdmin(email, password);
            }
            catch { }

            if (admin != null)
            {
                AdminSession.SignIn(Session, admin);
                Session["IsLoggedIn"] = true;
                Session["UserID"] = admin.Id;
                Session["UserName"] = admin.Username;
                Session["UserEmail"] = admin.Email;
                Session["UserRole"] = "Admin";
                UiHelper.ShowToast(this, "Login Successful!", "Welcome back, " + admin.Username + "!", "success", ResolveUrl("~/Pages/Admin/Dashboard.aspx"));
                return;
            }

            // Normal user or fallback admin authentication directly against Users table
            try
            {
                using (SqlConnection con = new SqlConnection(DbHelper.ConnectionString))
                {
                    con.Open();
                    string query = "SELECT UserID, Username, Email, phone, gender, profilePic, userRole, password, ISNULL(isActive, 1) AS isActive FROM Users WHERE Email = @Email";
                    using (SqlCommand cmd = new SqlCommand(query, con))
                    {
                        cmd.Parameters.AddWithValue("@Email", email);
                        using (SqlDataReader reader = cmd.ExecuteReader())
                        {
                            if (reader.Read())
                            {
                                string dbPassword = reader["password"] != DBNull.Value ? reader["password"].ToString() : "";
                                bool passwordMatches = string.Equals(password, dbPassword, StringComparison.Ordinal) ||
                                                       PasswordHelper.Verify(password, dbPassword);

                                if (passwordMatches)
                                {
                                    bool isActive = Convert.ToBoolean(reader["isActive"]);
                                    if (!isActive)
                                    {
                                        lblMessage.Text = "<i class=\"bi bi-exclamation-triangle-fill\"></i> Your account has been deactivated. Please contact the administrator.";
                                        lblMessage.CssClass = "message-alert error";
                                        lblMessage.Visible = true;
                                        return;
                                    }

                                    int userId = Convert.ToInt32(reader["UserID"]);
                                    string userName = reader["Username"].ToString();
                                    string userEmail = reader["Email"].ToString();
                                    string userPhone = reader["phone"] != DBNull.Value ? reader["phone"].ToString() : "";
                                    string userGender = reader["gender"] != DBNull.Value ? reader["gender"].ToString() : "Male";
                                    string userRole = reader["userRole"] != DBNull.Value ? reader["userRole"].ToString() : "User";
                                    string userPic = reader["profilePic"] != DBNull.Value ? reader["profilePic"].ToString() : "";

                                    // Set session variables
                                    Session["IsLoggedIn"] = true;
                                    Session["UserID"] = userId;
                                    Session["UserName"] = userName;
                                    Session["UserEmail"] = userEmail;
                                    Session["UserPhone"] = userPhone;
                                    Session["UserGender"] = userGender;
                                    Session["UserRole"] = userRole;
                                    Session["UserPic"] = userPic;

                                    if (string.Equals(userRole, "Admin", StringComparison.OrdinalIgnoreCase))
                                    {
                                        var adminObj = new AppUser
                                        {
                                            Id = userId,
                                            Username = userName,
                                            Email = userEmail,
                                            Phone = userPhone,
                                            Gender = userGender,
                                            UserRole = userRole
                                        };
                                        AdminSession.SignIn(Session, adminObj);
                                        UiHelper.ShowToast(this, "Login Successful!", "Welcome back, " + userName + "!", "success", ResolveUrl("~/Pages/Admin/Dashboard.aspx"));
                                        return;
                                    }

                                    string returnUrl = Request.QueryString["ReturnUrl"] ?? Request.QueryString["returnUrl"];
                                    if (string.IsNullOrEmpty(returnUrl))
                                    {
                                        returnUrl = ResolveUrl("~/Default.aspx");
                                    }

                                    // Display modern SweetAlert popup box instead of browser alert
                                    UiHelper.ShowToast(this, "Login Successful!", "Welcome back, " + userName + "!", "success", returnUrl);
                                    return;
                                }
                            }
                        }
                    }
                }

                lblMessage.Text = "Invalid email or password. Please try again.";
                lblMessage.CssClass = "message-alert error";
                lblMessage.Visible = true;
                UiHelper.ShowToast(this, "Login Failed", "Invalid email or password. Please try again.", "error");
            }
            catch (Exception ex)
            {
                lblMessage.Text = "Database connection error: " + ex.Message;
                lblMessage.CssClass = "message-alert error";
                lblMessage.Visible = true;
                UiHelper.ShowToast(this, "Error", "Database connection error: " + ex.Message, "error");
            }
        }
    }
}
