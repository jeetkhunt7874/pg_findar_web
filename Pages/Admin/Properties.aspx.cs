using System;
using System.IO;
using System.Linq;
using System.Web.UI.WebControls;
using pg_findar.Controls;
using pg_findar.Entities;
using pg_findar.Helpers;
using pg_findar.Repositories;

namespace pg_findar.AdminPages
{
    public partial class AdminProperties : AdminBasePage
    {
        private const int PageSize = 5;
        private readonly PropertyRepository _properties = new PropertyRepository();

        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack) LoadData();
        }

        protected override void LoadData()
        {
            FillList(ddlStatusFilter, PropertyStatus.All, "All statuses");
            FillList(ddlStatus, PropertyStatus.All, null);
            FillImageList();
            BindGrid();

            if (Request.QueryString["action"] == "add") OpenModal(null);
        }

        /// <summary>Lists the photos that already exist in /images so the admin can pick one.</summary>
        private void FillImageList()
        {
            ddlImage.Items.Clear();
            ddlImage.Items.Add(new ListItem("(no photo)", string.Empty));

            string folder = Server.MapPath("~/images");
            if (!Directory.Exists(folder)) return;

            var files = Directory.GetFiles(folder)
                .Select(f => Path.GetFileName(f))
                .Where(f => f.EndsWith(".png", StringComparison.OrdinalIgnoreCase) || f.EndsWith(".jpg", StringComparison.OrdinalIgnoreCase))
                .OrderBy(f => f);
            foreach (string file in files) ddlImage.Items.Add(new ListItem(file, "~/images/" + file));
        }

        private void BindGrid()
        {
            var counts = _properties.GetStatusCounts();
            litTotal.Text = counts.Values.Sum().ToString("N0");
            litActive.Text = counts[PropertyStatus.Active].ToString("N0");
            litOccupied.Text = counts[PropertyStatus.Occupied].ToString("N0");
            litMaintenance.Text = counts[PropertyStatus.UnderMaintenance].ToString("N0");

            var all = _properties.Search(txtSearch.Text, ddlStatusFilter.SelectedValue);
            var page = PagedResult<PgProperty>.Create(all, CurrentPage, PageSize);
            CurrentPage = page.PageIndex;

            rptProperties.DataSource = page.Items;
            rptProperties.DataBind();
            rptProperties.Visible = page.Items.Count > 0;
            pnlEmpty.Visible = page.Items.Count == 0;
            pager.Bind(page.PageIndex, page.PageSize, page.TotalCount, "properties");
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

        protected void btnExport_Click(object sender, EventArgs e)
        {
            var rows = _properties.Search(txtSearch.Text, ddlStatusFilter.SelectedValue)
                .Select(p => new[] { p.Code, p.Name, p.Location, p.Rent.ToString("0.00"), p.Rooms.ToString(), p.Status });
            CsvExporter.Send(Response, "properties-" + DateTime.Today.ToString("yyyyMMdd") + ".csv",
                new[] { "ID", "Name", "Location", "Rent", "Rooms", "Status" }, rows);
        }

        protected void rptProperties_ItemCommand(object source, RepeaterCommandEventArgs e)
        {
            int id = Convert.ToInt32(e.CommandArgument);
            if (e.CommandName == "EditRow")
            {
                PgProperty p = _properties.GetById(id);
                if (p != null) OpenModal(p);
            }
            else if (e.CommandName == "DeleteRow")
            {
                if (_properties.Delete(id)) Flash("Property deleted.", true);
                BindGrid();
            }
        }

        protected void btnAdd_Click(object sender, EventArgs e) { OpenModal(null); }
        protected void btnCancel_Click(object sender, EventArgs e) { pnlModal.Visible = false; }

        private void OpenModal(PgProperty p)
        {
            EditingId = p == null ? 0 : p.Id;
            litModalTitle.Text = p == null ? "Add Property" : "Edit Property";
            txtName.Text = p == null ? string.Empty : p.Name;
            txtLocation.Text = p == null ? "Rajkot, Gujarat" : p.Location;
            txtRent.Text = p == null ? string.Empty : p.Rent.ToString("0");
            txtRooms.Text = p == null ? string.Empty : p.Rooms.ToString();
            ddlStatus.SelectedValue = p == null ? PropertyStatus.Active : p.Status;
            ddlImage.ClearSelection();
            ListItem img = p == null ? null : ddlImage.Items.FindByValue(p.ImageUrl ?? string.Empty);
            if (img != null) img.Selected = true;
            ShowError(lblModalError, null);
            pnlModal.Visible = true;
        }

        protected void btnSave_Click(object sender, EventArgs e)
        {
            decimal rent;
            int rooms;
            string name = txtName.Text.Trim();
            string location = txtLocation.Text.Trim();

            string error = null;
            if (name.Length < 2) error = "Please enter the property name.";
            else if (location.Length < 2) error = "Please enter the location.";
            else if (!decimal.TryParse(txtRent.Text, out rent) || rent <= 0) error = "Rent must be a number greater than zero.";
            else if (!int.TryParse(txtRooms.Text, out rooms) || rooms < 1) error = "Rooms must be a whole number of at least 1.";

            if (error != null)
            {
                ShowError(lblModalError, error);
                return;
            }

            decimal.TryParse(txtRent.Text, out rent);
            int.TryParse(txtRooms.Text, out rooms);

            PgProperty p = EditingId == 0 ? new PgProperty() : _properties.GetById(EditingId);
            if (p == null) { pnlModal.Visible = false; return; }

            p.Name = name;
            p.Location = location;
            p.Rent = rent;
            p.Rooms = rooms;
            p.Status = ddlStatus.SelectedValue;
            p.ImageUrl = string.IsNullOrEmpty(ddlImage.SelectedValue) ? null : ddlImage.SelectedValue;

            if (EditingId == 0) { _properties.Insert(p); Flash("Property added.", true); }
            else { _properties.Update(p); Flash("Property updated.", true); }

            pnlModal.Visible = false;
            BindGrid();
        }
    }
}
