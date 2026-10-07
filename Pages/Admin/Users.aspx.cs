using System;
using System.Web.UI.WebControls;

namespace pg_findar.AdminPages
{
    public partial class AdminUsers : Helpers.AdminBasePage
    {
        protected bool FiltersOpen
        {
            get { return false; }
        }

        protected void Page_Load(object sender, EventArgs e)
        {
        }

        protected void btnAddUser_Click(object sender, EventArgs e)
        {
        }

        protected void btnSearch_Click(object sender, EventArgs e)
        {
        }

        protected void btnExport_Click(object sender, EventArgs e)
        {
        }

        protected void Filter_Changed(object sender, EventArgs e)
        {
        }

        protected void btnReset_Click(object sender, EventArgs e)
        {
        }

        protected void pager_PageChanged(object sender, Controls.PageChangedEventArgs e)
        {
        }

        protected void rptUsers_ItemCommand(object source, RepeaterCommandEventArgs e)
        {
        }

        protected void btnCancel_Click(object sender, EventArgs e)
        {
            pnlModal.Visible = false;
        }

        protected void btnSave_Click(object sender, EventArgs e)
        {
            pnlModal.Visible = false;
        }
    }
}
