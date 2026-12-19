IF DB_ID('MediBook') IS NULL
		CREATE DATABASE MediBook;
	GO

	USE MediBook;
	GO

	IF OBJECT_ID('dbo.Users') IS NULL
	BEGIN 
		CREATE TABLE Users (
		UserId INT IDENTITY(1,1) PRIMARY KEY,
        Username NVARCHAR(50) NOT NULL UNIQUE,
        PasswordHash NVARCHAR(64) NOT NULL,
        Role NVARCHAR(20) NOT NULL
            CHECK (Role IN ('Admin', 'Patient')),
        CreatedAt DATETIME DEFAULT GETDATE()
    );
END
GO

IF OBJECT_ID('dbo.Patients') IS NULL
BEGIN
    CREATE TABLE Patients (
        PatientId INT IDENTITY(1,1) PRIMARY KEY,
        UserId INT NOT NULL UNIQUE,
        FullName NVARCHAR(100) NOT NULL,
        Age INT NOT NULL CHECK (Age BETWEEN 1 AND 120),
        Gender NVARCHAR(10) NOT NULL,
        Phone NVARCHAR(11) NOT NULL,
        Email NVARCHAR(100) NOT NULL,
        FOREIGN KEY (UserId) REFERENCES Users(UserId)
    );
END
GO

IF OBJECT_ID('dbo.Doctors') IS NULL
BEGIN
    CREATE TABLE Doctors (
        DoctorId INT IDENTITY(1,1) PRIMARY KEY,
        FullName NVARCHAR(100) NOT NULL,
        Specialty NVARCHAR(100) NOT NULL,
        Phone NVARCHAR(11) NOT NULL,
        Fee DECIMAL(10,2) NOT NULL CHECK (Fee >= 0)
    );
END
GO

IF OBJECT_ID('dbo.Slots') IS NULL
BEGIN
    CREATE TABLE Slots (
        SlotId INT IDENTITY(1,1) PRIMARY KEY,
        DoctorId INT NOT NULL,
        SlotDate DATE NOT NULL,
        SlotTime NVARCHAR(20) NOT NULL,
        IsBooked BIT NOT NULL DEFAULT 0,
        FOREIGN KEY (DoctorId) REFERENCES Doctors(DoctorId),
        UNIQUE (DoctorId, SlotDate, SlotTime)
    );
END
GO

IF OBJECT_ID('dbo.Appointments') IS NULL
BEGIN
    CREATE TABLE Appointments (
        AppointmentId INT IDENTITY(1,1) PRIMARY KEY,
        PatientId INT NOT NULL,
        SlotId INT NOT NULL,
        Status NVARCHAR(20) NOT NULL DEFAULT 'Booked'
            CHECK (Status IN ('Booked', 'Cancelled', 'Completed')),
        BookingDate DATETIME DEFAULT GETDATE(),
        FOREIGN KEY (PatientId) REFERENCES Patients(PatientId),
        FOREIGN KEY (SlotId) REFERENCES Slots(SlotId)
    );

    CREATE UNIQUE INDEX IX_ActiveAppointment
    ON Appointments(SlotId)
    WHERE Status = 'Booked';
END
GO

IF NOT EXISTS (SELECT 1 FROM Users WHERE Username = 'admin')
BEGIN
    INSERT INTO Users (Username, PasswordHash, Role)
    VALUES (
        'admin',
        CONVERT(VARCHAR(64), HASHBYTES('SHA2_256', 'admin123'), 2),
        'Admin'
    );
END
GO

IF NOT EXISTS (SELECT 1 FROM Doctors)
BEGIN
    INSERT INTO Doctors (FullName, Specialty, Phone, Fee)
    VALUES
    ('Dr. Rahman', 'Cardiology', '01700000001', 1000),
    ('Dr. Ahmed', 'Neurology', '01700000002', 1200),
    ('Dr. Sultana', 'Dermatology', '01700000003', 800),
    ('Dr. Hasan', 'General Medicine', '01700000004', 600),
    ('Dr. Karim', 'Orthopedics', '01700000005', 900);
END
GO

SELECT UserId, Username, Role FROM Users;
SELECT * FROM Doctors;

IF NOT EXISTS (SELECT 1 FROM Slots)
BEGIN
    INSERT INTO Slots (DoctorId, SlotDate, SlotTime)
    SELECT DoctorId,
           DATEADD(DAY, 1, CAST(GETDATE() AS DATE)),
           SlotTime
    FROM Doctors
    CROSS JOIN (
        VALUES ('10:00 AM'),
               ('11:00 AM'),
               ('12:00 PM')
    ) AS Times(SlotTime);
END
GO

SELECT * FROM Slots;