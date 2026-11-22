using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;

namespace pg_findar.Data
{
    /// <summary>
    /// Thin ADO.NET wrapper for PG_Finder_DB. Every query is parameterised (no string concatenation of user input)
    /// and every connection is disposed through a using-block.
    /// </summary>
    public static class DbHelper
    {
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

        public static SqlConnection CreateConnection()
        {
            return new SqlConnection(ConnectionString);
        }

        public static SqlParameter Param(string name, object value)
        {
            return new SqlParameter(name, value ?? DBNull.Value);
        }

        /// <summary>Runs a SELECT and maps every row to T using the supplied mapper.</summary>
        public static List<T> Query<T>(string sql, Func<IDataRecord, T> map, params SqlParameter[] parameters)
        {
            var list = new List<T>();
            using (SqlConnection con = CreateConnection())
            using (SqlCommand cmd = new SqlCommand(sql, con))
            {
                if (parameters != null) cmd.Parameters.AddRange(parameters);
                con.Open();
                using (SqlDataReader rdr = cmd.ExecuteReader())
                {
                    while (rdr.Read()) list.Add(map(rdr));
                }
            }
            return list;
        }

        public static int Execute(string sql, params SqlParameter[] parameters)
        {
            using (SqlConnection con = CreateConnection())
            using (SqlCommand cmd = new SqlCommand(sql, con))
            {
                if (parameters != null) cmd.Parameters.AddRange(parameters);
                con.Open();
                return cmd.ExecuteNonQuery();
            }
        }

        public static object Scalar(string sql, params SqlParameter[] parameters)
        {
            using (SqlConnection con = CreateConnection())
            using (SqlCommand cmd = new SqlCommand(sql, con))
            {
                if (parameters != null) cmd.Parameters.AddRange(parameters);
                con.Open();
                return cmd.ExecuteScalar();
            }
        }

        public static T Scalar<T>(string sql, params SqlParameter[] parameters)
        {
            object value = Scalar(sql, parameters);
            if (value == null || value == DBNull.Value) return default(T);
            return (T)Convert.ChangeType(value, typeof(T));
        }

        // ---- Safe column readers used by the repositories' Map() methods ----
        private static int GetIndexSafe(IDataRecord r, string column)
        {
            for (int i = 0; i < r.FieldCount; i++)
            {
                if (string.Equals(r.GetName(i), column, StringComparison.OrdinalIgnoreCase))
                    return i;
            }
            return -1;
        }

        public static string Str(IDataRecord r, string column)
        {
            int i = GetIndexSafe(r, column);
            if (i < 0 || r.IsDBNull(i)) return null;
            return r.GetValue(i).ToString();
        }

        public static int Int(IDataRecord r, string column)
        {
            int i = GetIndexSafe(r, column);
            if (i < 0 || r.IsDBNull(i)) return 0;
            return Convert.ToInt32(r.GetValue(i));
        }

        public static decimal Dec(IDataRecord r, string column)
        {
            int i = GetIndexSafe(r, column);
            if (i < 0 || r.IsDBNull(i)) return 0m;
            return Convert.ToDecimal(r.GetValue(i));
        }

        public static bool Bool(IDataRecord r, string column)
        {
            int i = GetIndexSafe(r, column);
            if (i < 0 || r.IsDBNull(i)) return false;
            return Convert.ToBoolean(r.GetValue(i));
        }

        public static DateTime Date(IDataRecord r, string column)
        {
            int i = GetIndexSafe(r, column);
            if (i < 0 || r.IsDBNull(i)) return DateTime.MinValue;
            return Convert.ToDateTime(r.GetValue(i));
        }
    }
}
