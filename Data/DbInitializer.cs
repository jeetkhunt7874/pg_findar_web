using System;
using System.Data.SqlClient;

namespace pg_findar.Data
{
    /// <summary>
    /// Database initialization helper for PG_Finder_DB.
    /// The relational database schema is managed via database_schema.sql.
    /// </summary>
    public static class DbInitializer
    {
        private static bool _ready;

        public static void EnsureReady()
        {
            if (_ready) return;

            try
            {
                using (SqlConnection con = new SqlConnection(DbHelper.ConnectionString))
                {
                    con.Open();

                    // 1. Ensure isActive column exists in Users table
                    string addColSql = @"
                        IF NOT EXISTS (
                            SELECT 1 FROM sys.columns 
                            WHERE Name = N'isActive' 
                            AND Object_ID = Object_ID(N'Users')
                        )
                        BEGIN
                            ALTER TABLE Users ADD isActive BIT NOT NULL CONSTRAINT DF_Users_isActive DEFAULT 1;
                        END";
                    using (SqlCommand cmdCol = new SqlCommand(addColSql, con))
                    {
                        cmdCol.ExecuteNonQuery();
                    }

                    // 2. Ensure at least one default Admin user exists if Users table has no admin
                    string checkAdminSql = "SELECT COUNT(*) FROM Users WHERE userRole = 'Admin'";
                    using (SqlCommand cmd = new SqlCommand(checkAdminSql, con))
                    {
                        int count = Convert.ToInt32(cmd.ExecuteScalar());
                        if (count == 0)
                        {
                            string insertAdminSql = @"
                                IF NOT EXISTS (SELECT 1 FROM Users WHERE Email = 'admin@pgfinder.com')
                                BEGIN
                                    INSERT INTO Users (Username, Email, phone, password, gender, userRole, createdAt)
                                    VALUES ('Admin User', 'admin@pgfinder.com', '+91 91234 56789', 'Admin@123', 'Male', 'Admin', GETDATE());
                                END";
                            using (SqlCommand cmdInsert = new SqlCommand(insertAdminSql, con))
                            {
                                cmdInsert.ExecuteNonQuery();
                            }
                        }
                    }
                }
            }
            catch
            {
                // Database connection or table already ready
            }

            _ready = true;
        }
    }
}
