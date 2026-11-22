using System;
using System.Collections.Generic;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace pg_findar.Helpers
{
    /// <summary>
    /// Base class for Admin pages (UI-only mode).
    /// Centralises common UI properties without backend database or authentication dependencies.
    /// </summary>
    public abstract class AdminBasePage : Page
    {
        protected virtual void LoadData()
        {
            // Pure UI mode - static presentation
        }

        protected override void OnInit(EventArgs e)
        {
            base.OnInit(e);
        }

        protected override void OnLoad(EventArgs e)
        {
            base.OnLoad(e);
        }

        protected int AdminId
        {
            get { return 1; }
        }

        public string AdminName
        {
            get
            {
                if (Session != null && Session["UserName"] != null && !string.IsNullOrWhiteSpace(Session["UserName"].ToString()))
                    return Session["UserName"].ToString();
                return "Admin User";
            }
        }

        protected int CurrentPage
        {
            get { return ViewState["PageIndex"] is int ? (int)ViewState["PageIndex"] : 0; }
            set { ViewState["PageIndex"] = value; }
        }

        protected int EditingId
        {
            get { return ViewState["EditingId"] is int ? (int)ViewState["EditingId"] : 0; }
            set { ViewState["EditingId"] = value; }
        }

        protected void Flash(string message, bool success)
        {
        }

        protected static void FillList(DropDownList list, IEnumerable<string> values, string allLabel)
        {
            list.Items.Clear();
            if (allLabel != null) list.Items.Add(new ListItem(allLabel, string.Empty));
            foreach (string v in values) list.Items.Add(new ListItem(v, v));
        }

        protected static void ShowError(Label label, string message)
        {
            label.Text = message;
            label.Visible = !string.IsNullOrEmpty(message);
        }
    }
}
