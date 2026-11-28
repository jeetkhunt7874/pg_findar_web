using System;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;

namespace pg_findar.Helpers
{
    public class AdminBasePage : Page
    {
        protected override void OnLoad(EventArgs e)
        {
            bool isLoggedIn = Session != null && Session["IsLoggedIn"] is bool && (bool)Session["IsLoggedIn"];
            bool isAdmin = Session != null && (
                (Session[AdminSession.KeyIsAdmin] is bool && (bool)Session[AdminSession.KeyIsAdmin]) ||
                string.Equals(Session["UserRole"] as string, "Admin", StringComparison.OrdinalIgnoreCase));

            if (!isLoggedIn || !isAdmin)
            {
                string returnUrl = Request != null ? HttpUtility.UrlEncode(Request.RawUrl) : string.Empty;
                Response.Redirect("~/Pages/Login.aspx?ReturnUrl=" + returnUrl);
                return;
            }

            base.OnLoad(e);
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

        protected static void FillList(DropDownList list, string[] values, string allLabel)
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
