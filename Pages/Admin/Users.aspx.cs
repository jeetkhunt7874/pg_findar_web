using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Web.UI.WebControls;
using pg_findar.Data;
using pg_findar.Helpers;

namespace pg_findar.AdminPages
{
    public partial class AdminUsers : Helpers.AdminBasePage
    {
        // Page size for pagination
        private const int PageSize = 10;

        // Keep filter dropdown visible if any filter is chosen
        protected bool FiltersOpen
        {
            get
            {
                return !string.IsNullOrEmpty(ddlRoleFilter.SelectedValue) ||
                       !string.IsNullOrEmpty(ddlStatusFilter.SelectedValue);
            }
        }

        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                DbInitializer.EnsureReady();
                CurrentPage = 0;
                LoadStats();
                LoadUsers();
            }
        }

        // ============================================================
        // 1. LOAD SUMMARY STATS (Total, Active, Inactive)
        // ============================================================
        private void LoadStats()
        {
            try
            {
                using (SqlConnection con = new SqlConnection(DbHelper.ConnectionString))
                {
                    con.Open();

                    // Total registered users
                    using (SqlCommand cmd = new SqlCommand("SELECT COUNT(*) FROM Users", con))
                    {
                        int total = Convert.ToInt32(cmd.ExecuteScalar());
                        litTotal.Text = total.ToString("N0");
                    }

                    // Active users (isActive = 1)
                    using (SqlCommand cmd = new SqlCommand("SELECT COUNT(*) FROM Users WHERE ISNULL(isActive, 1) = 1", con))
                    {
                        int active = Convert.ToInt32(cmd.ExecuteScalar());
                        litActive.Text = active.ToString("N0");
                    }

                    // Inactive users (isActive = 0)
                    using (SqlCommand cmd = new SqlCommand("SELECT COUNT(*) FROM Users WHERE ISNULL(isActive, 1) = 0", con))
                    {
                        int inactive = Convert.ToInt32(cmd.ExecuteScalar());
                        litInactive.Text = inactive.ToString("N0");
                    }
                }
            }
            catch
            {
                litTotal.Text = "0";
                litActive.Text = "0";
                litInactive.Text = "0";
            }
        }

        // ============================================================
        // 2. LOAD USERS LIST WITH SEARCH, FILTER & PAGINATION
        // ============================================================
        private void LoadUsers()
        {
            try
            {
                DataTable dt = new DataTable();

                using (SqlConnection con = new SqlConnection(DbHelper.ConnectionString))
                {
                    con.Open();

                    // Base SQL query
                    string query = @"
                        SELECT 
                            UserID, 
                            Username, 
                            Email, 
                            ISNULL(phone, '') AS phone, 
                            ISNULL(userRole, 'User') AS userRole, 
                            ISNULL(isActive, 1) AS isActive,
                            ISNULL(createdAt, GETDATE()) AS createdAt 
                        FROM Users 
                        WHERE 1 = 1 ";

                    string searchText = txtSearch.Text.Trim();
                    string roleFilter = ddlRoleFilter.SelectedValue;
                    string statusFilter = ddlStatusFilter.SelectedValue;

                    // Add search condition if entered
                    if (!string.IsNullOrEmpty(searchText))
                    {
                        query += " AND (Username LIKE @search OR Email LIKE @search OR phone LIKE @search) ";
                    }

                    // Add role filter if selected
                    if (!string.IsNullOrEmpty(roleFilter))
                    {
                        query += " AND userRole = @role ";
                    }

                    // Add status filter (Active or Inactive)
                    if (!string.IsNullOrEmpty(statusFilter))
                    {
                        query += " AND ISNULL(isActive, 1) = @status ";
                    }

                    query += " ORDER BY UserID DESC";

                    using (SqlCommand cmd = new SqlCommand(query, con))
                    {
                        if (!string.IsNullOrEmpty(searchText))
                            cmd.Parameters.AddWithValue("@search", "%" + searchText + "%");

                        if (!string.IsNullOrEmpty(roleFilter))
                            cmd.Parameters.AddWithValue("@role", roleFilter);

                        if (!string.IsNullOrEmpty(statusFilter))
                            cmd.Parameters.AddWithValue("@status", statusFilter == "1" ? 1 : 0);

                        using (SqlDataAdapter da = new SqlDataAdapter(cmd))
                        {
                            da.Fill(dt);
                        }
                    }
                }

                // Check if any users found
                if (dt.Rows.Count > 0)
                {
                    int totalCount = dt.Rows.Count;
                    int skip = CurrentPage * PageSize;

                    var pagedRows = dt.AsEnumerable().Skip(skip).Take(PageSize);
                    if (pagedRows.Any())
                    {
                        rptUsers.DataSource = pagedRows.CopyToDataTable();
                    }
                    else
                    {
                        CurrentPage = 0;
                        rptUsers.DataSource = dt.AsEnumerable().Take(PageSize).CopyToDataTable();
                    }

                    rptUsers.DataBind();
                    rptUsers.Visible = true;
                    pnlEmpty.Visible = false;

                    // Update pager
                    pager.Bind(CurrentPage, PageSize, totalCount, "users");
                }
                else
                {
                    rptUsers.Visible = false;
                    pnlEmpty.Visible = true;
                    pager.Bind(0, PageSize, 0, "users");
                }
            }
            catch
            {
                rptUsers.Visible = false;
                pnlEmpty.Visible = true;
                pager.Bind(0, PageSize, 0, "users");
            }
        }

        // ============================================================
        // 3. SEARCH & FILTER EVENTS
        // ============================================================
        protected void btnSearch_Click(object sender, EventArgs e)
        {
            CurrentPage = 0;
            LoadUsers();
        }

        protected void Filter_Changed(object sender, EventArgs e)
        {
            CurrentPage = 0;
            LoadUsers();
        }

        protected void btnReset_Click(object sender, EventArgs e)
        {
            txtSearch.Text = string.Empty;
            ddlRoleFilter.SelectedIndex = 0;
            ddlStatusFilter.SelectedIndex = 0;
            CurrentPage = 0;
            LoadUsers();
        }

        protected void pager_PageChanged(object sender, Controls.PageChangedEventArgs e)
        {
            CurrentPage = e.PageIndex;
            LoadUsers();
        }

        // ============================================================
        // 4. ROW COMMANDS (EDIT / DELETE)
        // ============================================================
        protected void rptUsers_ItemCommand(object source, RepeaterCommandEventArgs e)
        {
            int userId;
            if (!int.TryParse(Convert.ToString(e.CommandArgument), out userId))
                return;

            if (e.CommandName == "EditUser")
            {
                OpenEditModal(userId);
            }
            else if (e.CommandName == "DeleteUser")
            {
                DeleteUser(userId);
            }
        }

        // ============================================================
        // 6. ADD & EDIT MODAL OPERATIONS
        // ============================================================
        protected void btnAddUser_Click(object sender, EventArgs e)
        {
            EditingId = 0;
            litModalTitle.Text = "Add User";
            litPasswordLabel.Text = "Password *";
            txtName.Text = string.Empty;
            txtEmail.Text = string.Empty;
            txtPhone.Text = string.Empty;
            txtPassword.Text = string.Empty;
            ddlRole.SelectedValue = "User";
            ddlStatus.SelectedValue = "1"; // Active by default
            lblModalError.Visible = false;
            pnlModal.Visible = true;
        }

        private void OpenEditModal(int userId)
        {
            try
            {
                using (SqlConnection con = new SqlConnection(DbHelper.ConnectionString))
                {
                    con.Open();
                    using (SqlCommand cmd = new SqlCommand("SELECT UserID, Username, Email, phone, userRole, ISNULL(isActive, 1) AS isActive FROM Users WHERE UserID = @id", con))
                    {
                        cmd.Parameters.AddWithValue("@id", userId);
                        using (SqlDataReader r = cmd.ExecuteReader())
                        {
                            if (r.Read())
                            {
                                EditingId = userId;
                                litModalTitle.Text = "Edit User";
                                litPasswordLabel.Text = "New Password (leave blank to keep current)";

                                txtName.Text = r["Username"].ToString();
                                txtEmail.Text = r["Email"].ToString();
                                txtPhone.Text = r["phone"] != DBNull.Value ? r["phone"].ToString() : "";

                                string role = r["userRole"] != DBNull.Value ? r["userRole"].ToString() : "User";
                                if (ddlRole.Items.FindByValue(role) != null)
                                    ddlRole.SelectedValue = role;

                                bool isActive = Convert.ToBoolean(r["isActive"]);
                                ddlStatus.SelectedValue = isActive ? "1" : "0";

                                txtPassword.Text = string.Empty;
                                lblModalError.Visible = false;
                                pnlModal.Visible = true;
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                UiHelper.ShowToast(this, "Failed to load user details: " + ex.Message, "error");
            }
        }

        private void DeleteUser(int userId)
        {
            // Prevent deleting own logged in account
            int currentUserId = Convert.ToInt32(Session["UserID"] ?? 0);
            if (userId == currentUserId)
            {
                UiHelper.ShowToast(this, "Action Denied", "You cannot delete your own logged-in account.", "error");
                return;
            }

            try
            {
                using (SqlConnection con = new SqlConnection(DbHelper.ConnectionString))
                {
                    con.Open();

                    // Clean up all related records first (payments, bookings, reviews, wishlist) to avoid foreign key errors
                    string deleteSql = @"
                        -- 1. Delete user's payments (or payments on user's bookings)
                        DELETE FROM payments WHERE UserId = @id OR BookingId IN (SELECT BookingId FROM booking WHERE UserId = @id);

                        -- 2. Delete user's bookings
                        DELETE FROM booking WHERE UserId = @id;

                        -- 3. Delete user's reviews
                        DELETE FROM reviews WHERE UserId = @id;

                        -- 4. Delete user's saved wishlist items
                        DELETE FROM SavedPGs WHERE UserId = @id;

                        -- 5. Delete the user
                        DELETE FROM Users WHERE UserID = @id;";

                    using (SqlCommand cmd = new SqlCommand(deleteSql, con))
                    {
                        cmd.Parameters.AddWithValue("@id", userId);
                        cmd.ExecuteNonQuery();
                    }
                }

                UiHelper.ShowToast(this, "Success", "User deleted successfully.", "success");
                LoadStats();
                LoadUsers();
            }
            catch (Exception ex)
            {
                UiHelper.ShowToast(this, "Error", "Failed to delete user: " + ex.Message, "error");
            }
        }

        protected void btnCancel_Click(object sender, EventArgs e)
        {
            pnlModal.Visible = false;
        }

        protected void btnSave_Click(object sender, EventArgs e)
        {
            string name = txtName.Text.Trim();
            string email = txtEmail.Text.Trim();
            string phone = txtPhone.Text.Trim();
            string role = ddlRole.SelectedValue;
            bool isActive = ddlStatus.SelectedValue == "1";
            string password = txtPassword.Text.Trim();

            // 1. Basic validation
            if (string.IsNullOrEmpty(name))
            {
                lblModalError.Text = "Please enter the user's full name.";
                lblModalError.Visible = true;
                return;
            }

            if (string.IsNullOrEmpty(email))
            {
                lblModalError.Text = "Please enter a valid email address.";
                lblModalError.Visible = true;
                return;
            }

            // If new user, password is required
            if (EditingId == 0 && string.IsNullOrEmpty(password))
            {
                lblModalError.Text = "Please enter a password for the new user.";
                lblModalError.Visible = true;
                return;
            }

            try
            {
                using (SqlConnection con = new SqlConnection(DbHelper.ConnectionString))
                {
                    con.Open();

                    // Check for duplicate email
                    using (SqlCommand chkCmd = new SqlCommand("SELECT COUNT(*) FROM Users WHERE Email = @email AND UserID <> @id", con))
                    {
                        chkCmd.Parameters.AddWithValue("@email", email);
                        chkCmd.Parameters.AddWithValue("@id", EditingId);
                        int count = Convert.ToInt32(chkCmd.ExecuteScalar());
                        if (count > 0)
                        {
                            lblModalError.Text = "A user with this email address already exists.";
                            lblModalError.Visible = true;
                            return;
                        }
                    }

                    if (EditingId == 0)
                    {
                        // INSERT NEW USER
                        string sql = @"
                            INSERT INTO Users (Username, Email, phone, password, gender, profilePic, userRole, isActive, createdAt) 
                            VALUES (@n, @e, @p, @pwd, 'Male', '', @r, @active, GETDATE())";

                        using (SqlCommand cmd = new SqlCommand(sql, con))
                        {
                            cmd.Parameters.AddWithValue("@n", name);
                            cmd.Parameters.AddWithValue("@e", email);
                            cmd.Parameters.AddWithValue("@p", phone);
                            cmd.Parameters.AddWithValue("@pwd", PasswordHelper.Hash(password));
                            cmd.Parameters.AddWithValue("@r", role);
                            cmd.Parameters.AddWithValue("@active", isActive ? 1 : 0);
                            cmd.ExecuteNonQuery();
                        }

                        UiHelper.ShowToast(this, "Success", "New user created successfully.", "success");
                    }
                    else
                    {
                        // UPDATE EXISTING USER
                        string sql;
                        if (!string.IsNullOrEmpty(password))
                        {
                            sql = "UPDATE Users SET Username = @n, Email = @e, phone = @p, userRole = @r, isActive = @active, password = @pwd WHERE UserID = @id";
                        }
                        else
                        {
                            sql = "UPDATE Users SET Username = @n, Email = @e, phone = @p, userRole = @r, isActive = @active WHERE UserID = @id";
                        }

                        using (SqlCommand cmd = new SqlCommand(sql, con))
                        {
                            cmd.Parameters.AddWithValue("@n", name);
                            cmd.Parameters.AddWithValue("@e", email);
                            cmd.Parameters.AddWithValue("@p", phone);
                            cmd.Parameters.AddWithValue("@r", role);
                            cmd.Parameters.AddWithValue("@active", isActive ? 1 : 0);
                            cmd.Parameters.AddWithValue("@id", EditingId);

                            if (!string.IsNullOrEmpty(password))
                            {
                                cmd.Parameters.AddWithValue("@pwd", PasswordHelper.Hash(password));
                            }

                            cmd.ExecuteNonQuery();
                        }

                        UiHelper.ShowToast(this, "Success", "User updated successfully.", "success");
                    }
                }

                pnlModal.Visible = false;
                LoadStats();
                LoadUsers();
            }
            catch (Exception ex)
            {
                lblModalError.Text = "Error saving user: " + ex.Message;
                lblModalError.Visible = true;
            }
        }

        // ============================================================
        // 7. UI HELPER METHODS FOR REPEATER BINDING
        // ============================================================
        protected string GetInitials(object nameObj)
        {
            if (nameObj == null) return "U";
            string name = nameObj.ToString().Trim();
            if (string.IsNullOrEmpty(name)) return "U";

            string[] parts = name.Split(new[] { ' ' }, StringSplitOptions.RemoveEmptyEntries);
            if (parts.Length >= 2)
            {
                return (parts[0][0].ToString() + parts[1][0].ToString()).ToUpper();
            }
            return name.Substring(0, Math.Min(2, name.Length)).ToUpper();
        }

        protected string GetAvatarClass(int index)
        {
            return "av-" + (index % 5);
        }

        protected string GetRoleCssClass(object roleObj)
        {
            string role = Convert.ToString(roleObj).Trim().ToLower();
            if (role == "admin") return "role-admin";
            return "role-user";
        }
    }
}
