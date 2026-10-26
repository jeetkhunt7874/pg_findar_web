using System;
using System.Data;
using System.Data.SqlClient;
using System.Web.UI;
using pg_findar.Models;

namespace pg_findar.Pages
{
    public partial class SavedPGs : System.Web.UI.Page
    {
        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
            {
                string deleteId = Request.QueryString["deleteId"];
                if (!string.IsNullOrEmpty(deleteId))
                {
                    DeleteSavedPG(deleteId);
                }
            }
        }

        public void DeleteSavedPG(string id)
        {
            try
            {
                SqlConnection con = new SqlConnection(DbHelper.ConnectionString);
                con.Open();
                string query = "DELETE FROM savedPGS WHERE savaedId = " + id;
                SqlCommand cmd = new SqlCommand(query, con);
                cmd.ExecuteNonQuery();
                Response.Write("<script>alert('Record Delete Successfully')</script>");
                con.Close();
                Response.Redirect("~/Pages/SavedPGs.aspx");
            }
            catch (Exception ex)
            {
                Response.Write("<script>alert('Error deleting: " + ex.Message.Replace("'", "") + "');</script>");
            }
        }
    }
}
