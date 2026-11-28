using System;
using System.Data.SqlClient;

namespace pg_findar.Data
{
    public static class DbInitializer
    {
        private static readonly object _initLock = new object();
        private static bool _ready;

        public static void EnsureReady()
        {
            if (_ready) return;

            lock (_initLock)
            {
                if (_ready) return;

                try
                {
                    using (SqlConnection con = new SqlConnection(DbHelper.ConnectionString))
                    {
                        con.Open();

                        // 1. Create missing core tables safely
                        RunSql(con, @"
                            IF OBJECT_ID(N'dbo.Users', N'U') IS NULL
                            BEGIN
                                CREATE TABLE dbo.Users (
                                    UserID INT PRIMARY KEY IDENTITY(1,1),
                                    Username VARCHAR(100) NOT NULL,
                                    Email VARCHAR(100) NOT NULL UNIQUE,
                                    phone VARCHAR(20) NULL,
                                    address VARCHAR(255) NULL,
                                    password VARCHAR(255) NOT NULL,
                                    gender VARCHAR(20) NULL,
                                    profilePic VARCHAR(255) NULL,
                                    userRole VARCHAR(50) DEFAULT 'User',
                                    isActive BIT NOT NULL DEFAULT 1,
                                    createdAt DATETIME DEFAULT GETDATE()
                                );
                            END

                            IF COL_LENGTH('dbo.Users', 'isActive') IS NULL
                                ALTER TABLE dbo.Users ADD isActive BIT NOT NULL CONSTRAINT DF_Users_isActive DEFAULT 1;

                            IF COL_LENGTH('dbo.Users', 'address') IS NULL
                                ALTER TABLE dbo.Users ADD address VARCHAR(255) NULL;

                            IF OBJECT_ID(N'dbo.pgs', N'U') IS NULL
                            BEGIN
                                CREATE TABLE dbo.pgs (
                                    PGId INT PRIMARY KEY IDENTITY(1,1),
                                    PGName VARCHAR(150) NOT NULL,
                                    City VARCHAR(100) NOT NULL DEFAULT 'Rajkot',
                                    Address VARCHAR(255) NOT NULL,
                                    GenderAllowed VARCHAR(20) NOT NULL DEFAULT 'Boys',
                                    PropertyType VARCHAR(50) NOT NULL DEFAULT 'PG',
                                    TotalRooms INT NOT NULL DEFAULT 1,
                                    MonthlyRent DECIMAL(10,2) NOT NULL,
                                    SecurityDeposit DECIMAL(10,2) DEFAULT 0.00,
                                    FoodIncluded BIT DEFAULT 1,
                                    foodinclued AS FoodIncluded,
                                    ContactPhone VARCHAR(20) NOT NULL,
                                    Description NVARCHAR(MAX) NULL,
                                    Rating DECIMAL(2,1) DEFAULT 4.5,
                                    IsActive BIT DEFAULT 1
                                );
                            END

                            IF COL_LENGTH('dbo.pgs', 'PropertyType') IS NULL
                                ALTER TABLE dbo.pgs ADD PropertyType VARCHAR(50) NOT NULL CONSTRAINT DF_pgs_PropertyType DEFAULT 'PG';

                            IF COL_LENGTH('dbo.pgs', 'TotalRooms') IS NULL
                                ALTER TABLE dbo.pgs ADD TotalRooms INT NOT NULL CONSTRAINT DF_pgs_TotalRooms DEFAULT 1;

                            IF COL_LENGTH('dbo.pgs', 'foodinclued') IS NULL AND COL_LENGTH('dbo.pgs', 'FoodIncluded') IS NOT NULL
                                ALTER TABLE dbo.pgs ADD foodinclued AS FoodIncluded;

                            IF OBJECT_ID(N'dbo.SavedPGs', N'U') IS NULL
                            BEGIN
                                CREATE TABLE dbo.SavedPGs (
                                    SavedId INT PRIMARY KEY IDENTITY(1,1),
                                    savaedId AS SavedId,
                                    UserId INT NOT NULL,
                                    PGId INT NOT NULL,
                                    SavedDate DATETIME DEFAULT GETDATE()
                                );
                            END

                            IF COL_LENGTH('dbo.SavedPGs', 'savaedId') IS NULL AND COL_LENGTH('dbo.SavedPGs', 'SavedId') IS NOT NULL
                                ALTER TABLE dbo.SavedPGs ADD savaedId AS SavedId;

                            IF OBJECT_ID(N'dbo.rooms', N'U') IS NULL
                            BEGIN
                                CREATE TABLE dbo.rooms (
                                    RoomId INT PRIMARY KEY IDENTITY(1,1),
                                    PGId INT NOT NULL,
                                    RoomType VARCHAR(50) NOT NULL,
                                    MonthlyRent DECIMAL(10,2) NOT NULL,
                                    AvailableBeds INT DEFAULT 1,
                                    IsAvailable BIT DEFAULT 1
                                );
                            END

                            IF OBJECT_ID(N'dbo.pgimages', N'U') IS NULL
                            BEGIN
                                CREATE TABLE dbo.pgimages (
                                    ImageId INT PRIMARY KEY IDENTITY(1,1),
                                    PGId INT NOT NULL,
                                    ImageUrl VARCHAR(255) NOT NULL,
                                    Caption VARCHAR(100) NULL,
                                    IsPrimary BIT DEFAULT 0
                                );
                            END

                            IF OBJECT_ID(N'dbo.booking', N'U') IS NULL
                            BEGIN
                                CREATE TABLE dbo.booking (
                                    bookingid INT PRIMARY KEY IDENTITY(1,1),
                                    bookingref VARCHAR(50) NOT NULL,
                                    userid INT NOT NULL,
                                    pgid INT NOT NULL,
                                    roomtype VARCHAR(50) NOT NULL,
                                    movedate DATE NOT NULL,
                                    durationmonths INT DEFAULT 1,
                                    monthlyrent DECIMAL(10,2) NOT NULL,
                                    totalamount DECIMAL(10,2) NOT NULL,
                                    bookingstatus VARCHAR(50) DEFAULT 'Confirmed',
                                    bookingdate DATETIME DEFAULT GETDATE()
                                );
                            END

                            IF OBJECT_ID(N'dbo.payments', N'U') IS NULL
                            BEGIN
                                CREATE TABLE dbo.payments (
                                    PaymentId INT PRIMARY KEY IDENTITY(1,1),
                                    BookingId INT NOT NULL,
                                    UserId INT NOT NULL,
                                    PaymentMethod VARCHAR(50) NOT NULL,
                                    TransactionId VARCHAR(100) NULL,
                                    AmountPaid DECIMAL(10,2) NOT NULL,
                                    PaymentStatus VARCHAR(50) DEFAULT 'Success',
                                    PaymentDate DATETIME DEFAULT GETDATE()
                                );
                            END

                            IF OBJECT_ID(N'dbo.reviews', N'U') IS NULL
                            BEGIN
                                CREATE TABLE dbo.reviews (
                                    ReviewId INT PRIMARY KEY IDENTITY(1,1),
                                    PGId INT NOT NULL,
                                    UserId INT NOT NULL,
                                    Rating INT NOT NULL,
                                    ReviewComment NVARCHAR(MAX) NOT NULL,
                                    ReviewDate DATETIME DEFAULT GETDATE()
                                );
                            END

                            IF OBJECT_ID(N'dbo.Amenities', N'U') IS NULL
                            BEGIN
                                CREATE TABLE dbo.Amenities (
                                    AmenityId INT PRIMARY KEY IDENTITY(1,1),
                                    AmenityName VARCHAR(100) NOT NULL,
                                    IconClass VARCHAR(100) NULL
                                );
                            END

                            IF OBJECT_ID(N'dbo.ContactMessages', N'U') IS NULL
                            BEGIN
                                CREATE TABLE dbo.ContactMessages (
                                    MessageId INT PRIMARY KEY IDENTITY(1,1),
                                    FullName VARCHAR(100) NOT NULL,
                                    Email VARCHAR(100) NOT NULL,
                                    Phone VARCHAR(20) NULL,
                                    Subject VARCHAR(150) NOT NULL,
                                    Message NVARCHAR(MAX) NOT NULL,
                                    CreatedAt DATETIME NOT NULL DEFAULT GETDATE()
                                );
                            END");

                        // 2. Ensure default Admin & User exist
                        RunSql(con, @"
                            IF NOT EXISTS (SELECT 1 FROM dbo.Users WHERE LOWER(ISNULL(userRole, '')) = 'admin')
                               AND NOT EXISTS (SELECT 1 FROM dbo.Users WHERE Email = 'admin@pgfinder.com')
                            BEGIN
                                INSERT INTO dbo.Users (Username, Email, phone, password, gender, userRole, isActive, createdAt)
                                VALUES ('Admin User', 'admin@pgfinder.com', '+91 91234 56789', 'Admin@123', 'Male', 'Admin', 1, GETDATE());
                            END

                            IF NOT EXISTS (SELECT 1 FROM dbo.Users WHERE LOWER(ISNULL(userRole, 'user')) = 'user')
                               AND NOT EXISTS (SELECT 1 FROM dbo.Users WHERE Email = 'rahulmehta@gmail.com')
                            BEGIN
                                INSERT INTO dbo.Users (Username, Email, phone, address, password, gender, userRole, isActive, createdAt)
                                VALUES ('Rahul Mehta', 'rahulmehta@gmail.com', '9876543210', 'University Road, Rajkot, Gujarat', 'User@123', 'Male', 'User', 1, GETDATE());
                            END

                            UPDATE dbo.Users SET address = 'University Road, Rajkot, Gujarat'
                            WHERE Email = 'rahulmehta@gmail.com' AND (address IS NULL OR LTRIM(RTRIM(address)) = '');");

                        // 3. Seed sample PGs if pgs table is empty
                        RunSql(con, @"
                            IF NOT EXISTS (SELECT 1 FROM dbo.pgs)
                            BEGIN
                                INSERT INTO dbo.pgs (PGName, City, Address, GenderAllowed, PropertyType, MonthlyRent, SecurityDeposit, FoodIncluded, ContactPhone, Description, Rating, IsActive)
                                VALUES
                                ('Green Nest PG', 'Rajkot', 'University Road, Rajkot, Gujarat', 'Boys', 'PG', 6500.00, 5000.00, 1, '+91 98765 43210', 'Green Nest PG offers comfortable furnished rooms, home-style meals, high-speed WiFi, RO water, and 24x7 security near top colleges.', 4.8, 1),
                                ('Comfort Living PG', 'Rajkot', 'Kalawad Road, Rajkot, Gujarat', 'Girls', 'PG', 7000.00, 5000.00, 1, '+91 98765 43211', 'Safe and modern girls PG featuring AC rooms, hygienic dining, biometric entry, laundry service, and study areas.', 4.7, 1),
                                ('Shree Ganesh PG', 'Ahmedabad', 'Navrangpura, Ahmedabad, Gujarat', 'Boys', 'Hostel', 5500.00, 4000.00, 1, '+91 98765 43212', 'Budget-friendly boys PG in Navrangpura with quick access to metro, universities, IT hubs, and wholesome daily meals.', 4.6, 1),
                                ('Sai Krupa PG', 'Surat', 'Adajan, Surat, Gujarat', 'Boys', 'PG', 4800.00, 4000.00, 1, '+91 98765 43213', 'Affordable and clean accommodation in Adajan with power backup, CCTV surveillance, parking, and friendly management.', 4.5, 1),
                                ('Happy Home PG', 'Vadodara', 'Alkapuri, Vadodara, Gujarat', 'Girls', 'PG', 6200.00, 5000.00, 1, '+91 98765 43214', 'Peaceful residential PG for students and working women with spacious balconies, nutritious food, and WiFi.', 4.6, 1),
                                ('Oakwood Coliving', 'Ahmedabad', 'SG Highway, Ahmedabad, Gujarat', 'Unisex', 'Apartment', 8500.00, 6000.00, 1, '+91 98765 43215', 'Premium co-living space for students and professionals with AC studio rooms, lounge area, and housekeeping.', 4.9, 1),
                                ('Greenwood Heights PG', 'Pune', 'Kothrud, Pune, Maharashtra', 'Boys', 'Hostel', 7800.00, 5500.00, 1, '+91 98765 43216', 'Well-connected boys PG in Kothrud with ventilated rooms, gym access, study desks, and 24-hour water supply.', 4.7, 1),
                                ('Sunrise Villa PG', 'Surat', 'Vesu, Surat, Gujarat', 'Girls', 'Room', 6000.00, 5000.00, 1, '+91 98765 43217', 'Bright private and sharing rooms for girls in Vesu with CCTV security, warden support, and tasty homemade tiffins.', 4.5, 1);
                            END");

                        // 4. Seed primary images and initial reviews if empty
                        RunSql(con, @"
                            IF NOT EXISTS (SELECT 1 FROM dbo.pgimages)
                            BEGIN
                                INSERT INTO dbo.pgimages (PGId, ImageUrl, Caption, IsPrimary)
                                SELECT PGId, '~/images/' + PGName + '.png', PGName, 1 FROM dbo.pgs;
                            END

                            IF NOT EXISTS (SELECT 1 FROM dbo.Amenities)
                            BEGIN
                                INSERT INTO dbo.Amenities (AmenityName, IconClass)
                                VALUES
                                ('WiFi', 'bi-wifi'),
                                ('Food', 'bi-cup-hot'),
                                ('AC', 'bi-snow'),
                                ('Laundry', 'bi-basket'),
                                ('RO Water', 'bi-droplet'),
                                ('Parking', 'bi-p-circle'),
                                ('Power Backup', 'bi-lightning-charge'),
                                ('CCTV', 'bi-camera-video');
                            END

                            IF NOT EXISTS (SELECT 1 FROM dbo.rooms)
                            BEGIN
                                INSERT INTO dbo.rooms (PGId, RoomType, MonthlyRent, AvailableBeds, IsAvailable)
                                SELECT PGId, 'Single Occupancy', MonthlyRent, 2, 1 FROM dbo.pgs;

                                INSERT INTO dbo.rooms (PGId, RoomType, MonthlyRent, AvailableBeds, IsAvailable)
                                SELECT PGId, 'Double Sharing', ROUND(MonthlyRent / 2.0, 0), 4, 1 FROM dbo.pgs;

                                INSERT INTO dbo.rooms (PGId, RoomType, MonthlyRent, AvailableBeds, IsAvailable)
                                SELECT PGId, 'Triple Sharing', ROUND(MonthlyRent / 3.0, 0), 6, 1 FROM dbo.pgs;
                            END

                            IF NOT EXISTS (SELECT 1 FROM dbo.reviews)
                            BEGIN
                                DECLARE @uid INT = (SELECT TOP 1 UserID FROM dbo.Users ORDER BY UserID ASC);
                                IF @uid IS NOT NULL
                                BEGIN
                                    INSERT INTO dbo.reviews (PGId, UserId, Rating, ReviewComment, ReviewDate)
                                    SELECT PGId, @uid, 5, 'Clean rooms, friendly management, and great food quality!', GETDATE()
                                    FROM dbo.pgs;
                                END
                            END

                            DECLARE @demoUserId INT = (SELECT TOP 1 UserID FROM dbo.Users WHERE LOWER(Email) = 'rahulmehta@gmail.com' ORDER BY UserID ASC);
                            IF @demoUserId IS NOT NULL
                            BEGIN
                                IF NOT EXISTS (SELECT 1 FROM dbo.booking)
                                BEGIN
                                    INSERT INTO dbo.booking (bookingref, userid, pgid, roomtype, movedate, durationmonths, monthlyrent, totalamount, bookingstatus, bookingdate)
                                    SELECT TOP 1 '#PGF-2026-1024', @demoUserId, PGId, 'Single Occupancy', DATEADD(day, 2, GETDATE()), 1, MonthlyRent, MonthlyRent + ISNULL(SecurityDeposit, 5000) + 500, 'Confirmed', GETDATE()
                                    FROM dbo.pgs WHERE ISNULL(IsActive, 1) = 1 ORDER BY PGId ASC;
                                END

                                IF NOT EXISTS (SELECT 1 FROM dbo.SavedPGs)
                                BEGIN
                                    INSERT INTO dbo.SavedPGs (UserId, PGId, SavedDate)
                                    SELECT TOP 2 @demoUserId, PGId, GETDATE()
                                    FROM dbo.pgs WHERE ISNULL(IsActive, 1) = 1 ORDER BY PGId ASC;
                                END
                            END");

                        _ready = true;
                    }
                }
                catch
                {
                    // Keep _ready = false so the next request can retry once SQL Server is ready
                }
            }
        }

        private static void RunSql(SqlConnection con, string sql)
        {
            using (SqlCommand cmd = new SqlCommand(sql, con))
            {
                cmd.ExecuteNonQuery();
            }
        }
    }
}
