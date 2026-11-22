using System;
using System.Collections.Generic;
using System.IO;
using System.Web;
using pg_findar.Data;
using pg_findar.Repositories;

namespace pg_findar
{
    public partial class Default : System.Web.UI.Page
    {
        private readonly PropertyRepository _properties = new PropertyRepository();

        public class PopularPGItem
        {
            public int Id { get; set; }
            public string Name { get; set; }
            public string Location { get; set; }
            public decimal Rent { get; set; }
            public string Rating { get; set; }
            public string ImageUrl { get; set; }
            public bool HasImage { get; set; }
        }

        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                LoadPopularPGs();
            }
        }

        private void LoadPopularPGs()
        {
            try
            {
                var list = new List<PopularPGItem>();
                string connStr = System.Configuration.ConfigurationManager.ConnectionStrings["PgFindarDB"].ConnectionString;

                using (System.Data.SqlClient.SqlConnection con = new System.Data.SqlClient.SqlConnection(connStr))
                {
                    con.Open();
                    string sql = @"
                        SELECT TOP 6
                            PGId,
                            PGName,
                            ISNULL(City, 'Rajkot') AS City,
                            ISNULL(Address, '') AS Address,
                            MonthlyRent,
                            ISNULL(Rating, 4.5) AS Rating,
                            IsActive
                        FROM pgs
                        WHERE IsActive = 1
                        ORDER BY Rating DESC, PGId ASC";

                    using (System.Data.SqlClient.SqlCommand cmd = new System.Data.SqlClient.SqlCommand(sql, con))
                    {
                        using (System.Data.SqlClient.SqlDataReader rdr = cmd.ExecuteReader())
                        {
                            while (rdr.Read())
                            {
                                int id = Convert.ToInt32(rdr["PGId"]);
                                string name = rdr["PGName"] != DBNull.Value ? rdr["PGName"].ToString() : "PG Accommodation";
                                string city = rdr["City"] != DBNull.Value ? rdr["City"].ToString() : "Rajkot";
                                string addr = rdr["Address"] != DBNull.Value ? rdr["Address"].ToString() : "";
                                string fullLocation = string.IsNullOrEmpty(city) ? addr : (city + (string.IsNullOrEmpty(addr) ? "" : ", " + addr));
                                decimal rent = rdr["MonthlyRent"] != DBNull.Value ? Convert.ToDecimal(rdr["MonthlyRent"]) : 0m;
                                decimal rating = rdr["Rating"] != DBNull.Value ? Convert.ToDecimal(rdr["Rating"]) : 4.5m;

                                string img = "~/images/Green Nest PG.png";
                                string png = "~/images/" + name + ".png";
                                string jpg = "~/images/" + name + ".jpg";
                                if (File.Exists(Server.MapPath(png))) img = png;
                                else if (File.Exists(Server.MapPath(jpg))) img = jpg;

                                list.Add(new PopularPGItem
                                {
                                    Id = id,
                                    Name = name,
                                    Location = fullLocation,
                                    Rent = rent,
                                    Rating = rating.ToString("0.0"),
                                    ImageUrl = img,
                                    HasImage = true
                                });
                            }
                        }
                    }
                }

                rptPopularPGs.DataSource = list;
                rptPopularPGs.DataBind();
            }
            catch { }
        }

        protected void btnSearch_Click(object sender, EventArgs e)
        {
            string location = ddlLocation.SelectedValue;
            string date = ddlMoveInDate.SelectedValue;
            string gender = ddlGender.SelectedValue;

            string targetUrl = string.Format("~/Pages/PGs.aspx?location={0}&date={1}&gender={2}",
                HttpUtility.UrlEncode(location),
                HttpUtility.UrlEncode(date),
                HttpUtility.UrlEncode(gender));

            Response.Redirect(targetUrl);
        }
    }
}
