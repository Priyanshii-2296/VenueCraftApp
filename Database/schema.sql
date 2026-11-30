-- VenueCraft schema (SQL Server). Idempotent: safe to run many times.
-- The app runs this automatically at startup (see Data/DbInitializer.cs).

IF OBJECT_ID(N'dbo.Users', N'U') IS NULL
CREATE TABLE dbo.Users (
    UserId       INT IDENTITY(1,1) PRIMARY KEY,
    FullName     NVARCHAR(100) NOT NULL,
    Email        NVARCHAR(254) NOT NULL,
    PasswordHash NVARCHAR(200) NOT NULL,
    Role         NVARCHAR(20)  NOT NULL CONSTRAINT DF_Users_Role DEFAULT 'Participant',
    CreatedAt    DATETIME2     NOT NULL CONSTRAINT DF_Users_Created DEFAULT SYSUTCDATETIME(),
    CONSTRAINT UQ_Users_Email UNIQUE (Email),
    CONSTRAINT CK_Users_Role CHECK (Role IN ('Administrator','Participant','Viewer'))
);
GO
IF OBJECT_ID(N'dbo.Events', N'U') IS NULL
CREATE TABLE dbo.Events (
    EventId     INT IDENTITY(1,1) PRIMARY KEY,
    OwnerUserId INT NOT NULL CONSTRAINT FK_Events_Users REFERENCES dbo.Users(UserId) ON DELETE CASCADE,
    Name        NVARCHAR(120) NOT NULL,
    Subtitle    NVARCHAR(200) NOT NULL CONSTRAINT DF_Events_Sub DEFAULT '',
    EventDate   DATE NULL,
    VenueWidth  DECIMAL(8,2) NOT NULL CONSTRAINT DF_Events_W DEFAULT 30,
    VenueLength DECIMAL(8,2) NOT NULL CONSTRAINT DF_Events_L DEFAULT 20,
    Budget      DECIMAL(14,2) NOT NULL CONSTRAINT DF_Events_Budget DEFAULT 0,
    CreatedAt   DATETIME2 NOT NULL CONSTRAINT DF_Events_Created DEFAULT SYSUTCDATETIME(),
    CONSTRAINT CK_Events_Venue CHECK (VenueWidth >= 5 AND VenueLength >= 5),
    CONSTRAINT CK_Events_Budget CHECK (Budget >= 0)
);
GO
IF OBJECT_ID(N'dbo.BudgetItems', N'U') IS NULL
CREATE TABLE dbo.BudgetItems (
    ItemId      INT IDENTITY(1,1) PRIMARY KEY,
    EventId     INT NOT NULL CONSTRAINT FK_Budget_Events REFERENCES dbo.Events(EventId) ON DELETE CASCADE,
    Description NVARCHAR(200) NOT NULL,
    Category    NVARCHAR(80)  NOT NULL,
    Estimated   DECIMAL(14,2) NOT NULL CONSTRAINT DF_Budget_Est DEFAULT 0,
    Actual      DECIMAL(14,2) NOT NULL CONSTRAINT DF_Budget_Act DEFAULT 0,
    SortOrder   INT NOT NULL CONSTRAINT DF_Budget_Sort DEFAULT 0,
    CONSTRAINT CK_Budget_NonNeg CHECK (Estimated >= 0 AND Actual >= 0)
);
GO
IF OBJECT_ID(N'dbo.Vendors', N'U') IS NULL
CREATE TABLE dbo.Vendors (
    VendorId  INT IDENTITY(1,1) PRIMARY KEY,
    EventId   INT NOT NULL CONSTRAINT FK_Vendors_Events REFERENCES dbo.Events(EventId) ON DELETE CASCADE,
    Name      NVARCHAR(120) NOT NULL,
    Category  NVARCHAR(80)  NOT NULL,
    Phone     NVARCHAR(30)  NOT NULL CONSTRAINT DF_Vendors_Phone DEFAULT '',
    Quote     DECIMAL(14,2) NOT NULL CONSTRAINT DF_Vendors_Quote DEFAULT 0,
    Rating    TINYINT NOT NULL CONSTRAINT DF_Vendors_Rating DEFAULT 0,
    SortOrder INT NOT NULL CONSTRAINT DF_Vendors_Sort DEFAULT 0,
    CONSTRAINT CK_Vendors_Rating CHECK (Rating BETWEEN 0 AND 5),
    CONSTRAINT CK_Vendors_Quote CHECK (Quote >= 0)
);
GO
IF OBJECT_ID(N'dbo.TeamRoles', N'U') IS NULL
CREATE TABLE dbo.TeamRoles (
    TeamRoleId INT IDENTITY(1,1) PRIMARY KEY,
    EventId    INT NOT NULL CONSTRAINT FK_Team_Events REFERENCES dbo.Events(EventId) ON DELETE CASCADE,
    RoleName   NVARCHAR(100) NOT NULL,
    PersonName NVARCHAR(100) NOT NULL CONSTRAINT DF_Team_Person DEFAULT '',
    Phone      NVARCHAR(30)  NOT NULL CONSTRAINT DF_Team_Phone DEFAULT '',
    SortOrder  INT NOT NULL CONSTRAINT DF_Team_Sort DEFAULT 0
);
GO
IF OBJECT_ID(N'dbo.Guests', N'U') IS NULL
CREATE TABLE dbo.Guests (
    GuestId    INT IDENTITY(1,1) PRIMARY KEY,
    EventId    INT NOT NULL CONSTRAINT FK_Guests_Events REFERENCES dbo.Events(EventId) ON DELETE CASCADE,
    Name       NVARCHAR(120) NOT NULL,
    RsvpStatus NVARCHAR(10)  NOT NULL CONSTRAINT DF_Guests_Rsvp DEFAULT 'Invited',
    SortOrder  INT NOT NULL CONSTRAINT DF_Guests_Sort DEFAULT 0,
    CONSTRAINT CK_Guests_Rsvp CHECK (RsvpStatus IN ('Invited','Confirmed','Declined'))
);
GO
IF OBJECT_ID(N'dbo.Tasks', N'U') IS NULL
CREATE TABLE dbo.Tasks (
    TaskId    INT IDENTITY(1,1) PRIMARY KEY,
    EventId   INT NOT NULL CONSTRAINT FK_Tasks_Events REFERENCES dbo.Events(EventId) ON DELETE CASCADE,
    Title     NVARCHAR(200) NOT NULL,
    DueDate   DATE NULL,
    IsDone    BIT NOT NULL CONSTRAINT DF_Tasks_Done DEFAULT 0,
    SortOrder INT NOT NULL CONSTRAINT DF_Tasks_Sort DEFAULT 0
);
GO
IF OBJECT_ID(N'dbo.TimelineItems', N'U') IS NULL
CREATE TABLE dbo.TimelineItems (
    TimelineId INT IDENTITY(1,1) PRIMARY KEY,
    EventId    INT NOT NULL CONSTRAINT FK_Timeline_Events REFERENCES dbo.Events(EventId) ON DELETE CASCADE,
    TimeSlot   NVARCHAR(5)   NOT NULL CONSTRAINT DF_Timeline_Time DEFAULT '',
    Activity   NVARCHAR(200) NOT NULL,
    SortOrder  INT NOT NULL CONSTRAINT DF_Timeline_Sort DEFAULT 0
);
GO
IF OBJECT_ID(N'dbo.LayoutItems', N'U') IS NULL
CREATE TABLE dbo.LayoutItems (
    LayoutId  INT IDENTITY(1,1) PRIMARY KEY,
    EventId   INT NOT NULL CONSTRAINT FK_Layout_Events REFERENCES dbo.Events(EventId) ON DELETE CASCADE,
    ItemType  NVARCHAR(20) NOT NULL,
    Label     NVARCHAR(100) NOT NULL,
    PosX      FLOAT NOT NULL,
    PosY      FLOAT NOT NULL,
    Seats     INT NOT NULL CONSTRAINT DF_Layout_Seats DEFAULT 0,
    Scale     FLOAT NOT NULL CONSTRAINT DF_Layout_Scale DEFAULT 1,
    Rotation  INT NOT NULL CONSTRAINT DF_Layout_Rot DEFAULT 0,
    SortOrder INT NOT NULL CONSTRAINT DF_Layout_Sort DEFAULT 0,
    CONSTRAINT CK_Layout_Type CHECK (ItemType IN ('Stage','Table','Stall','Seating','AV Booth'))
);
GO
IF OBJECT_ID(N'dbo.AuditLog', N'U') IS NULL
CREATE TABLE dbo.AuditLog (
    AuditId   INT IDENTITY(1,1) PRIMARY KEY,
    UserId    INT NULL,
    Action    NVARCHAR(50)  NOT NULL,
    Detail    NVARCHAR(300) NOT NULL CONSTRAINT DF_Audit_Detail DEFAULT '',
    CreatedAt DATETIME2 NOT NULL CONSTRAINT DF_Audit_Created DEFAULT SYSUTCDATETIME()
);
GO
IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE name = 'IX_Events_Owner')
    CREATE INDEX IX_Events_Owner ON dbo.Events(OwnerUserId);
GO
