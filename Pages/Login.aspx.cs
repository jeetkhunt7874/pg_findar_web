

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

            // Admin accounts (stored in the Users table with Role = Admin) go to the admin panel.
            AppUser admin = null;
            try
            {
                DbInitializer.EnsureReady();
                admin = new UserRepository().ValidateAdmin(email, password);
            }
            catch (Exception)
            {
                // Database not reachable: fall back to normal user sign-in below.
            }

            if (admin != null)
            {
                AdminSession.SignIn(Session, admin);
                Response.Redirect("~/Pages/Admin/Dashboard.aspx");
                return;
            }

            try
            {
                SqlConnection con = new SqlConnection(DbHelper.ConnectionString);
                con.Open();
                string query = "SELECT UserID, Username, Email, phone, gender, userRole FROM Users WHERE Email = @Email AND password = @Password";
                SqlCommand cmd = new SqlCommand(query, con);
                cmd.Parameters.AddWithValue("@Email", email);
                cmd.Parameters.AddWithValue("@Password", password);

                SqlDataReader reader = cmd.ExecuteReader();
                if (reader.Read())
                {
                    int userId = Convert.ToInt32(reader["UserID"]);
                    string userName = reader["Username"].ToString();
                    string userEmail = reader["Email"].ToString();
                    string userPhone = reader["phone"] != DBNull.Value ? reader["phone"].ToString() : "";
                    string userGender = reader["gender"] != DBNull.Value ? reader["gender"].ToString() : "Male";
                    string userRole = reader["userRole"] != DBNull.Value ? reader["userRole"].ToString() : "User";

                    reader.Close();
                    con.Close();

                    // Set session variables
                    Session["IsLoggedIn"] = true;
                    Session["UserID"] = userId;
                    Session["UserName"] = userName;
                    Session["UserEmail"] = userEmail;
                    Session["UserPhone"] = userPhone;
                    Session["UserGender"] = userGender;
                    Session["UserRole"] = userRole;

                    string returnUrl = Request.QueryString["ReturnUrl"] ?? Request.QueryString["returnUrl"];
                    if (string.IsNullOrEmpty(returnUrl))
                    {
                        returnUrl = ResolveUrl("~/Default.aspx");
                    }

                    Response.Write("<script>alert('Login Successful! Welcome back, " + userName + "');window.location='" + returnUrl + "';</script>");
                }
                else
                {
                    reader.Close();
                    con.Close();

                    lblMessage.Text = "Invalid email or password. Please try again.";
                    lblMessage.CssClass = "message-alert error";
                    lblMessage.Visible = true;
                    Response.Write("<script>alert('Invalid Email or Password. Please try again.');</script>");
                }
            }
            catch (Exception ex)
            {
                lblMessage.Text = "Database connection error: " + ex.Message;
                lblMessage.CssClass = "message-alert error";
                lblMessage.Visible = true;
            }
        }
    }
}
