namespace pg_findar.MasterPages
{
    public partial class Site
    {
        protected global::System.Web.UI.HtmlControls.HtmlForm form1;
        protected global::System.Web.UI.WebControls.ContentPlaceHolder HeadContent;
        protected global::System.Web.UI.WebControls.ContentPlaceHolder MainContent;
        protected global::System.Web.UI.WebControls.PlaceHolder phAnonymous;
        protected global::System.Web.UI.WebControls.PlaceHolder phLoggedIn;

        // Navbar profile picture — dynamically set from Session["UserPic"]
        protected global::System.Web.UI.WebControls.Image imgNavAvatar;
    }
}
