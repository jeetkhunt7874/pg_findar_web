using System;
using System.Data;
using System.Data.SqlClient;
using System.Web.UI;
using pg_findar.Models;

namespace pg_findar.Pages
{
    public partial class PGs : System.Web.UI.Page
    {
        public DataTable PGsTable = new DataTable();

        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                string searchLocation = Request.QueryString["location"];
                if (!string.IsNullOrEmpty(searchLocation))
                {
                    var item = ddlFilterLocation.Items.FindByValue(searchLocation);
                    if (item != null)
                    {
                        ddlFilterLocation.ClearSelection();
                        item.Selected = true;
                    }
                }

                LoadPGs();
            }
        }

        private void LoadPGs()
        {
            try
            {
                SqlConnection con = new SqlConnection(DbHelper.ConnectionString);
                con.Open();
                string query = "SELECT PgId, Pgname, city, address, genderallowed, monthlyrent, rating FROM Pgs WHERE isactive = 1";
                SqlCommand cmd = new SqlCommand(query, con);
                SqlDataAdapter sda = new SqlDataAdapter(cmd);
                sda.Fill(PGsTable);
                con.Close();
            }
            catch (Exception ex)
            {
                Response.Write("<script>console.log('Database error: " + ex.Message.Replace("'", "") + "');</script>");
            }
        }
    }
}
