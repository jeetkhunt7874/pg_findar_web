using System;
using System.Collections.Generic;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace pg_findar.Controls
{
    public class PageChangedEventArgs : EventArgs
    {
        public int PageIndex { get; private set; }
        public PageChangedEventArgs(int pageIndex) { PageIndex = pageIndex; }
    }

    public class PagerItem
    {
        public string Text { get; set; }
        public int PageIndex { get; set; }
        public bool IsGap { get; set; }
        public bool Enabled { get; set; }
        public string CssClass { get; set; }
    }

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
            rptPages.DataSource = BuildPageItems(pageIndex, totalPages);
            rptPages.DataBind();
        }

        private static List<PagerItem> BuildPageItems(int current, int totalPages)
        {
            List<PagerItem> items = new List<PagerItem>();
            items.Add(new PagerItem
            {
                Text = "<i class=\"bi bi-chevron-left\"></i>",
                PageIndex = current - 1,
                Enabled = current > 0,
                CssClass = "pg-btn pg-arrow"
            });

            int previous = -1;
            for (int p = 0; p < totalPages; p++)
            {
                bool show = totalPages <= 5 || p == 0 || p == totalPages - 1 || (p >= current - 1 && p <= current + 1);
                if (!show) continue;

                if (previous >= 0 && p - previous > 1)
                    items.Add(new PagerItem { IsGap = true, Enabled = false, PageIndex = -1, Text = "", CssClass = "" });

                items.Add(new PagerItem
                {
                    Text = (p + 1).ToString(),
                    PageIndex = p,
                    Enabled = true,
                    CssClass = p == current ? "pg-btn current" : "pg-btn"
                });
                previous = p;
            }

            items.Add(new PagerItem
            {
                Text = "<i class=\"bi bi-chevron-right\"></i>",
                PageIndex = current + 1,
                Enabled = current < totalPages - 1,
                CssClass = "pg-btn pg-arrow"
            });
            return items;
        }

        protected void rptPages_ItemCommand(object source, RepeaterCommandEventArgs e)
        {
            int index;
            if (e.CommandName == "Go" && int.TryParse(Convert.ToString(e.CommandArgument), out index) && PageChanged != null)
                PageChanged(this, new PageChangedEventArgs(index));
        }
    }
}
