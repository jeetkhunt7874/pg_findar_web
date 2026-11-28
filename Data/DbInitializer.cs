using System;
using System.Data.SqlClient;
using pg_findar.Entities;
using pg_findar.Helpers;
using pg_findar.Repositories;

namespace pg_findar.Data
{
    /// <summary>
    /// Creates the database, the tables and demo data the first time the admin area (or admin login) is used.
    /// Safe to call many times - it does nothing once the schema exists. The same schema is also available as
    /// a stand-alone script in /Database/pg_findar_db.sql.
    /// </summary>
    public static class DbInitializer
    {
        private static readonly object Padlock = new object();
        private static bool _ready;

        public static void EnsureReady()
        {
            if (_ready) return;
            lock (Padlock)
            {
                if (_ready) return;
                CreateDatabaseIfMissing();
                CreateTables();
                SeedIfEmpty();
                _ready = true;
            }
        }

        private static void CreateDatabaseIfMissing()
        {
            var builder = new SqlConnectionStringBuilder(DbHelper.ConnectionString);
            string dbName = builder.InitialCatalog;
            builder.InitialCatalog = "master";

            using (var con = new SqlConnection(builder.ConnectionString))
            using (var cmd = new SqlCommand(
                "IF DB_ID(@name) IS NULL BEGIN DECLARE @sql NVARCHAR(400) = N'CREATE DATABASE ' + QUOTENAME(@name); EXEC(@sql); END", con))
            {
                cmd.Parameters.AddWithValue("@name", dbName);
                con.Open();
                cmd.ExecuteNonQuery();
            }
        }

        private static readonly string[] SchemaStatements =
        {
            @"IF OBJECT_ID('dbo.Users', 'U') IS NULL
              CREATE TABLE dbo.Users (
                  UserId       INT IDENTITY(1,1) PRIMARY KEY,
                  FullName     NVARCHAR(100) NOT NULL,
                  Email        NVARCHAR(150) NOT NULL UNIQUE,
                  Phone        NVARCHAR(20)  NULL,
                  PasswordHash NVARCHAR(100) NOT NULL,
                  Role         NVARCHAR(20)  NOT NULL DEFAULT 'User' CHECK (Role IN ('User','Admin')),
                  IsActive     BIT           NOT NULL DEFAULT 1,
                  AvatarUrl    NVARCHAR(250) NULL,
                  CreatedDate  DATETIME      NOT NULL DEFAULT GETDATE()
              )",
            @"IF OBJECT_ID('dbo.Properties', 'U') IS NULL
              CREATE TABLE dbo.Properties (
                  PropertyId  INT IDENTITY(1,1) PRIMARY KEY,
                  Code        NVARCHAR(20)  NOT NULL UNIQUE,
                  Name        NVARCHAR(120) NOT NULL,
                  Location    NVARCHAR(150) NOT NULL,
                  Rent        DECIMAL(10,2) NOT NULL CHECK (Rent >= 0),
                  Rooms       INT           NOT NULL CHECK (Rooms >= 0),
                  Status      NVARCHAR(30)  NOT NULL DEFAULT 'Active'
                              CHECK (Status IN ('Active','Occupied','Under Maintenance','Inactive')),
                  ImageUrl    NVARCHAR(250) NULL,
                  CreatedDate DATETIME      NOT NULL DEFAULT GETDATE()
              )",
            @"IF OBJECT_ID('dbo.Bookings', 'U') IS NULL
              CREATE TABLE dbo.Bookings (
                  BookingId      INT IDENTITY(1,1) PRIMARY KEY,
                  UserId         INT NOT NULL REFERENCES dbo.Users(UserId) ON DELETE CASCADE,
                  PropertyId     INT NOT NULL REFERENCES dbo.Properties(PropertyId) ON DELETE CASCADE,
                  RoomType       NVARCHAR(40)  NOT NULL,
                  MoveInDate     DATE          NOT NULL,
                  DurationMonths INT           NOT NULL CHECK (DurationMonths > 0),
                  Amount         DECIMAL(12,2) NOT NULL CHECK (Amount >= 0),
                  Status         NVARCHAR(20)  NOT NULL DEFAULT 'Pending'
                                 CHECK (Status IN ('Confirmed','Pending','Cancelled')),
                  CreatedDate    DATETIME      NOT NULL DEFAULT GETDATE()
              )",
            @"IF OBJECT_ID('dbo.Reviews', 'U') IS NULL
              CREATE TABLE dbo.Reviews (
                  ReviewId    INT IDENTITY(1,1) PRIMARY KEY,
                  UserId      INT NOT NULL REFERENCES dbo.Users(UserId) ON DELETE CASCADE,
                  PropertyId  INT NOT NULL REFERENCES dbo.Properties(PropertyId) ON DELETE CASCADE,
                  Rating      INT NOT NULL CHECK (Rating BETWEEN 1 AND 5),
                  Comment     NVARCHAR(1000) NOT NULL,
                  CreatedDate DATETIME NOT NULL DEFAULT GETDATE()
              )"
        };

