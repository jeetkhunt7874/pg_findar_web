using System;
using System.Collections.Generic;
using System.Linq;

namespace pg_findar.Helpers
{
    /// <summary>Generic container for one page of a larger list (used by every admin grid).</summary>
    public class PagedResult<T>
    {
        public List<T> Items { get; private set; }
        public int TotalCount { get; private set; }
        public int PageIndex { get; private set; }
        public int PageSize { get; private set; }

        public int TotalPages
        {
            get { return Math.Max(1, (int)Math.Ceiling(TotalCount / (double)PageSize)); }
        }

        public static PagedResult<T> Create(IList<T> source, int pageIndex, int pageSize)
        {
            var result = new PagedResult<T>();
            result.PageSize = pageSize < 1 ? 10 : pageSize;
            result.TotalCount = source.Count;
            // Clamp so deleting the last row of the last page does not leave us on an empty page.
            result.PageIndex = Math.Max(0, Math.Min(pageIndex, result.TotalPages - 1));
            result.Items = source.Skip(result.PageIndex * result.PageSize).Take(result.PageSize).ToList();
            return result;
        }
    }

    public class PagerItem
    {
        public string Text { get; set; }
        public int PageIndex { get; set; }
        public bool IsGap { get; set; }
        public bool Enabled { get; set; }
        public string CssClass { get; set; }
    }

    public static class PagerHelper
    {
        /// <summary>Builds "‹ 1 2 3 … 26 ›" style items for the pager control.</summary>
        public static List<PagerItem> BuildItems(int current, int totalPages)
        {
            var items = new List<PagerItem>();
            items.Add(new PagerItem
            {
                Text = "<i class=\"bi bi-chevron-left\"></i>",
                PageIndex = current - 1,
                Enabled = current > 0,
                CssClass = "pg-btn pg-arrow"
            });

            var pages = new SortedSet<int> { 0, current - 1, current, current + 1, totalPages - 1 };
            if (totalPages <= 5)
            {
                pages.Clear();
                for (int i = 0; i < totalPages; i++) pages.Add(i);
            }

            int previous = -1;
            foreach (int p in pages.Where(x => x >= 0 && x < totalPages))
            {
                if (previous >= 0 && p - previous > 1)
                {
                    items.Add(new PagerItem { IsGap = true, Enabled = false, PageIndex = -1, Text = "", CssClass = "" });
                }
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
    }
}
