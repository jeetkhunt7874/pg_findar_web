using System;
using System.Linq;
using System.Text.RegularExpressions;
using System.Web.UI.WebControls;
using pg_findar.Controls;
using pg_findar.Entities;
using pg_findar.Helpers;
using pg_findar.Repositories;

namespace pg_findar.AdminPages
{
    public partial class AdminUsers : AdminBasePage
    {
        private const int PageSize = 5;
        private static readonly Regex EmailPattern = new Regex(@"^[^@\s]+@[^@\s]+\.[^@\s]+$", RegexOptions.Compiled);
        private readonly UserRepository _users = new UserRepository();

        /// <summary>Keeps the filter row open after a postback if any filter is active (ViewState).</summary>
        protected bool FiltersOpen
        {
            get { return ddlRoleFilter.SelectedIndex > 0 || ddlStatusFilter.SelectedIndex > 0; }
        }

        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack) LoadData();
        }

        protected override void LoadData()
        {
            FillList(ddlRoleFilter, UserRoles.All, "All roles");
            FillList(ddlStatusFilter, new[] { "Active", "Inactive" }, "All statuses");
            FillList(ddlRole, UserRoles.All, null);
            FillList(ddlStatus, new[] { "Active", "Inactive" }, null);

            BindGrid();

            // QueryString state: the dashboard "Add User" quick action links here with ?action=add
            if (Request.QueryString["action"] == "add") OpenModal(null);
        }

        private void BindGrid()
        {
            var stats = _users.GetStats();
            litTotal.Text = stats["Total"].ToString("N0");
            litActive.Text = stats["Active"].ToString("N0");
            litInactive.Text = stats["Inactive"].ToString("N0");

            var all = _users.Search(txtSearch.Text, ddlRoleFilter.SelectedValue, ddlStatusFilter.SelectedValue);
            var page = PagedResult<AppUser>.Create(all, CurrentPage, PageSize);
            CurrentPage = page.PageIndex;

            rptUsers.DataSource = page.Items;
            rptUsers.DataBind();
            rptUsers.Visible = page.Items.Count > 0;
            pnlEmpty.Visible = page.Items.Count == 0;
            pager.Bind(page.PageIndex, page.PageSize, page.TotalCount, "users");
        }

        // ---------------- toolbar events ----------------
        protected void btnSearch_Click(object sender, EventArgs e) { CurrentPage = 0; BindGrid(); }
        protected void Filter_Changed(object sender, EventArgs e) { CurrentPage = 0; BindGrid(); }

        protected void btnReset_Click(object sender, EventArgs e)
        {
            txtSearch.Text = string.Empty;
            ddlRoleFilter.SelectedIndex = 0;
            ddlStatusFilter.SelectedIndex = 0;
            CurrentPage = 0;
            BindGrid();
        }

        protected void pager_PageChanged(object sender, PageChangedEventArgs e)
        {
            CurrentPage = e.PageIndex;
            BindGrid();
        }

        protected void btnExport_Click(object sender, EventArgs e)
        {
            var rows = _users.Search(txtSearch.Text, ddlRoleFilter.SelectedValue, ddlStatusFilter.SelectedValue)
                .Select(u => new[] { u.FullName, u.Email, u.Phone, u.Role, u.StatusText, u.CreatedDate.ToString("yyyy-MM-dd") });
            CsvExporter.Send(Response, "users-" + DateTime.Today.ToString("yyyyMMdd") + ".csv",
                new[] { "Name", "Email", "Phone", "Role", "Status", "Registered" }, rows);
        }

        // ---------------- row events ----------------
        protected void rptUsers_ItemCommand(object source, RepeaterCommandEventArgs e)
        {
            int id = Convert.ToInt32(e.CommandArgument);

            if (e.CommandName == "EditRow")
            {
                AppUser user = _users.GetById(id);
                if (user != null) OpenModal(user);
            }
            else if (e.CommandName == "DeleteRow")
            {
                if (id == AdminId)
                {
                    Flash("You cannot delete the account you are signed in with.", false);
                }
                else if (_users.Delete(id))
                {
                    Flash("User deleted.", true);
                }
                BindGrid();
            }
        }

        // ---------------- modal ----------------
        protected void btnAddUser_Click(object sender, EventArgs e) { OpenModal(null); }
        protected void btnCancel_Click(object sender, EventArgs e) { pnlModal.Visible = false; }

        private void OpenModal(AppUser user)
        {
            EditingId = user == null ? 0 : user.Id;
            litModalTitle.Text = user == null ? "Add User" : "Edit User";
            litPasswordLabel.Text = user == null ? "Password" : "New password (leave blank to keep the current one)";
            txtName.Text = user == null ? string.Empty : user.FullName;
            txtEmail.Text = user == null ? string.Empty : user.Email;
            txtPhone.Text = user == null ? string.Empty : user.Phone;
            ddlRole.SelectedValue = user == null ? UserRoles.User : user.Role;
            ddlStatus.SelectedValue = user == null || user.IsActive ? "Active" : "Inactive";
            txtPassword.Text = string.Empty;
            ShowError(lblModalError, null);
            pnlModal.Visible = true;
        }

        protected void btnSave_Click(object sender, EventArgs e)
        {
            string name = txtName.Text.Trim();
            string email = txtEmail.Text.Trim();
            string phone = txtPhone.Text.Trim();
            string password = txtPassword.Text;
            bool isNew = EditingId == 0;

            string error = null;
            if (name.Length < 2) error = "Please enter the user's full name.";
            else if (!EmailPattern.IsMatch(email)) error = "Please enter a valid e-mail address.";
            else if (phone.Length > 0 && !Regex.IsMatch(phone, @"^[0-9+\-\s]{8,20}$")) error = "Phone may only contain digits, spaces, + and -.";
            else if (isNew && password.Length < 6) error = "Password must be at least 6 characters.";
            else if (!isNew && password.Length > 0 && password.Length < 6) error = "New password must be at least 6 characters.";
            else if (_users.EmailExists(email, EditingId)) error = "Another user already uses this e-mail address.";

            if (error != null)
            {
                ShowError(lblModalError, error);
                return;
            }

            AppUser user = isNew ? new AppUser() : _users.GetById(EditingId);
            if (user == null) { pnlModal.Visible = false; return; }

            user.FullName = name;
            user.Email = email;
            user.Phone = phone;
            user.Role = ddlRole.SelectedValue;
            user.IsActive = ddlStatus.SelectedValue == "Active";

            if (isNew)
            {
                user.PasswordHash = PasswordHelper.Hash(password);
                _users.Insert(user);
                Flash("User added.", true);
            }
            else
            {
                _users.Update(user);
                if (password.Length > 0) _users.UpdatePassword(user.Id, PasswordHelper.Hash(password));
                Flash("User updated.", true);
            }

            pnlModal.Visible = false;
            BindGrid();
        }
    }
}
