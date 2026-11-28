using System;
using System.Web.UI;
using System.Web.UI.WebControls;
using pg_findar.Data;

namespace pg_findar.Pages
{
    public partial class About : Page
    {
        protected Literal litVerifiedPGs;
        protected Literal litHappyResidents;
        protected Literal litCitiesCovered;

        protected void Page_Load(object sender, EventArgs e)
        {
            DbInitializer.EnsureReady();
            if (IsPostBack) return;

            try
            {
                int pgCount = DbHelper.ScalarInt("SELECT COUNT(*) FROM pgs WHERE ISNULL(IsActive, 1) = 1");
                int residentCount = DbHelper.ScalarInt("SELECT COUNT(*) FROM Users WHERE LOWER(ISNULL(userRole, 'user')) <> 'admin'");
                int cityCount = DbHelper.ScalarInt("SELECT COUNT(DISTINCT LTRIM(RTRIM(City))) FROM pgs WHERE ISNULL(IsActive, 1) = 1 AND City IS NOT NULL AND LTRIM(RTRIM(City)) <> ''");

                litVerifiedPGs.Text = pgCount + "+";
                litHappyResidents.Text = Math.Max(residentCount, 1) + "+";
                litCitiesCovered.Text = Math.Max(cityCount, 1) + "+";
            }
            catch
            {
                litVerifiedPGs.Text = "8+";
                litHappyResidents.Text = "1+";
                litCitiesCovered.Text = "4+";
            }
        }
    }
}
