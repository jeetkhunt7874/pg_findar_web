using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Web.UI.WebControls;
using pg_findar.Controls;
using pg_findar.Data;
using pg_findar.Helpers;

namespace pg_findar.AdminPages
{
    public partial class AdminUsers : AdminBasePage
    {
        private const int PageSize = 10;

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
            if (IsPostBack) return;
            DbInitializer.EnsureReady();
            CurrentPage = 0;
            LoadStats();
            LoadUsers();
            if (string.Equals(Request.QueryString["action"], "add", StringComparison.OrdinalIgnoreCase))
                OpenAddModal();
        }

        private void LoadStats()
        {
            try
            {
                litTotal.Text = DbHelper.ScalarInt("SELECT COUNT(*) FROM Users").ToString("N0");
                litActive.Text = DbHelper.ScalarInt("SELECT COUNT(*) FROM Users WHERE ISNULL(isActive, 1) = 1").ToString("N0");
                litInactive.Text = DbHelper.ScalarInt("SELECT COUNT(*) FROM Users WHERE ISNULL(isActive, 1) = 0").ToString("N0");
            }
            catch
            {
                litTotal.Text = "0";
                litActive.Text = "0";
                litInactive.Text = "0";
            }
        }

        private void LoadUsers()
        {
            try
            {
                string query = @"
                    SELECT
                        UserID, Username, Email,
                        ISNULL(phone, '') AS phone,
                        ISNULL(userRole, 'User') AS userRole,
                        ISNULL(isActive, 1) AS isActive,
                        ISNULL(createdAt, GETDATE()) AS createdAt
                    FROM Users WHERE 1 = 1";

                List<SqlParameter> ps = new List<SqlParameter>();
                string search = txtSearch.Text.Trim();
                string role = ddlRoleFilter.SelectedValue;
                string status = ddlStatusFilter.SelectedValue;

                if (!string.IsNullOrEmpty(search))
                {
                    query += " AND (Username LIKE @search OR Email LIKE @search OR phone LIKE @search)";
                    ps.Add(DbHelper.Param("@search", "%" + search + "%"));
                }
                if (!string.IsNullOrEmpty(role))
                {
                    query += " AND userRole = @role";
                    ps.Add(DbHelper.Param("@role", role));
                }
                if (!string.IsNullOrEmpty(status))
                {
                    query += " AND ISNULL(isActive, 1) = @status";
                    ps.Add(DbHelper.Param("@status", status == "1" ? 1 : 0));
                }

                query += " ORDER BY UserID DESC";
                DataTable dt = DbHelper.GetDataTable(query, ps.ToArray());

                int total = dt.Rows.Count;
                if (CurrentPage * PageSize >= total && CurrentPage > 0) CurrentPage = 0;

                rptUsers.DataSource = DbHelper.SlicePage(dt, CurrentPage, PageSize);
                rptUsers.DataBind();
                rptUsers.Visible = total > 0;
                pnlEmpty.Visible = total == 0;
                pager.Bind(CurrentPage, PageSize, total, "users");
            }
            catch
            {
                rptUsers.Visible = false;
                pnlEmpty.Visible = true;
                pager.Bind(0, PageSize, 0, "users");
            }
        }

        protected void btnSearch_Click(object sender, EventArgs e) { CurrentPage = 0; LoadUsers(); }
        protected void Filter_Changed(object sender, EventArgs e) { CurrentPage = 0; LoadUsers(); }

        protected void btnReset_Click(object sender, EventArgs e)
        {
            txtSearch.Text = string.Empty;
            ddlRoleFilter.SelectedIndex = 0;
            ddlStatusFilter.SelectedIndex = 0;
            CurrentPage = 0;
            LoadUsers();
        }

        protected void pager_PageChanged(object sender, PageChangedEventArgs e)
        {
            CurrentPage = e.PageIndex;
            LoadUsers();
        }

        protected void rptUsers_ItemCommand(object source, RepeaterCommandEventArgs e)
        {
            int userId;
            if (!int.TryParse(Convert.ToString(e.CommandArgument), out userId)) return;

            if (e.CommandName == "EditUser") OpenEditModal(userId);
            else if (e.CommandName == "DeleteUser") DeleteUser(userId);
        }

        protected void btnAddUser_Click(object sender, EventArgs e)
        {
            OpenAddModal();
        }

        private void OpenAddModal()
        {
            EditingId = 0;
            litModalTitle.Text = "Add User";
            litPasswordLabel.Text = "Password *";
            txtName.Text = string.Empty;
            txtEmail.Text = string.Empty;
            txtPhone.Text = string.Empty;
            txtPassword.Text = string.Empty;
            ddlRole.SelectedValue = "User";
            ddlStatus.SelectedValue = "1";
            lblModalError.Visible = false;
            pnlModal.Visible = true;
        }

        private void OpenEditModal(int userId)
        {
            try
            {
                DataTable dt = DbHelper.GetDataTable(
                    "SELECT TOP 1 UserID, Username, Email, ISNULL(phone, '') AS phone, ISNULL(userRole, 'User') AS userRole, ISNULL(isActive, 1) AS isActive FROM Users WHERE UserID = @id",
                    DbHelper.Param("@id", userId));
                if (dt.Rows.Count == 0) return;

                DataRow r = dt.Rows[0];
                EditingId = userId;
                litModalTitle.Text = "Edit User";
                litPasswordLabel.Text = "New Password (leave blank to keep current)";
                txtName.Text = r["Username"].ToString();
                txtEmail.Text = r["Email"].ToString();
                txtPhone.Text = r["phone"].ToString();

                string role = r["userRole"].ToString();
                if (ddlRole.Items.FindByValue(role) != null) ddlRole.SelectedValue = role;
                ddlStatus.SelectedValue = Convert.ToBoolean(r["isActive"]) ? "1" : "0";
                txtPassword.Text = string.Empty;
                lblModalError.Visible = false;
                pnlModal.Visible = true;
            }
            catch (Exception ex)
            {
                UiHelper.ShowToast(this, "Error", "Failed to load user details: " + ex.Message, "error");
            }
        }

