using System;
using System.Collections.Generic;
using System.Web.UI;
using System.Web.UI.WebControls;
using pg_findar.Data;

namespace pg_findar.Helpers
{
    /// <summary>
    /// Abstract base class for every admin page (Inheritance + Abstraction).
    /// It centralises the things all admin pages share:
    ///   - the admin-only guard (Session)
    ///   - lazy database creation
    ///   - the current page number of the grid (ViewState)
    ///   - flash messages shown by the master page (Session)
    ///   - a page-view counter (Application state)
    /// </summary>
    public abstract class AdminBasePage : Page
    {
        /// <summary>Each page says how it fills its controls; called on first load only.</summary>
        protected abstract void LoadData();

        protected override void OnInit(EventArgs e)
        {
            if (!AdminSession.IsSignedIn(Session))
            {
                Response.Redirect("~/Pages/Login.aspx", true);
                return;
            }
            DbInitializer.EnsureReady();
            base.OnInit(e);
        }

        protected override void OnLoad(EventArgs e)
        {
            if (!IsPostBack)
            {
                // Application state is shared by all users, so it must be locked while it is changed.
                Application.Lock();
                int views = Application["AdminPageViews"] is int ? (int)Application["AdminPageViews"] : 0;
                Application["AdminPageViews"] = views + 1;
                Application.UnLock();
            }
            base.OnLoad(e);
        }

        protected int AdminId
        {
            get { return Session[AdminSession.KeyId] is int ? (int)Session[AdminSession.KeyId] : 0; }
        }

        public string AdminName
        {
            get { return Session[AdminSession.KeyName] as string ?? "Admin"; }
        }

        /// <summary>Zero-based page index of the grid; survives postbacks through ViewState.</summary>
        protected int CurrentPage
        {
            get { return ViewState["PageIndex"] is int ? (int)ViewState["PageIndex"] : 0; }
            set { ViewState["PageIndex"] = value; }
        }

        /// <summary>Id of the row being edited in the modal (0 = adding a new row).</summary>
        protected int EditingId
        {
            get { return ViewState["EditingId"] is int ? (int)ViewState["EditingId"] : 0; }
            set { ViewState["EditingId"] = value; }
        }

        protected void Flash(string message, bool success)
        {
            Session[AdminSession.KeyFlash] = message;
            Session[AdminSession.KeyFlashOk] = success;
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
