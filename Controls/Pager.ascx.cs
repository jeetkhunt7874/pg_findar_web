using System;
using System.Web.UI;
using System.Web.UI.WebControls;
using pg_findar.Helpers;

namespace pg_findar.Controls
{
    public class PageChangedEventArgs : EventArgs
    {
        public int PageIndex { get; private set; }
        public PageChangedEventArgs(int pageIndex) { PageIndex = pageIndex; }
    }

    /// <summary>Reusable "Showing 1 to 5 of 17 users  ‹ 1 2 3 … ›" bar used on every admin grid.</summary>
    public partial class Pager : UserControl
    {
        public event EventHandler<PageChangedEventArgs> PageChanged;

        public void Bind(int pageIndex, int pageSize, int totalCount, string noun)
        {
            int totalPages = Math.Max(1, (int)Math.Ceiling(totalCount / (double)pageSize));
            if (totalCount == 0)
            {
                litSummary.Text = "No " + noun + " found";
                rptPages.Visible = false;
                return;
            }

            int first = pageIndex * pageSize + 1;
            int last = Math.Min(totalCount, first + pageSize - 1);
            litSummary.Text = "Showing " + first + " to " + last + " of " + totalCount.ToString("N0") + " " + noun;

            rptPages.Visible = true;
            rptPages.DataSource = PagerHelper.BuildItems(pageIndex, totalPages);
            rptPages.DataBind();
        }

        protected void rptPages_ItemCommand(object source, RepeaterCommandEventArgs e)
        {
            int index;
            if (e.CommandName == "Go" && int.TryParse(Convert.ToString(e.CommandArgument), out index) && PageChanged != null)
            {
                PageChanged(this, new PageChangedEventArgs(index));
            }
        }
    }
}
