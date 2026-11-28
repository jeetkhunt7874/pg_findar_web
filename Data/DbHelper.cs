using System;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.IO;
using System.Web.SessionState;

namespace pg_findar.Data
{
    public static class DbHelper
    {
        private static readonly object _connLock = new object();
        private static string _resolvedConnectionString;

        public static string ConnectionString
        {
            get
            {
                string localOverride = ConfigurationManager.AppSettings["PgFindarDB"];
                if (!string.IsNullOrWhiteSpace(localOverride))
                    return localOverride.Trim();

                if (!string.IsNullOrEmpty(_resolvedConnectionString))
                    return _resolvedConnectionString;

                lock (_connLock)
                {
                    if (!string.IsNullOrEmpty(_resolvedConnectionString))
                        return _resolvedConnectionString;

                    string webConfigStr = null;
                    if (ConfigurationManager.ConnectionStrings["PgFindarDB"] != null)
                        webConfigStr = ConfigurationManager.ConnectionStrings["PgFindarDB"].ConnectionString;

                    // 1. Try existing PG_Finder_DB on configured or standard local SQL instances
                    string[] candidates = BuildCandidateStrings(webConfigStr);
                    foreach (string candidate in candidates)
                    {
                        if (string.IsNullOrWhiteSpace(candidate)) continue;
                        if (CanConnect(candidate))
                        {
                            _resolvedConnectionString = candidate;
                            return _resolvedConnectionString;
                        }
                    }

                    // 2. If PG_Finder_DB does not exist yet on this laptop, auto-create it on an available SQL instance
                    string[] servers =
                    {
                        ExtractDataSource(webConfigStr),
                        @"(LocalDB)\MSSQLLocalDB",
                        @".\SQLEXPRESS",
                        "localhost",
                        @"(LocalDB)\v11.0"
                    };

                    foreach (string server in servers)
                    {
                        if (string.IsNullOrWhiteSpace(server)) continue;
                        string created = TryEnsureDatabaseOnServer(server);
                        if (!string.IsNullOrEmpty(created))
                        {
                            _resolvedConnectionString = created;
                            return _resolvedConnectionString;
                        }
                    }

                    return !string.IsNullOrWhiteSpace(webConfigStr)
                        ? webConfigStr
                        : @"Data Source=(LocalDB)\MSSQLLocalDB;Initial Catalog=PG_Finder_DB;Integrated Security=True;";
                }
            }
        }

        private static string[] BuildCandidateStrings(string webConfigStr)
        {
            string mdfConn = null;
            try
            {
                string dataDir = AppDomain.CurrentDomain.GetData("DataDirectory") as string;
                if (!string.IsNullOrEmpty(dataDir))
                {
                    string mdfPath = Path.Combine(dataDir, "PG_Finder_DB.mdf");
                    if (File.Exists(mdfPath))
                        mdfConn = @"Data Source=(LocalDB)\MSSQLLocalDB;AttachDbFilename=|DataDirectory|\PG_Finder_DB.mdf;Integrated Security=True;";
                }
            }
            catch { }

            return new string[]
            {
                webConfigStr,
                @"Data Source=(LocalDB)\MSSQLLocalDB;Initial Catalog=PG_Finder_DB;Integrated Security=True;",
                @"Data Source=.\SQLEXPRESS;Initial Catalog=PG_Finder_DB;Integrated Security=True;",
                @"Data Source=localhost;Initial Catalog=PG_Finder_DB;Integrated Security=True;",
                @"Data Source=(LocalDB)\v11.0;Initial Catalog=PG_Finder_DB;Integrated Security=True;",
                mdfConn
            };
        }

        private static string ExtractDataSource(string connStr)
        {
            if (string.IsNullOrWhiteSpace(connStr)) return null;
            try
            {
                SqlConnectionStringBuilder builder = new SqlConnectionStringBuilder(connStr);
                return builder.DataSource;
            }
            catch
            {
                return null;
            }
        }

        private static string TryEnsureDatabaseOnServer(string dataSource)
        {
            try
            {
                SqlConnectionStringBuilder masterBuilder = new SqlConnectionStringBuilder();
                masterBuilder.DataSource = dataSource;
                masterBuilder.InitialCatalog = "master";
                masterBuilder.IntegratedSecurity = true;
                masterBuilder.ConnectTimeout = 3;

                using (SqlConnection con = new SqlConnection(masterBuilder.ConnectionString))
                {
                    con.Open();
                    using (SqlCommand cmd = new SqlCommand("IF DB_ID('PG_Finder_DB') IS NULL CREATE DATABASE [PG_Finder_DB];", con))
                    {
                        cmd.ExecuteNonQuery();
                    }
                }

                SqlConnectionStringBuilder appBuilder = new SqlConnectionStringBuilder();
                appBuilder.DataSource = dataSource;
                appBuilder.InitialCatalog = "PG_Finder_DB";
                appBuilder.IntegratedSecurity = true;
                if (CanConnect(appBuilder.ConnectionString))
                    return appBuilder.ConnectionString;
            }
            catch { }
            return null;
        }

