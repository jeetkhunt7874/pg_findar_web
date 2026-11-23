using System;
using System.Configuration;
using System.Data.SqlClient;

namespace pg_findar.Models
{
    public static class DbHelper
    {
        // Centralized connection string matching SQL Server LocalDB database
        public static string ConnectionString
        {
            get
            {
                if (ConfigurationManager.ConnectionStrings["PgFindarDB"] != null &&
                    !string.IsNullOrWhiteSpace(ConfigurationManager.ConnectionStrings["PgFindarDB"].ConnectionString))
                {
                    return ConfigurationManager.ConnectionStrings["PgFindarDB"].ConnectionString;
                }
                return @"Data Source=(LocalDB)\MSSQLLocalDB;Initial Catalog=PG_Finder_DB;Integrated Security=True";
            }
        }

        public static SqlConnection GetConnection()
        {
            return new SqlConnection(ConnectionString);
        }
    }
}
