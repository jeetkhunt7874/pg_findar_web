using System;
using System.Globalization;
using System.Web.UI.WebControls;
using pg_findar.Controls;
using pg_findar.Entities;
using pg_findar.Helpers;
using pg_findar.Repositories;

namespace pg_findar.AdminPages
{
    public partial class AdminReviews : AdminBasePage
    {
        private const int PageSize = 3;
        private readonly ReviewRepository _reviews = new ReviewRepository();

        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack) LoadData();
        }

        protected override void LoadData()
        {
            BindList();
        }

        private void BindList()
        {
            var all = _reviews.GetAll();
            litTotal.Text = all.Count.ToString("N0");
            litAverage.Text = _reviews.AverageRating().ToString("0.0", CultureInfo.InvariantCulture);

            var page = PagedResult<PgReview>.Create(all, CurrentPage, PageSize);
            CurrentPage = page.PageIndex;

            rptReviews.DataSource = page.Items;
            rptReviews.DataBind();
            rptReviews.Visible = page.Items.Count > 0;
            pnlEmpty.Visible = page.Items.Count == 0;
            pager.Bind(page.PageIndex, page.PageSize, page.TotalCount, "reviews");
        }

        protected void pager_PageChanged(object sender, PageChangedEventArgs e)
        {
            CurrentPage = e.PageIndex;
            BindList();
        }

        protected void rptReviews_ItemCommand(object source, RepeaterCommandEventArgs e)
        {
            if (e.CommandName == "DeleteRow")
            {
                if (_reviews.Delete(Convert.ToInt32(e.CommandArgument))) Flash("Review removed.", true);
                BindList();
            }
        }
    }
}
