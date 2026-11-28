using System;
using System.Data.SqlClient;

namespace pg_findar.Data
{
    /// <summary>
    /// Database initialization helper for PG_Finder_DB.
    /// Ensures required schema additions (isActive, ContactMessages) and default admin exist.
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
                        IF OBJECT_ID(N'Users', N'U') IS NOT NULL
                           AND NOT EXISTS (
                               SELECT 1 FROM sys.columns
                               WHERE Name = N'isActive' AND Object_ID = Object_ID(N'Users')
                           )
                        BEGIN
                            ALTER TABLE Users ADD isActive BIT NOT NULL CONSTRAINT DF_Users_isActive DEFAULT 1;
                        END";
                    using (SqlCommand cmdCol = new SqlCommand(addColSql, con))
                    {
                        cmdCol.ExecuteNonQuery();
                    }

                    // 2. Ensure ContactMessages table exists for Contact Us submissions
                    string contactTableSql = @"
                        IF OBJECT_ID(N'dbo.ContactMessages', N'U') IS NULL
                        BEGIN
                            CREATE TABLE dbo.ContactMessages (
                                MessageId INT PRIMARY KEY IDENTITY(1,1),
                                FullName  VARCHAR(100) NOT NULL,
                                Email     VARCHAR(100) NOT NULL,
                                Phone     VARCHAR(20) NULL,
                                Subject   VARCHAR(150) NOT NULL,
                                Message   NVARCHAR(MAX) NOT NULL,
                                CreatedAt DATETIME NOT NULL DEFAULT GETDATE()
                            );
                        END";
                    using (SqlCommand cmdContact = new SqlCommand(contactTableSql, con))
                    {
                        cmdContact.ExecuteNonQuery();
                    }

                    // 3. Ensure at least one default Admin user exists if Users table has no admin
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