        private static bool CanConnect(string connStr)
        {
            try
            {
                SqlConnectionStringBuilder builder = new SqlConnectionStringBuilder(connStr);
                builder.ConnectTimeout = 2;
                using (SqlConnection con = new SqlConnection(builder.ConnectionString))
                {
                    con.Open();
                    return true;
                }
            }
            catch
            {
                return false;
            }
        }

        public static SqlConnection CreateConnection()
        {
            return new SqlConnection(ConnectionString);
        }

        public static SqlParameter Param(string name, object value)
        {
            return new SqlParameter(name, value ?? DBNull.Value);
        }

        public static DataTable GetDataTable(string sql, params SqlParameter[] parameters)
        {
            DataTable dt = new DataTable();
            using (SqlConnection con = CreateConnection())
            using (SqlCommand cmd = new SqlCommand(sql, con))
            {
                if (parameters != null && parameters.Length > 0) cmd.Parameters.AddRange(parameters);
                using (SqlDataAdapter da = new SqlDataAdapter(cmd))
                {
                    da.Fill(dt);
                }
            }
            return dt;
        }

        public static int Execute(string sql, params SqlParameter[] parameters)
        {
            using (SqlConnection con = CreateConnection())
            using (SqlCommand cmd = new SqlCommand(sql, con))
            {
                if (parameters != null && parameters.Length > 0) cmd.Parameters.AddRange(parameters);
                con.Open();
                return cmd.ExecuteNonQuery();
            }
        }

        public static object Scalar(string sql, params SqlParameter[] parameters)
        {
            using (SqlConnection con = CreateConnection())
            using (SqlCommand cmd = new SqlCommand(sql, con))
            {
                if (parameters != null && parameters.Length > 0) cmd.Parameters.AddRange(parameters);
                con.Open();
                return cmd.ExecuteScalar();
            }
        }

        public static int ScalarInt(string sql, params SqlParameter[] parameters)
        {
            object value = Scalar(sql, parameters);
            if (value == null || value == DBNull.Value) return 0;
            return Convert.ToInt32(value);
        }

        public static decimal ScalarDecimal(string sql, params SqlParameter[] parameters)
        {
            object value = Scalar(sql, parameters);
            if (value == null || value == DBNull.Value) return 0m;
            return Convert.ToDecimal(value);
        }

        public static double ScalarDouble(string sql, params SqlParameter[] parameters)
        {
            object value = Scalar(sql, parameters);
            if (value == null || value == DBNull.Value) return 0.0;
            return Convert.ToDouble(value);
        }

        public static string ScalarString(string sql, params SqlParameter[] parameters)
        {
            object value = Scalar(sql, parameters);
            if (value == null || value == DBNull.Value) return string.Empty;
            return value.ToString();
        }

        public static DataTable SlicePage(DataTable source, int pageIndex, int pageSize)
        {
            DataTable page = source.Clone();
            if (source.Rows.Count == 0 || pageSize <= 0) return page;

            int start = Math.Max(0, pageIndex) * pageSize;
            if (start >= source.Rows.Count) start = 0;
            int end = Math.Min(source.Rows.Count, start + pageSize);

            for (int i = start; i < end; i++)
                page.ImportRow(source.Rows[i]);

            return page;
        }

        public static int ResolveUserId(HttpSessionState session)
        {
            int userId = 0;
            if (session != null && session["UserID"] != null)
                int.TryParse(session["UserID"].ToString(), out userId);

            if (userId <= 0 && session != null && session["UserEmail"] != null)
            {
                try
                {
                    userId = ScalarInt("SELECT TOP 1 UserID FROM Users WHERE Email = @em",
                        Param("@em", session["UserEmail"].ToString()));
                }
                catch { }
            }

            if (userId <= 0)
            {
                try { userId = ScalarInt("SELECT TOP 1 UserID FROM Users ORDER BY UserID ASC"); }
                catch { }
            }

            if (userId <= 0) userId = 1;
            if (session != null) session["UserID"] = userId;
            return userId;
        }
    }
}
