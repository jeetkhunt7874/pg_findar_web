-- ==========================================================================
-- PG Finder - admin panel database (SQL Server / LocalDB)
-- The web application runs this same schema automatically on first use
-- (see Data/DbInitializer.cs), and also inserts demo data. Run this script
-- manually only if you prefer to create the database yourself.
-- ==========================================================================
IF DB_ID('pg_findar_db') IS NULL CREATE DATABASE pg_findar_db;
GO
USE pg_findar_db;
GO

-- 1) Users ------------------------------------------------------------------
CREATE TABLE dbo.Users (
    UserId       INT IDENTITY(1,1) PRIMARY KEY,
    FullName     NVARCHAR(100) NOT NULL,
    Email        NVARCHAR(150) NOT NULL UNIQUE,
    Phone        NVARCHAR(20)  NULL,
    PasswordHash NVARCHAR(100) NOT NULL,                       -- SHA-256 hex
    Role         NVARCHAR(20)  NOT NULL DEFAULT 'User' CHECK (Role IN ('User','Admin')),
    IsActive     BIT           NOT NULL DEFAULT 1,
    AvatarUrl    NVARCHAR(250) NULL,
    CreatedDate  DATETIME      NOT NULL DEFAULT GETDATE()
);

-- 2) Properties (PG listings) -------------------------------------------------
CREATE TABLE dbo.Properties (
    PropertyId  INT IDENTITY(1,1) PRIMARY KEY,
    Code        NVARCHAR(20)  NOT NULL UNIQUE,                 -- PG-1024, PG-1025 ...
    Name        NVARCHAR(120) NOT NULL,
    Location    NVARCHAR(150) NOT NULL,
    Rent        DECIMAL(10,2) NOT NULL CHECK (Rent >= 0),
    Rooms       INT           NOT NULL CHECK (Rooms >= 0),
    Status      NVARCHAR(30)  NOT NULL DEFAULT 'Active'
                CHECK (Status IN ('Active','Occupied','Under Maintenance','Inactive')),
    ImageUrl    NVARCHAR(250) NULL,
    CreatedDate DATETIME      NOT NULL DEFAULT GETDATE()
);

-- 3) Bookings (User 1---* Booking *---1 Property) ------------------------------
CREATE TABLE dbo.Bookings (
    BookingId      INT IDENTITY(1,1) PRIMARY KEY,
    UserId         INT NOT NULL REFERENCES dbo.Users(UserId)           ON DELETE CASCADE,
    PropertyId     INT NOT NULL REFERENCES dbo.Properties(PropertyId)  ON DELETE CASCADE,
    RoomType       NVARCHAR(40)  NOT NULL,
    MoveInDate     DATE          NOT NULL,
    DurationMonths INT           NOT NULL CHECK (DurationMonths > 0),
    Amount         DECIMAL(12,2) NOT NULL CHECK (Amount >= 0),
    Status         NVARCHAR(20)  NOT NULL DEFAULT 'Pending'
                   CHECK (Status IN ('Confirmed','Pending','Cancelled')),
    CreatedDate    DATETIME      NOT NULL DEFAULT GETDATE()
);

-- 4) Reviews (User 1---* Review *---1 Property) --------------------------------
CREATE TABLE dbo.Reviews (
    ReviewId    INT IDENTITY(1,1) PRIMARY KEY,
    UserId      INT NOT NULL REFERENCES dbo.Users(UserId)           ON DELETE CASCADE,
    PropertyId  INT NOT NULL REFERENCES dbo.Properties(PropertyId)  ON DELETE CASCADE,
    Rating      INT NOT NULL CHECK (Rating BETWEEN 1 AND 5),
    Comment     NVARCHAR(1000) NOT NULL,
    CreatedDate DATETIME NOT NULL DEFAULT GETDATE()
);
GO
-- Demo admin login created by the application on first run:
--   e-mail: p.kapur@pgfinder.com    password: Admin@123