        private static void CreateTables()
        {
            foreach (string sql in SchemaStatements) DbHelper.Execute(sql);
        }

        // ------------------------------------------------------------------ demo data
        private static void SeedIfEmpty()
        {
            if (DbHelper.Scalar<int>("SELECT COUNT(*) FROM Users") > 0) return;

            var users = new UserRepository();
            var props = new PropertyRepository();
            var bookings = new BookingRepository();
            var reviews = new ReviewRepository();
            DateTime now = DateTime.Now;

            string userHash = PasswordHelper.Hash("User@123");
            string adminHash = PasswordHelper.Hash("Admin@123");

            // name, email, phone, role, active, days ago registered
            object[][] userRows =
            {
                new object[] { "Administrator",  "admin@pgfinder.com",       "+91 99999 88888", UserRoles.Admin, true,  150 },
                new object[] { "Arjun Sharma",   "arjun.sharma@example.com", "+91 98765 43210", UserRoles.User,  true,  75 },
                new object[] { "Priya Kapur",    "p.kapur@pgfinder.com",     "+91 91234 56789", UserRoles.Admin, true,  120 },
                new object[] { "Rohan Verma",    "rohan.verma@domain.in",    "+91 99887 76655", UserRoles.User,  false, 62 },
                new object[] { "Sneha Das",      "sneha.das@gmail.com",      "+91 88776 65544", UserRoles.User,  true,  40 },
                new object[] { "Mehul Khanna",   "mehul.k@outlook.com",      "+91 77665 54433", UserRoles.User,  true,  33 },
                new object[] { "Rahul Mehta",    "rahulmehta@gmail.com",     "+91 98765 11111", UserRoles.User,  true,  26 },
                new object[] { "Ankit Patel",    "ankit.patel@gmail.com",    "+91 98240 22222", UserRoles.User,  true,  21 },
                new object[] { "Neha Shah",      "neha.shah@gmail.com",      "+91 98250 33333", UserRoles.User,  true,  18 },
                new object[] { "Vivek Joshi",    "vivek.joshi@gmail.com",    "+91 98260 44444", UserRoles.User,  true,  15 },
                new object[] { "Krunal Vagh",    "krunal.vagh@gmail.com",    "+91 98270 55555", UserRoles.User,  true,  12 },
                new object[] { "Rahul Sharma",   "rahul.sharma@gmail.com",   "+91 98280 66666", UserRoles.User,  true,  10 },
                new object[] { "Amit Patel",     "amit.patel@gmail.com",     "+91 98290 77777", UserRoles.User,  true,  9 },
                new object[] { "Sneha Kapoor",   "sneha.kapoor@gmail.com",   "+91 98300 88888", UserRoles.User,  true,  8 },
                new object[] { "John Doe",       "john.doe@example.com",     "+91 98310 99999", UserRoles.User,  true,  7 },
                new object[] { "Alice Smith",    "alice.smith@example.com",  "+91 98320 10101", UserRoles.User,  true,  5 },
                new object[] { "Robert Johnson", "robert.j@example.com",     "+91 98330 20202", UserRoles.User,  false, 4 },
                new object[] { "Emily Miller",   "emily.miller@example.com", "+91 98340 30303", UserRoles.User,  true,  2 }
            };
            foreach (object[] row in userRows)
            {
                bool isAdmin = (string)row[3] == UserRoles.Admin;
                users.Insert(new AppUser
                {
                    FullName = (string)row[0],
                    Email = (string)row[1],
                    Phone = (string)row[2],
                    Role = (string)row[3],
                    IsActive = (bool)row[4],
                    PasswordHash = isAdmin ? adminHash : userHash,
                    CreatedDate = now.AddDays(-(int)row[5])
                });
            }

            // name, location, rent, rooms, status, image, days ago added
            object[][] propRows =
            {
                new object[] { "Green Nest PG",       "Rajkot, Gujarat", 6500m, 20, PropertyStatus.Active,           "Green Nest PG.png",    90 },
                new object[] { "Comfort Living PG",   "Rajkot, Gujarat", 7000m, 15, PropertyStatus.Active,           "Comfort Living PG.png", 80 },
                new object[] { "Shree Ganesh PG",     "Rajkot, Gujarat", 5500m, 18, PropertyStatus.Active,           "Shree Ganesh PG.png",  70 },
                new object[] { "Sai Krupa PG",        "Rajkot, Gujarat", 4800m, 12, PropertyStatus.Inactive,         "Sai Krupa PG.png",     55 },
                new object[] { "Happy Home PG",       "Rajkot, Gujarat", 6000m, 10, PropertyStatus.Active,           "Rectangle 25.png",     40 },
                new object[] { "Greenwood Heights PG","Rajkot, Gujarat", 7500m, 14, PropertyStatus.Occupied,         null,                   25 },
                new object[] { "Sunrise Villa PG",    "Rajkot, Gujarat", 5200m, 16, PropertyStatus.UnderMaintenance, null,                   15 },
                new object[] { "Oakwood Coliving",    "Rajkot, Gujarat", 8200m, 22, PropertyStatus.Occupied,         null,                   6 }
            };
            foreach (object[] row in propRows)
            {
                props.Insert(new PgProperty
                {
                    Name = (string)row[0],
                    Location = (string)row[1],
                    Rent = (decimal)row[2],
                    Rooms = (int)row[3],
                    Status = (string)row[4],
                    ImageUrl = row[5] == null ? null : "~/images/" + (string)row[5],
                    CreatedDate = now.AddDays(-(int)row[6])
                });
            }

            // Lookup tables so the seed below reads by name instead of magic ids.
            var userId = new System.Collections.Generic.Dictionary<string, int>();
            foreach (AppUser u in users.GetAll()) userId[u.FullName] = u.Id;
            var propId = new System.Collections.Generic.Dictionary<string, int>();
            foreach (PgProperty p in props.GetAll()) propId[p.Name] = p.Id;

            // user, property, room, move-in (days from today), months, amount, status, created (days ago)
            object[][] bookingRows =
            {
                new object[] { "Rahul Mehta",    "Green Nest PG",        "Single Sharing", 6,  6,  38000m, BookingStatus.Confirmed, 1 },
                new object[] { "Ankit Patel",    "Comfort Living PG",    "Double Sharing", 8,  6,  44000m, BookingStatus.Confirmed, 2 },
                new object[] { "Neha Shah",      "Shree Ganesh PG",      "Single Sharing", 9,  6,  33000m, BookingStatus.Pending,   3 },
                new object[] { "Vivek Joshi",    "Sai Krupa PG",         "Triple Sharing", 11, 6,  28800m, BookingStatus.Confirmed, 4 },
                new object[] { "Krunal Vagh",    "Green Nest PG",        "Double Sharing", 12, 5,  31000m, BookingStatus.Cancelled, 5 },
                new object[] { "John Doe",       "Greenwood Heights PG", "Single Sharing", 14, 6,  4200m,  BookingStatus.Confirmed, 6 },
                new object[] { "Alice Smith",    "Oakwood Coliving",     "Double Sharing", 21, 12, 7800m,  BookingStatus.Pending,   33 },
                new object[] { "Robert Johnson", "Sunrise Villa PG",     "Private Room",   10, 3,  3150m,  BookingStatus.Cancelled, 38 },
                new object[] { "Emily Miller",   "Happy Home PG",        "Triple Sharing", 26, 6,  3600m,  BookingStatus.Confirmed, 7 }
            };
            foreach (object[] row in bookingRows)
            {
                bookings.Insert(new PgBooking
                {
                    UserId = userId[(string)row[0]],
                    PropertyId = propId[(string)row[1]],
                    RoomType = (string)row[2],
                    MoveInDate = DateTime.Today.AddDays((int)row[3]),
                    DurationMonths = (int)row[4],
                    Amount = (decimal)row[5],
                    Status = (string)row[6],
                    CreatedDate = now.AddDays(-(int)row[7])
                });
            }

            // user, property, rating, comment, days ago
            object[][] reviewRows =
            {
                new object[] { "Rahul Sharma", "Greenwood Heights PG", 4,
                    "The property is generally well-maintained and the food is okay. However, the WiFi is consistently slow during the evenings which makes it hard to work from home. Would be a 5-star if they fixed the internet.", 3 },
                new object[] { "Amit Patel", "Sunrise Villa PG", 1,
                    "TERRIBLE EXPERIENCE! The management doesn't care about anything. The AC was broken for 2 weeks and nobody fixed it despite me calling them 10 times a day. Do not stay here under any circumstances!!!!", 5 },
                new object[] { "Sneha Kapoor", "Oakwood Coliving", 5,
                    "Absolutely love staying here! The community events are great, the rooms are spacious, and the housekeeping staff is very polite. The location is perfect too, right near the metro station.", 7 },
                new object[] { "Arjun Sharma", "Green Nest PG", 5,
                    "Clean rooms, friendly owner and home-style food. Laundry service is reliable and the common area is always tidy.", 11 },
                new object[] { "Mehul Khanna", "Comfort Living PG", 4,
                    "Good location close to the university and decent food. Water pressure on the top floor could be better.", 14 }
            };
            foreach (object[] row in reviewRows)
            {
                reviews.Insert(new PgReview
                {
                    UserId = userId[(string)row[0]],
                    PropertyId = propId[(string)row[1]],
                    Rating = (int)row[2],
                    Comment = (string)row[3],
                    CreatedDate = now.AddDays(-(int)row[4])
                });
            }
        }
    }
}