        private void DeleteUser(int userId)
        {
            int currentUserId = Convert.ToInt32(Session["UserID"] ?? 0);
            if (userId == currentUserId)
            {
                UiHelper.ShowToast(this, "Action Denied", "You cannot delete your own logged-in account.", "error");
                return;
            }

            try
            {
                DbHelper.Execute("DELETE FROM payments WHERE UserId = @id OR BookingId IN (SELECT BookingId FROM booking WHERE UserId = @id)", DbHelper.Param("@id", userId));
                DbHelper.Execute("DELETE FROM booking WHERE UserId = @id", DbHelper.Param("@id", userId));
                DbHelper.Execute("DELETE FROM reviews WHERE UserId = @id", DbHelper.Param("@id", userId));
                DbHelper.Execute("DELETE FROM SavedPGs WHERE UserId = @id", DbHelper.Param("@id", userId));
                DbHelper.Execute("DELETE FROM Users WHERE UserID = @id", DbHelper.Param("@id", userId));
                UiHelper.ShowToast(this, "Success", "User deleted successfully.", "success");
                LoadStats();
                LoadUsers();
            }
            catch (Exception ex)
            {
                UiHelper.ShowToast(this, "Error", "Could not delete user: " + ex.Message, "error");
            }
        }

        protected void btnCancel_Click(object sender, EventArgs e) { pnlModal.Visible = false; }

        protected void btnSave_Click(object sender, EventArgs e)
        {
            string name = txtName.Text.Trim();
            string email = txtEmail.Text.Trim();
            string phone = txtPhone.Text.Trim();
            string role = ddlRole.SelectedValue;
            int activeBit = ddlStatus.SelectedValue == "1" ? 1 : 0;
            string password = txtPassword.Text.Trim();

            if (string.IsNullOrEmpty(name)) { ShowError(lblModalError, "Please enter the user's full name."); return; }
            if (string.IsNullOrEmpty(email)) { ShowError(lblModalError, "Please enter a valid email address."); return; }
            if (EditingId == 0 && (string.IsNullOrEmpty(password) || password.Length < 6)) { ShowError(lblModalError, "Please enter a password (minimum 6 characters) for the new user."); return; }
            if (EditingId > 0 && !string.IsNullOrEmpty(password) && password.Length < 6) { ShowError(lblModalError, "New password must be at least 6 characters."); return; }

            try
            {
                int dup = DbHelper.ScalarInt(
                    "SELECT COUNT(*) FROM Users WHERE LOWER(Email) = LOWER(@email) AND UserID <> @id",
                    DbHelper.Param("@email", email), DbHelper.Param("@id", EditingId));
                if (dup > 0)
                {
                    ShowError(lblModalError, "A user with this email address already exists.");
                    return;
                }

                if (EditingId == 0)
                {
                    DbHelper.Execute(
                        "INSERT INTO Users (Username, Email, phone, password, gender, profilePic, userRole, isActive, createdAt) " +
                        "VALUES (@n, @e, @p, @pwd, 'Male', '', @r, @active, GETDATE())",
                        DbHelper.Param("@n", name), DbHelper.Param("@e", email), DbHelper.Param("@p", phone),
                        DbHelper.Param("@pwd", PasswordHelper.Hash(password)), DbHelper.Param("@r", role), DbHelper.Param("@active", activeBit));
                    UiHelper.ShowToast(this, "Success", "New user created successfully.", "success");
                }
                else
                {
                    string sql = string.IsNullOrEmpty(password)
                        ? "UPDATE Users SET Username = @n, Email = @e, phone = @p, userRole = @r, isActive = @active WHERE UserID = @id"
                        : "UPDATE Users SET Username = @n, Email = @e, phone = @p, userRole = @r, isActive = @active, password = @pwd WHERE UserID = @id";

                    List<SqlParameter> ps = new List<SqlParameter>
                    {
                        DbHelper.Param("@n", name), DbHelper.Param("@e", email), DbHelper.Param("@p", phone),
                        DbHelper.Param("@r", role), DbHelper.Param("@active", activeBit), DbHelper.Param("@id", EditingId)
                    };
                    if (!string.IsNullOrEmpty(password)) ps.Add(DbHelper.Param("@pwd", PasswordHelper.Hash(password)));

                    DbHelper.Execute(sql, ps.ToArray());
                    UiHelper.ShowToast(this, "Success", "User updated successfully.", "success");
                }

                pnlModal.Visible = false;
                LoadStats();
                LoadUsers();
            }
            catch (Exception ex)
            {
                ShowError(lblModalError, "Error saving user: " + ex.Message);
            }
        }

        protected string GetInitials(object nameObj) { return UiHelper.GetInitials(nameObj); }
        protected string GetAvatarClass(int index) { return UiHelper.GetAvatarClass(index); }
        protected string GetRoleCssClass(object roleObj)
        {
            return Convert.ToString(roleObj).Trim().ToLower() == "admin" ? "role-admin" : "role-user";
        }
    }
}
