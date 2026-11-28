using System;
using System.Data;
using System.Text;
using System.Web;
using System.Web.UI;
using System.Web.UI.WebControls;
using pg_findar.Data;
using pg_findar.Helpers;

namespace pg_findar.Pages
{
    public partial class SavedPGs : Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            DbInitializer.EnsureReady();
            if (Session["IsLoggedIn"] == null || !(bool)Session["IsLoggedIn"])
            {
                Response.Redirect("~/Pages/Login.aspx?ReturnUrl=" + HttpUtility.UrlEncode(Request.RawUrl));
                return;
            }
            if (!IsPostBack) LoadSavedPGs();
        }

        private void LoadSavedPGs()
        {
            int userId = DbHelper.ResolveUserId(Session);
            try
            {
                DataTable dt = DbHelper.GetDataTable(@"
                    SELECT
                        s.savaedId AS SavedId,
                        s.PgId,
                        ISNULL(p.Pgname, 'PG Accommodation') AS PGName,
                        ISNULL(NULLIF(LTRIM(RTRIM(p.Address)), ''), ISNULL(p.city, 'Rajkot')) AS DisplayLocation,
                        ISNULL(p.PropertyType, 'PG') AS PropertyType,
                        ISNULL(p.GenderAllowed, 'All') AS GenderAllowed,
                        ISNULL(p.monthlyrent, 0) AS MonthlyRent,
                        ISNULL(p.rating, 4.5) AS Rating,
                        ISNULL(p.foodinclued, 1) AS FoodIncluded,
                        s.SavedDate,
                        (SELECT TOP 1 img.ImageUrl FROM pgimages img WHERE img.PGId = s.PgId ORDER BY img.IsPrimary DESC, img.ImageId ASC) AS ImageUrl
                    FROM savedPGS s
                    INNER JOIN Pgs p ON p.PgId = s.PgId
                    WHERE s.userId = @userId
                    ORDER BY s.SavedDate DESC, s.savaedId DESC",
                    DbHelper.Param("@userId", userId));

                rptSavedPGs.DataSource = dt;
                rptSavedPGs.DataBind();
                rptSavedPGs.Visible = dt.Rows.Count > 0;
                pnlExplore.Visible = dt.Rows.Count > 0;
                lblNoFavorites.Visible = dt.Rows.Count == 0;

                // Match the explore card column span to the remaining slots in the grid row
                int rem3 = dt.Rows.Count % 3;
                int desktopSpan = rem3 == 0 ? 3 : (3 - rem3);
                int tabletSpan = (dt.Rows.Count % 2 == 0) ? 2 : 1;
                pnlExplore.CssClass = "fav-placeholder-card span-" + desktopSpan + " tablet-span-" + tabletSpan;
            }
            catch (Exception ex)
            {
                lblNoFavorites.Text = "<i class='bi bi-exclamation-circle' style='font-size:48px; display:block; margin-bottom:16px;'></i>Could not load favorites. Error: " + Server.HtmlEncode(ex.Message);
                lblNoFavorites.Visible = true;
                rptSavedPGs.Visible = false;
                pnlExplore.Visible = false;
            }
        }

        protected void rptSavedPGs_ItemCommand(object source, RepeaterCommandEventArgs e)
        {
            if (e.CommandName == "Remove")
            {
                int savedId;
                if (int.TryParse(Convert.ToString(e.CommandArgument), out savedId))
                    RemoveSavedPG(savedId);
            }
            else if (e.CommandName == "ViewDetails")
            {
                Response.Redirect("~/Pages/PGDetails.aspx?id=" + e.CommandArgument);
            }
            else if (e.CommandName == "BookNow")
            {
                Response.Redirect("~/Pages/Booking.aspx?id=" + e.CommandArgument);
            }
        }

        private void RemoveSavedPG(int savedId)
        {
            int userId = DbHelper.ResolveUserId(Session);
            try
            {
                int rows = DbHelper.Execute(
                    "DELETE FROM savedPGS WHERE savaedId = @savedId AND userId = @userId",
                    DbHelper.Param("@savedId", savedId),
                    DbHelper.Param("@userId", userId));

                if (rows > 0)
                    UiHelper.ShowToast(this, "Removed", "PG removed from your favorites.", "success");

                LoadSavedPGs();
            }
            catch (Exception ex)
            {
                UiHelper.ShowToast(this, "Error", "Could not remove PG: " + ex.Message, "error");
            }
        }

        public string GetAmenityTags(object propTypeObj, object genderObj, object food)
        {
            StringBuilder tags = new StringBuilder();
            string propType = propTypeObj != null && propTypeObj != DBNull.Value ? propTypeObj.ToString().Trim() : "PG";
            string gender = genderObj != null && genderObj != DBNull.Value ? genderObj.ToString().Trim() : "All";
            tags.Append("<span class='amenity-tag'>").Append(System.Web.HttpUtility.HtmlEncode(propType)).Append("</span> ");
            tags.Append("<span class='amenity-tag'>For ").Append(System.Web.HttpUtility.HtmlEncode(gender)).Append("</span> ");
            tags.Append("<span class='amenity-tag'>WiFi</span> ");
            if (IsOne(food)) tags.Append("<span class='amenity-tag'>Food</span> ");
            return tags.ToString();
        }

        private static bool IsOne(object val)
        {
            if (val == null || val == DBNull.Value) return false;
            if (val is bool) return (bool)val;
            bool b;
            if (bool.TryParse(val.ToString(), out b)) return b;
            int n;
            return int.TryParse(val.ToString(), out n) && n == 1;
        }

        public string GetPGImage(object pgNameObj) { return UiHelper.ResolvePGImage(this, pgNameObj); }
        public string GetPGImage(object pgNameObj, object imgUrlObj)
        {
            string explicitUrl = (imgUrlObj != null && imgUrlObj != DBNull.Value) ? imgUrlObj.ToString() : null;
            return UiHelper.ResolvePGImage(this, pgNameObj, explicitUrl);
        }
    }
}
