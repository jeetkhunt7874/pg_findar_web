-- ============================================================================
-- PG FINDER WEB APPLICATION - COMPLETE DATABASE DDL SCRIPT
-- Database Engine: Microsoft SQL Server (MSSQL) / Azure SQL
-- Architecture: 10-Table Relational Schema (3-Member Team Distribution)
-- ============================================================================

CREATE DATABASE [PG_Finder_DB];
GO

USE [PG_Finder_DB];
GO

-- ============================================================================
-- MODULE 1: USER ACCOUNTS, SECURITY & WISHLIST (Member 1)
-- ============================================================================

-- 1. USERS TABLE
CREATE TABLE Users (
    UserID INT PRIMARY KEY IDENTITY(1,1),
    Username VARCHAR(100) NOT NULL,
    Email VARCHAR(100) NOT NULL UNIQUE,
    phone VARCHAR(20) NULL,
    password VARCHAR(255) NOT NULL,
    gender VARCHAR(20) NULL,
    profilePic VARCHAR(255) NULL,
    userRole VARCHAR(50) DEFAULT 'User',
    createdAt DATETIME DEFAULT GETDATE()
);
GO

-- 2. SAVED PGS (WISHLIST)
CREATE TABLE SavedPGs (
    SavedId INT PRIMARY KEY IDENTITY(1,1),
    UserId INT NOT NULL,
    PGId INT NOT NULL,
    SavedDate DATETIME DEFAULT GETDATE(),
    CONSTRAINT FK_SavedPGs_User FOREIGN KEY (UserId) REFERENCES Users(UserID) ON DELETE CASCADE,
    CONSTRAINT UQ_User_SavedPG UNIQUE (UserId, PGId)
);
GO

-- 3. VISIT REQUESTS
CREATE TABLE VisitRequests (
    VisitId INT PRIMARY KEY IDENTITY(1,1),
    UserId INT NOT NULL,
    PGId INT NOT NULL,
    VisitDate DATE NOT NULL,
    TimeSlot VARCHAR(50) NOT NULL,
    Status VARCHAR(50) DEFAULT 'Pending',
    CreatedAt DATETIME DEFAULT GETDATE(),
    CONSTRAINT FK_Visit_User FOREIGN KEY (UserId) REFERENCES Users(UserID)
);
GO

-- ============================================================================
-- MODULE 2: PROPERTY INVENTORY, ROOMS & MEDIA (Member 2)
-- ============================================================================

-- 4. PGS MASTER TABLE
CREATE TABLE pgs (
    PGId INT PRIMARY KEY IDENTITY(1,1),
    PGName VARCHAR(150) NOT NULL,
    City VARCHAR(100) NOT NULL DEFAULT 'Rajkot',
    Address VARCHAR(255) NOT NULL,
    GenderAllowed VARCHAR(20) NOT NULL DEFAULT 'Boys',
    MonthlyRent DECIMAL(10,2) NOT NULL,
    SecurityDeposit DECIMAL(10,2) DEFAULT 0.00,
    FoodIncluded BIT DEFAULT 1,
    ContactPhone VARCHAR(20) NOT NULL,
    Description NVARCHAR(MAX) NULL,
    Rating DECIMAL(2,1) DEFAULT 4.5,
    IsActive BIT DEFAULT 1
);
GO

-- Add foreign key reference to SavedPGs and VisitRequests
ALTER TABLE SavedPGs ADD CONSTRAINT FK_SavedPGs_PG FOREIGN KEY (PGId) REFERENCES pgs(PGId);
ALTER TABLE VisitRequests ADD CONSTRAINT FK_Visit_PG FOREIGN KEY (PGId) REFERENCES pgs(PGId);
GO

-- 5. ROOMS CONFIGURATION TABLE
CREATE TABLE rooms (
    RoomId INT PRIMARY KEY IDENTITY(1,1),
    PGId INT NOT NULL,
    RoomType VARCHAR(50) NOT NULL,
    MonthlyRent DECIMAL(10,2) NOT NULL,
    AvailableBeds INT DEFAULT 1,
    IsAvailable BIT DEFAULT 1,
    CONSTRAINT FK_Rooms_PG FOREIGN KEY (PGId) REFERENCES pgs(PGId) ON DELETE CASCADE
);
GO

