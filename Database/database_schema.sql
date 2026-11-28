-- ============================================================================
-- PG FINDER WEB APPLICATION - COMPLETE DATABASE DDL + SEED SCRIPT
-- Database Engine: Microsoft SQL Server (MSSQL) / LocalDB
-- ============================================================================

IF DB_ID(N'PG_Finder_DB') IS NULL
BEGIN
    CREATE DATABASE [PG_Finder_DB];
END
GO

USE [PG_Finder_DB];
GO

-- 1. USERS TABLE
IF OBJECT_ID(N'dbo.Users', N'U') IS NULL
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
GO

-- 2. PGS MASTER TABLE
IF OBJECT_ID(N'dbo.pgs', N'U') IS NULL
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
GO

-- 3. SAVED PGS (WISHLIST)
IF OBJECT_ID(N'dbo.SavedPGs', N'U') IS NULL
CREATE TABLE dbo.SavedPGs (
    SavedId INT PRIMARY KEY IDENTITY(1,1),
    savaedId AS SavedId,
    UserId INT NOT NULL,
    PGId INT NOT NULL,
    SavedDate DATETIME DEFAULT GETDATE(),
    CONSTRAINT FK_SavedPGs_User FOREIGN KEY (UserId) REFERENCES Users(UserID) ON DELETE CASCADE,
    CONSTRAINT FK_SavedPGs_PG FOREIGN KEY (PGId) REFERENCES pgs(PGId)
);
GO

-- 4. ROOMS CONFIGURATION TABLE
IF OBJECT_ID(N'dbo.rooms', N'U') IS NULL
CREATE TABLE dbo.rooms (
    RoomId INT PRIMARY KEY IDENTITY(1,1),
    PGId INT NOT NULL,
    RoomType VARCHAR(50) NOT NULL,
    MonthlyRent DECIMAL(10,2) NOT NULL,
    AvailableBeds INT DEFAULT 1,
    IsAvailable BIT DEFAULT 1,
    CONSTRAINT FK_Rooms_PG FOREIGN KEY (PGId) REFERENCES pgs(PGId) ON DELETE CASCADE
);
GO

-- 5. PG IMAGES & GALLERY TABLE
IF OBJECT_ID(N'dbo.pgimages', N'U') IS NULL
CREATE TABLE dbo.pgimages (
    ImageId INT PRIMARY KEY IDENTITY(1,1),
    PGId INT NOT NULL,
    ImageUrl VARCHAR(255) NOT NULL,
    Caption VARCHAR(100) NULL,
    IsPrimary BIT DEFAULT 0,
    CONSTRAINT FK_PGImages_PG FOREIGN KEY (PGId) REFERENCES pgs(PGId) ON DELETE CASCADE
);
GO

-- 6. AMENITIES LOOKUP TABLE
IF OBJECT_ID(N'dbo.Amenities', N'U') IS NULL
CREATE TABLE dbo.Amenities (
    AmenityId INT PRIMARY KEY IDENTITY(1,1),
    AmenityName VARCHAR(100) NOT NULL,
    IconClass VARCHAR(100) NULL
);
GO

-- 7. BOOKING TABLE
IF OBJECT_ID(N'dbo.booking', N'U') IS NULL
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
    bookingdate DATETIME DEFAULT GETDATE(),
    CONSTRAINT FK_Booking_User FOREIGN KEY (userid) REFERENCES Users(UserID),
    CONSTRAINT FK_Booking_PG FOREIGN KEY (pgid) REFERENCES pgs(PGId)
);
GO

-- 8. PAYMENTS TABLE
IF OBJECT_ID(N'dbo.payments', N'U') IS NULL
CREATE TABLE dbo.payments (
    PaymentId INT PRIMARY KEY IDENTITY(1,1),
    BookingId INT NOT NULL,
    UserId INT NOT NULL,
    PaymentMethod VARCHAR(50) NOT NULL,
    TransactionId VARCHAR(100) NULL,
    AmountPaid DECIMAL(10,2) NOT NULL,
    PaymentStatus VARCHAR(50) DEFAULT 'Success',
    PaymentDate DATETIME DEFAULT GETDATE(),
    CONSTRAINT FK_Payments_Booking FOREIGN KEY (BookingId) REFERENCES booking(bookingid),
    CONSTRAINT FK_Payments_User FOREIGN KEY (UserId) REFERENCES Users(UserID)
);
GO

-- 9. REVIEWS TABLE
IF OBJECT_ID(N'dbo.reviews', N'U') IS NULL
CREATE TABLE dbo.reviews (
    ReviewId INT PRIMARY KEY IDENTITY(1,1),
    PGId INT NOT NULL,
    UserId INT NOT NULL,
    Rating INT NOT NULL CHECK (Rating BETWEEN 1 AND 5),
    ReviewComment NVARCHAR(MAX) NOT NULL,
    ReviewDate DATETIME DEFAULT GETDATE(),
    CONSTRAINT FK_Reviews_PG FOREIGN KEY (PGId) REFERENCES pgs(PGId) ON DELETE CASCADE,
    CONSTRAINT FK_Reviews_User FOREIGN KEY (UserId) REFERENCES Users(UserID)
);
GO

-- 10. CONTACT MESSAGES TABLE
IF OBJECT_ID(N'dbo.ContactMessages', N'U') IS NULL
CREATE TABLE dbo.ContactMessages (
    MessageId INT PRIMARY KEY IDENTITY(1,1),
    FullName VARCHAR(100) NOT NULL,
    Email VARCHAR(100) NOT NULL,
    Phone VARCHAR(20) NULL,
    Subject VARCHAR(150) NOT NULL,
    Message NVARCHAR(MAX) NOT NULL,
    CreatedAt DATETIME DEFAULT GETDATE()
);
GO

-- SAMPLE SEED DATA (runs only if empty)
IF NOT EXISTS (SELECT 1 FROM dbo.Users WHERE Email = 'admin@pgfinder.com')
    INSERT INTO dbo.Users (Username, Email, phone, password, gender, userRole, isActive, createdAt)
    VALUES ('Admin User', 'admin@pgfinder.com', '+91 91234 56789', 'Admin@123', 'Male', 'Admin', 1, GETDATE());

IF NOT EXISTS (SELECT 1 FROM dbo.Users WHERE Email = 'rahulmehta@gmail.com')
    INSERT INTO dbo.Users (Username, Email, phone, address, password, gender, userRole, isActive, createdAt)
    VALUES ('Rahul Mehta', 'rahulmehta@gmail.com', '9876543210', 'University Road, Rajkot, Gujarat', 'User@123', 'Male', 'User', 1, GETDATE());

IF NOT EXISTS (SELECT 1 FROM dbo.pgs)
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
GO