-- 6. PG IMAGES & GALLERY TABLE
CREATE TABLE pgimages (
    ImageId INT PRIMARY KEY IDENTITY(1,1),
    PGId INT NOT NULL,
    ImageUrl VARCHAR(255) NOT NULL,
    Caption VARCHAR(100) NULL,
    IsPrimary BIT DEFAULT 0,
    CONSTRAINT FK_PGImages_PG FOREIGN KEY (PGId) REFERENCES pgs(PGId) ON DELETE CASCADE
);
GO

-- 7. AMENITIES LOOKUP TABLE
CREATE TABLE Amenities (
    AmenityId INT PRIMARY KEY IDENTITY(1,1),
    AmenityName VARCHAR(100) NOT NULL,
    IconClass VARCHAR(100) NULL
);
GO

-- ============================================================================
-- MODULE 3: BOOKINGS, TRANSACTIONS & REVIEWS (Member 3)
-- ============================================================================

-- 8. BOOKING TABLE
CREATE TABLE booking (
    BookingId INT PRIMARY KEY IDENTITY(1,1),
    BookingReference VARCHAR(50) NOT NULL UNIQUE,
    UserId INT NOT NULL,
    PGId INT NOT NULL,
    RoomType VARCHAR(50) NOT NULL,
    MoveInDate DATE NOT NULL,
    DurationMonths INT DEFAULT 1,
    MonthlyRent DECIMAL(10,2) NOT NULL,
    TotalAmount DECIMAL(10,2) NOT NULL,
    BookingStatus VARCHAR(50) DEFAULT 'Confirmed',
    BookingDate DATETIME DEFAULT GETDATE(),
    CONSTRAINT FK_Booking_User FOREIGN KEY (UserId) REFERENCES Users(UserID),
    CONSTRAINT FK_Booking_PG FOREIGN KEY (PGId) REFERENCES pgs(PGId)
);
GO

-- 9. PAYMENTS TABLE
CREATE TABLE payments (
    PaymentId INT PRIMARY KEY IDENTITY(1,1),
    BookingId INT NOT NULL,
    UserId INT NOT NULL,
    PaymentMethod VARCHAR(50) NOT NULL,
    TransactionId VARCHAR(100) NULL,
    AmountPaid DECIMAL(10,2) NOT NULL,
    PaymentStatus VARCHAR(50) DEFAULT 'Success',
    PaymentDate DATETIME DEFAULT GETDATE(),
    CONSTRAINT FK_Payments_Booking FOREIGN KEY (BookingId) REFERENCES booking(BookingId),
    CONSTRAINT FK_Payments_User FOREIGN KEY (UserId) REFERENCES Users(UserID)
);
GO

-- 10. REVIEWS TABLE
CREATE TABLE reviews (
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

-- ============================================================================
-- ESSENTIAL MULTI-TABLE JOIN QUERIES (EXAMINER / VIVA READY)
-- ============================================================================

-- Query 1: Tenant Bookings with PG and Payment Info
-- SELECT b.BookingReference, p.PGName, p.City, b.RoomType, b.MoveInDate,
--        b.TotalAmount, b.BookingStatus, pay.PaymentMethod, pay.PaymentStatus
-- FROM booking b
-- INNER JOIN pgs p ON b.PGId = p.PGId
-- LEFT JOIN payments pay ON b.BookingId = pay.BookingId
-- WHERE b.UserId = @UserId
-- ORDER BY b.BookingDate DESC;

-- Query 2: Wishlist with Cover Photos
-- SELECT s.SavedId, p.PGId, p.PGName, p.City, p.MonthlyRent, p.Rating, img.ImageUrl
-- FROM SavedPGs s
-- INNER JOIN pgs p ON s.PGId = p.PGId
-- LEFT JOIN pgimages img ON p.PGId = img.PGId AND img.IsPrimary = 1
-- WHERE s.UserId = @UserId
-- ORDER BY s.SavedDate DESC;
