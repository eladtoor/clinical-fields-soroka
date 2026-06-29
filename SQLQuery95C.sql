USE [ClinicalFieldAssignment]
GO
/****** Object:  Table [dbo].[luStudentInstitute]    Script Date: 16/06/2026 14:02:30 ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
DROP TABLE IF EXISTS [dbo].[luStudentInstitute]
GO
CREATE TABLE [dbo].[luStudentInstitute](
	[StudentInstituteID] [int] IDENTITY(1,1) NOT NULL,
	[SectorCode] [varchar](5) NOT NULL,
	[StudentInstituteDesc] [nvarchar](100) NOT NULL,
	[IsDeleted] [bit] NULL,
PRIMARY KEY CLUSTERED
(
	[StudentInstituteID] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
) ON [PRIMARY]
GO
/****** Object:  Table [dbo].[luUnit]    Script Date: 16/06/2026 14:02:30 ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
DROP TABLE IF EXISTS [dbo].[luUnit]
GO
CREATE TABLE [dbo].[luUnit](
	[UnitID] [varchar](10) NOT NULL,
	[SectorCode] [varchar](5) NOT NULL,
	[DefaultStudentCount] [tinyint] NULL,
	[IsDeleted] [bit] NULL,
 CONSTRAINT [PK_luUnit] PRIMARY KEY CLUSTERED 
(
	[UnitID] ASC,
	[SectorCode] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
) ON [PRIMARY]
GO
/****** Object:  Table [dbo].[tblAdmin]    Script Date: 16/06/2026 14:02:30 ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
DROP TABLE IF EXISTS [dbo].[tblAdmin]
GO
CREATE TABLE [dbo].[tblAdmin](
	[UserName] [varchar](10) NOT NULL,
	[SectorCode] [varchar](5) NULL,
 CONSTRAINT [PK_tblAdmin] PRIMARY KEY CLUSTERED 
(
	[UserName] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
) ON [PRIMARY]
GO
/****** Object:  Table [dbo].[tblCoordinator]    Script Date: 16/06/2026 14:02:30 ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
DROP TABLE IF EXISTS [dbo].[tblCoordinator]
GO
CREATE TABLE [dbo].[tblCoordinator](
	[CoordinatorPERNR] [varchar](10) NOT NULL,
	[UnitID] [varchar](10) NOT NULL,
	[SectorCode] [varchar](5) NOT NULL,
	[FromDate] [datetime2](0) NOT NULL,
	[ToDate] [datetime2](0) NULL,
 CONSTRAINT [PK_tblCoordinator] PRIMARY KEY CLUSTERED 
(
	[CoordinatorPERNR] ASC,
	[UnitID] ASC,
	[SectorCode] ASC,
	[FromDate] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
) ON [PRIMARY]
GO
/****** Object:  Table [dbo].[tblPermission]    Script Date: 16/06/2026 14:02:30 ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
DROP TABLE IF EXISTS [dbo].[tblPermission]
GO
CREATE TABLE [dbo].[tblPermission](
	[PERNR] [varchar](10) NOT NULL,
	[SectorCode] [varchar](5) NOT NULL,
 CONSTRAINT [PK_luPermission] PRIMARY KEY CLUSTERED 
(
	[PERNR] ASC,
	[SectorCode] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
) ON [PRIMARY]
GO
/****** Object:  Table [dbo].[tblSchedule]    Script Date: 16/06/2026 14:02:30 ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
DROP TABLE IF EXISTS [dbo].[tblSchedule]
GO
CREATE TABLE [dbo].[tblSchedule](
	[ScheduleID] [int] NOT NULL,
	[Year] [smallint] NOT NULL,
	[WeekNo] [tinyint] NOT NULL,
	[SectorCode] [varchar](5) NOT NULL,
	[StartDate] [datetime2](0) NULL,
	[IsDeleted] [bit] NULL,
 CONSTRAINT [PK_tblYear] PRIMARY KEY CLUSTERED 
(
	[ScheduleID] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
) ON [PRIMARY]
GO
/****** Object:  Table [dbo].[tblStudent]    Script Date: 16/06/2026 14:02:30 ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
DROP TABLE IF EXISTS [dbo].[tblStudent]
GO
CREATE TABLE [dbo].[tblStudent](
	[StudentID] [int] IDENTITY(1,1) NOT NULL,
	[SectorCode] [varchar](5) NOT NULL,
	[IDCard] [varchar](20) NULL,
	[FirstName] [nvarchar](50) NULL,
	[LastName] [nvarchar](50) NULL,
	[CreateDate] [datetime2](0) NULL,
	[Email] [varchar](50) NULL,
	[Phone] [varchar](20) NULL,
	[StudentInstituteID] [int] NULL,
	[Remarks] [nvarchar](1000) NULL,
	[SchoolYear] [tinyint] NULL,
	[Gender] [tinyint] NULL,
	[OriginalCity] [nvarchar](100) NULL,
PRIMARY KEY CLUSTERED 
(
	[StudentID] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
) ON [PRIMARY]
GO
/****** Object:  Table [dbo].[tblStudentAssignment]    Script Date: 16/06/2026 14:02:30 ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
DROP TABLE IF EXISTS [dbo].[tblStudentAssignment]
GO
CREATE TABLE [dbo].[tblStudentAssignment](
	[StudentID] [int] NOT NULL,
	[WeekID] [int] NOT NULL,
 CONSTRAINT [PK_tblStudentAssignment] PRIMARY KEY CLUSTERED 
(
	[StudentID] ASC,
	[WeekID] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
) ON [PRIMARY]
GO
/****** Object:  Table [dbo].[tblWeek]    Script Date: 16/06/2026 14:02:30 ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
DROP TABLE IF EXISTS [dbo].[tblWeek]
GO
CREATE TABLE [dbo].[tblWeek](
	[WeekID] [int] NOT NULL,
	[ScheduleID] [int] NOT NULL,
	[UnitID] [varchar](10) NOT NULL,
	[StudentCount] [int] NULL,
	[IsDeleted] [bit] NULL,
 CONSTRAINT [PK_tblWeek_1] PRIMARY KEY CLUSTERED 
(
	[WeekID] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
) ON [PRIMARY]
GO
ALTER TABLE [dbo].[tblStudent]  WITH CHECK ADD  CONSTRAINT [CK_tblStudent_SchoolYear] CHECK  (([SchoolYear]>=(3) AND [SchoolYear]<=(8)))
GO
ALTER TABLE [dbo].[tblStudent] CHECK CONSTRAINT [CK_tblStudent_SchoolYear]
GO
/****** Object:  StoredProcedure [dbo].[spAdmin]    Script Date: 16/06/2026 14:02:30 ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
-- =============================================
-- Author:		VadimPol
-- Create date: 15/06/2026
-- Description: spAdmin 'Vadimpol'
-- =============================================
CREATE OR ALTER PROCEDURE [dbo].[spAdmin] @UserName VARCHAR(10)
AS
BEGIN
    SET NOCOUNT ON;

    SELECT SectorCode
    FROM tblAdmin
    WHERE UserName = @UserName;
END;
GO
/****** Object:  StoredProcedure [dbo].[spAnnualOccupancyReportGet]    Script Date: 16/06/2026 14:02:30 ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO

CREATE OR ALTER PROCEDURE [dbo].[spAnnualOccupancyReportGet]
    @SectorCode VARCHAR(5),
    @DivisionID INT,
    @Year SMALLINT,
    @StudentInstituteID INT = NULL
AS
BEGIN
    SET NOCOUNT ON;

    ;WITH Units AS (
        SELECT
            xu.UnitID,
            xu.UnitName,
            u.DefaultStudentCount
        FROM dbo.xvUnits xu
        INNER JOIN dbo.luUnit u
            ON u.UnitID = xu.UnitID AND u.SectorCode = @SectorCode
        WHERE xu.DivisionID = @DivisionID
          AND ISNULL(u.IsDeleted, 0) = 0
    ),
    WeeksNumbered AS (
        SELECT
            s.ScheduleID,
            s.WeekNo,
            s.StartDate,
            MONTH(s.StartDate) AS MonthNum,
            ROW_NUMBER() OVER (PARTITION BY MONTH(s.StartDate) ORDER BY s.StartDate) AS WeekInMonth,
            ISNULL(s.IsDeleted, 0) AS ScheduleLocked
        FROM dbo.tblSchedule s
        WHERE s.SectorCode = @SectorCode
          AND s.[Year] = @Year
    ),
    ActiveAssignments AS (
        SELECT w.UnitID, sa.StudentID
        FROM dbo.tblStudentAssignment sa
        INNER JOIN dbo.tblWeek w
            ON w.WeekID = sa.WeekID
        INNER JOIN dbo.tblSchedule s
            ON s.ScheduleID = w.ScheduleID
        WHERE s.SectorCode = @SectorCode
          AND s.[Year] = @Year
          AND ISNULL(s.IsDeleted, 0) = 0
          AND ISNULL(w.IsDeleted, 0) = 0
          AND (@StudentInstituteID IS NULL
               OR EXISTS (
                    SELECT 1 FROM dbo.tblStudent st
                    WHERE st.StudentID = sa.StudentID
                      AND st.SectorCode = @SectorCode
                      AND st.StudentInstituteID = @StudentInstituteID
               ))
    ),
    UnitUnique AS (
        SELECT aa.UnitID, COUNT(DISTINCT aa.StudentID) AS UniqueStudentCount
        FROM ActiveAssignments aa
        INNER JOIN Units un ON un.UnitID = aa.UnitID
        GROUP BY aa.UnitID
    ),
    DivisionUnique AS (
        SELECT COUNT(DISTINCT aa.StudentID) AS DivisionUniqueStudentCount
        FROM ActiveAssignments aa
        INNER JOIN Units un ON un.UnitID = aa.UnitID
    )
    SELECT
        un.UnitID,
        un.UnitName,
        wn.WeekNo,
        wn.StartDate,
        CAST(wn.MonthNum AS TINYINT) AS MonthNum,
        CAST(wn.WeekInMonth AS TINYINT) AS WeekInMonth,
        ISNULL(alloc.AssignedCount, 0) AS AssignedCount,
        CAST(ISNULL(COALESCE(w.StudentCount, un.DefaultStudentCount), 0) AS INT) AS Capacity,
        CAST(CASE WHEN wn.ScheduleLocked = 1 OR ISNULL(w.IsDeleted, 0) = 1
                  THEN 1 ELSE 0 END AS BIT) AS IsLocked,
        ISNULL(uu.UniqueStudentCount, 0) AS UniqueStudentCount,
        du.DivisionUniqueStudentCount AS DivisionUniqueStudentCount
    FROM Units un
    CROSS JOIN WeeksNumbered wn
    CROSS JOIN DivisionUnique du
    LEFT JOIN dbo.tblWeek w
        ON w.ScheduleID = wn.ScheduleID AND w.UnitID = un.UnitID
    LEFT JOIN UnitUnique uu
        ON uu.UnitID = un.UnitID
    LEFT JOIN (
        SELECT sa.WeekID, COUNT(*) AS AssignedCount
        FROM dbo.tblStudentAssignment sa
        WHERE @StudentInstituteID IS NULL
           OR EXISTS (
                SELECT 1 FROM dbo.tblStudent st
                WHERE st.StudentID = sa.StudentID
                  AND st.SectorCode = @SectorCode
                  AND st.StudentInstituteID = @StudentInstituteID
           )
        GROUP BY sa.WeekID
    ) alloc ON alloc.WeekID = w.WeekID
    ORDER BY un.UnitName, wn.WeekNo
END

GO
/****** Object:  StoredProcedure [dbo].[spAnnualOccupancyReportGetCoordinators]    Script Date: 16/06/2026 14:02:30 ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO

CREATE OR ALTER PROCEDURE [dbo].[spAnnualOccupancyReportGetCoordinators]
    @SectorCode VARCHAR(5),
    @Year SMALLINT
AS
BEGIN
    SET NOCOUNT ON;

    SELECT
        c.UnitID,
        LTRIM(RTRIM(CONCAT(e.FirstName, N' ', e.LastName))) AS CoordinatorName,
        c.FromDate,
        c.ToDate
    FROM dbo.tblCoordinator c
    LEFT JOIN dbo.xvEmployee e
        ON c.CoordinatorPERNR = e.PERNR
    WHERE c.SectorCode = @SectorCode
      AND (c.FromDate IS NULL OR c.FromDate <= DATEFROMPARTS(@Year, 12, 31))
      AND (c.ToDate IS NULL OR c.ToDate >= DATEFROMPARTS(@Year, 1, 1))
    ORDER BY c.UnitID, c.FromDate
END

GO
/****** Object:  StoredProcedure [dbo].[spCoordinatorDelete]    Script Date: 16/06/2026 14:02:30 ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO

CREATE OR ALTER PROCEDURE [dbo].[spCoordinatorDelete]
    @UnitID VARCHAR(10),
    @SectorCode VARCHAR(5),
    @CoordinatorPERNR VARCHAR(10),
    @FromDate DATETIME2(0)
AS
BEGIN
    SET NOCOUNT ON;

    DELETE FROM dbo.tblCoordinator
    WHERE UnitID = @UnitID
      AND SectorCode = @SectorCode
      AND CoordinatorPERNR = @CoordinatorPERNR
      AND FromDate = @FromDate
END
GO
/****** Object:  StoredProcedure [dbo].[spCoordinatorGetAll]    Script Date: 16/06/2026 14:02:30 ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO

CREATE OR ALTER PROCEDURE [dbo].[spCoordinatorGetAll]
    @SectorCode VARCHAR(5)

AS
BEGIN
    SET NOCOUNT ON;

    SELECT
        c.UnitID,
        c.SectorCode,
        c.CoordinatorPERNR,
        e.FirstName AS CoordinatorFirstName,
        e.LastName AS CoordinatorLastName,
        c.FromDate,
        c.ToDate
    FROM dbo.tblCoordinator c
    LEFT JOIN dbo.xvEmployee e
        ON c.CoordinatorPERNR = e.PERNR
    WHERE c.SectorCode = @SectorCode
    ORDER BY c.UnitID, c.CoordinatorPERNR
END
GO
/****** Object:  StoredProcedure [dbo].[spCoordinatorGetByUnitID]    Script Date: 16/06/2026 14:02:30 ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO

CREATE OR ALTER PROCEDURE [dbo].[spCoordinatorGetByUnitID]
    @UnitID VARCHAR(10),
    @SectorCode VARCHAR(5)
AS
BEGIN
    SET NOCOUNT ON;

    SELECT
        c.UnitID,
        c.SectorCode,
        c.CoordinatorPERNR,
        e.FirstName AS CoordinatorFirstName,
        e.LastName AS CoordinatorLastName,
        c.FromDate,
        c.ToDate
    FROM dbo.tblCoordinator c
    LEFT JOIN dbo.xvEmployee e
        ON c.CoordinatorPERNR = e.PERNR
    WHERE c.UnitID = @UnitID
      AND c.SectorCode = @SectorCode
      AND (c.FromDate IS NULL OR c.FromDate <= GETDATE())
      AND (c.ToDate IS NULL OR c.ToDate >= GETDATE())
    ORDER BY c.CoordinatorPERNR
END
GO
/****** Object:  StoredProcedure [dbo].[spCoordinatorInsert]    Script Date: 16/06/2026 14:02:30 ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO

CREATE OR ALTER PROCEDURE [dbo].[spCoordinatorInsert]
    @UnitID VARCHAR(10),
    @SectorCode VARCHAR(5),
    @CoordinatorPERNR VARCHAR(10),
    @FromDate DATETIME2(0) = NULL,
    @ToDate DATETIME2(0) = NULL
AS
BEGIN
    SET NOCOUNT ON;

    IF EXISTS (
        SELECT 1 FROM dbo.tblCoordinator
        WHERE UnitID = @UnitID
          AND SectorCode = @SectorCode
          AND CoordinatorPERNR = @CoordinatorPERNR
          AND ToDate IS NULL
    )
    BEGIN
        ;THROW 50001, N'לא ניתן להוסיף טווח תאריכים חדש כאשר קיים טווח פתוח (ללא תאריך סיום)', 1;
    END

    INSERT INTO dbo.tblCoordinator
    (UnitID, SectorCode, CoordinatorPERNR, FromDate, ToDate)
    VALUES
    (@UnitID, @SectorCode, @CoordinatorPERNR, @FromDate, @ToDate)
END
GO
/****** Object:  StoredProcedure [dbo].[spCoordinatorUpdate]    Script Date: 16/06/2026 14:02:30 ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO

CREATE OR ALTER PROCEDURE [dbo].[spCoordinatorUpdate]
    @UnitID VARCHAR(10),
    @SectorCode VARCHAR(5),
    @CoordinatorPERNR VARCHAR(10),
    @OldCoordinatorPERNR VARCHAR(10),
    @FromDate DATETIME2(0) = NULL,
    @ToDate DATETIME2(0) = NULL,
    @OldFromDate DATETIME2(0)
AS
BEGIN
    SET NOCOUNT ON;

    UPDATE dbo.tblCoordinator
    SET
        CoordinatorPERNR = @CoordinatorPERNR,
        FromDate = @FromDate,
        ToDate = @ToDate
    WHERE UnitID = @UnitID
      AND SectorCode = @SectorCode
      AND CoordinatorPERNR = @OldCoordinatorPERNR
      AND FromDate = @OldFromDate
END
GO
/****** Object:  StoredProcedure [dbo].[spDivisionalReportGet]    Script Date: 16/06/2026 14:02:30 ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO

CREATE OR ALTER PROCEDURE [dbo].[spDivisionalReportGet]
    @SectorCode VARCHAR(5),
    @DivisionID INT,
    @Year SMALLINT,
    @StudentInstituteID INT = NULL
AS
BEGIN
    SET NOCOUNT ON;

    ;WITH WeeksNumbered AS (
        SELECT
            s.ScheduleID,
            s.StartDate,
            MONTH(s.StartDate) AS MonthNum,
            ROW_NUMBER() OVER (PARTITION BY MONTH(s.StartDate) ORDER BY s.StartDate) AS WeekInMonth
        FROM dbo.tblSchedule s
        WHERE s.SectorCode = @SectorCode
          AND s.[Year] = @Year
    )
    SELECT
        wn.MonthNum,
        CAST(wn.WeekInMonth AS TINYINT) AS WeekInMonth,
        wn.StartDate,
        w.UnitID,
        xu.UnitName,
        st.StudentID,
        st.IDCard,
        st.FirstName,
        st.LastName,
        st.SchoolYear,
        so.StudentInstituteDesc
    FROM WeeksNumbered wn
    INNER JOIN dbo.tblWeek w ON w.ScheduleID = wn.ScheduleID
    INNER JOIN dbo.xvUnits xu ON w.UnitID = xu.UnitID AND xu.DivisionID = @DivisionID
    LEFT JOIN dbo.tblStudentAssignment sa ON sa.WeekID = w.WeekID
    LEFT JOIN dbo.tblStudent st ON sa.StudentID = st.StudentID AND st.SectorCode = @SectorCode
        AND (@StudentInstituteID IS NULL OR st.StudentInstituteID = @StudentInstituteID)
    LEFT JOIN dbo.luStudentInstitute so ON st.StudentInstituteID = so.StudentInstituteID AND st.SectorCode = so.SectorCode
    ORDER BY wn.MonthNum, xu.UnitName, wn.WeekInMonth, st.LastName, st.FirstName
END

GO
/****** Object:  StoredProcedure [dbo].[spDivisionGetAll]    Script Date: 16/06/2026 14:02:30 ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO

-- =============================================
-- spDivisionGetAll
-- Get all divisions for the dropdown
-- =============================================
CREATE OR ALTER PROCEDURE [dbo].[spDivisionGetAll]
@SectorCode VARCHAR(5)
AS
BEGIN
    SET NOCOUNT ON;

    SELECT DivisionID, DivisionDesc
    FROM dbo.xvDivision
    WHERE SectorCode = @SectorCode
    ORDER BY DivisionDesc
END
GO
/****** Object:  StoredProcedure [dbo].[spEmployeeGetAll]    Script Date: 16/06/2026 14:02:30 ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER OFF
GO

CREATE OR ALTER PROCEDURE [dbo].[spEmployeeGetAll]
AS
BEGIN
    SET NOCOUNT ON;

    SELECT
        PERNR,
        FirstName,
        LastName
    FROM dbo.xvEmployee
    ORDER BY LastName, FirstName
END

GO
/****** Object:  StoredProcedure [dbo].[spScheduleGetCurrentWeekNo]    Script Date: 16/06/2026 14:02:30 ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO

CREATE OR ALTER PROCEDURE [dbo].[spScheduleGetCurrentWeekNo]
    @SectorCode VARCHAR(5)
AS
BEGIN
    SET NOCOUNT ON;

    DECLARE @Today DATE = CAST(GETDATE() AS DATE)

    -- Exact match: today falls within a week's 7-day range
    SELECT TOP 1 s.Year, s.WeekNo, CAST(MONTH(s.StartDate) AS TINYINT) AS MonthNo
    FROM dbo.tblSchedule s
    WHERE s.SectorCode = @SectorCode
      AND @Today >= s.StartDate
      AND @Today < DATEADD(DAY, 7, s.StartDate)

    IF @@ROWCOUNT = 0
    BEGIN
        -- Fallback: most recent past week
        SELECT TOP 1 s.Year, s.WeekNo, CAST(MONTH(s.StartDate) AS TINYINT) AS MonthNo
        FROM dbo.tblSchedule s
        WHERE s.SectorCode = @SectorCode
          AND s.StartDate <= @Today
        ORDER BY s.StartDate DESC
    END
END

GO
/****** Object:  StoredProcedure [dbo].[spScheduleGetMonths]    Script Date: 16/06/2026 14:02:30 ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO

CREATE OR ALTER PROCEDURE [dbo].[spScheduleGetMonths]
    @SectorCode VARCHAR(5),
    @Year SMALLINT
AS
BEGIN
    SET NOCOUNT ON;

    SELECT DISTINCT CAST(MONTH(s.StartDate) AS TINYINT) AS MonthNo
    FROM dbo.tblSchedule s
    WHERE s.SectorCode = @SectorCode
      AND s.Year = @Year
      AND s.StartDate IS NOT NULL
    ORDER BY MonthNo ASC
END
GO
/****** Object:  StoredProcedure [dbo].[spScheduleGetWeeks]    Script Date: 16/06/2026 14:02:30 ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO

CREATE OR ALTER PROCEDURE [dbo].[spScheduleGetWeeks]
    @SectorCode VARCHAR(5),
    @Year SMALLINT,
    @FromMonth TINYINT
AS
BEGIN
    SET NOCOUNT ON;

    SELECT
        s.ScheduleID,
        s.Year,
        s.WeekNo,
        s.SectorCode,
        s.StartDate,
        s.IsDeleted,
        CAST(CASE
            WHEN EXISTS (
                SELECT 1
                FROM dbo.tblStudentAssignment sa
                INNER JOIN dbo.tblWeek w ON sa.WeekID = w.WeekID
                WHERE w.ScheduleID = s.ScheduleID
            ) THEN 1
            ELSE 0
        END AS BIT) AS HasAssignedStudents
    FROM dbo.tblSchedule s
    WHERE s.SectorCode = @SectorCode
      AND s.Year = @Year
      AND MONTH(s.StartDate) >= @FromMonth
    ORDER BY s.WeekNo ASC
END
GO
/****** Object:  StoredProcedure [dbo].[spScheduleGetYears]    Script Date: 16/06/2026 14:02:30 ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO

CREATE OR ALTER PROCEDURE [dbo].[spScheduleGetYears]
    @SectorCode VARCHAR(5)
AS
BEGIN
    SET NOCOUNT ON;

    SELECT DISTINCT s.Year
    FROM dbo.tblSchedule s
    WHERE s.SectorCode = @SectorCode
    ORDER BY s.Year DESC
END

GO
/****** Object:  StoredProcedure [dbo].[spScheduleInsertYear]    Script Date: 16/06/2026 14:02:30 ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO

CREATE OR ALTER PROCEDURE [dbo].[spScheduleInsertYear]
    @Year SMALLINT,
    @SectorCode VARCHAR(5)
AS
BEGIN
    SET NOCOUNT ON;
    SET DATEFIRST 7; -- Sunday = 1

    -- Find the first Sunday of the year
    DECLARE @Jan1 DATE = DATEFROMPARTS(@Year, 1, 1)
    DECLARE @DayOfWeek INT = DATEPART(WEEKDAY, @Jan1)
    DECLARE @FirstSunday DATE = DATEADD(DAY, (8 - @DayOfWeek) % 7, @Jan1)

    DECLARE @LastDayOfYear DATE = DATEFROMPARTS(@Year, 12, 31)

    -- Get max existing ScheduleID to continue from
    DECLARE @MaxID INT = ISNULL((SELECT MAX(ScheduleID) FROM tblSchedule), 0)

    ;WITH Weeks AS (
        SELECT @FirstSunday AS StartDate, 1 AS WeekNo
        UNION ALL
        SELECT DATEADD(DAY, 7, StartDate), WeekNo + 1
        FROM Weeks
        WHERE DATEADD(DAY, 7, StartDate) <= @LastDayOfYear
    )
    INSERT INTO tblSchedule (ScheduleID, [Year], WeekNo, SectorCode, StartDate, IsDeleted)
    SELECT @MaxID + ROW_NUMBER() OVER (ORDER BY WeekNo),
           @Year,
           WeekNo,
           @SectorCode,
           StartDate,
           0
    FROM Weeks
    WHERE DATEADD(DAY, 4, StartDate) <= @LastDayOfYear
    OPTION (MAXRECURSION 54)
END

GO
/****** Object:  StoredProcedure [dbo].[spScheduleToggleLock]    Script Date: 16/06/2026 14:02:30 ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO

CREATE OR ALTER PROCEDURE [dbo].[spScheduleToggleLock]
    @ScheduleID INT
AS
BEGIN
    SET NOCOUNT ON;

    -- Prevent toggling if students are assigned
    IF EXISTS (
        SELECT 1
        FROM dbo.tblStudentAssignment sa
        INNER JOIN dbo.tblWeek w ON sa.WeekID = w.WeekID
        WHERE w.ScheduleID = @ScheduleID
    )
    BEGIN
        RAISERROR(N'לא ניתן לשנות נעילה - שובצו סטודנטים לשבוע זה', 16, 1)
        RETURN
    END

    UPDATE dbo.tblSchedule
    SET IsDeleted = CASE
        WHEN IsDeleted = 1 THEN 0
        ELSE 1
    END
    WHERE ScheduleID = @ScheduleID
END
GO
/****** Object:  StoredProcedure [dbo].[spStudentAssignmentAllocate]    Script Date: 16/06/2026 14:02:30 ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO

-- =============================================
-- spStudentAssignmentAllocate
-- Allocate a student to a cell
-- =============================================
CREATE OR ALTER PROCEDURE [dbo].[spStudentAssignmentAllocate]
    @WeekID INT,
    @StudentID INT
AS
BEGIN
    SET NOCOUNT ON;

    -- Already assigned to this week (any unit in same schedule): silently skip
    DECLARE @ScheduleID INT
    SELECT @ScheduleID = ScheduleID FROM dbo.tblWeek WHERE WeekID = @WeekID

    IF EXISTS (
        SELECT 1 FROM dbo.tblStudentAssignment sa
        INNER JOIN dbo.tblWeek w ON sa.WeekID = w.WeekID
        WHERE w.ScheduleID = @ScheduleID AND sa.StudentID = @StudentID
    )
        RETURN

    -- Capacity check
    DECLARE @MaxStudents TINYINT
    DECLARE @CurrentCount INT

    SELECT @MaxStudents = w.StudentCount
    FROM dbo.tblWeek w
    WHERE w.WeekID = @WeekID

    SELECT @CurrentCount = COUNT(*)
    FROM dbo.tblStudentAssignment
    WHERE WeekID = @WeekID

    IF @CurrentCount >= @MaxStudents
    BEGIN
        RAISERROR(N'לא ניתן לשבץ - התא הגיע למקסימום הסטודנטים המותר', 16, 1)
        RETURN
    END

    INSERT INTO dbo.tblStudentAssignment (WeekID, StudentID)
    VALUES (@WeekID, @StudentID)
END

GO
/****** Object:  StoredProcedure [dbo].[spStudentAssignmentDeallocate]    Script Date: 16/06/2026 14:02:30 ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO

-- =============================================
-- spStudentAssignmentDeallocate
-- Remove a student from a cell
-- =============================================
CREATE OR ALTER PROCEDURE [dbo].[spStudentAssignmentDeallocate]
    @WeekID INT,
    @StudentID INT
AS
BEGIN
    SET NOCOUNT ON;

    DELETE FROM dbo.tblStudentAssignment
    WHERE WeekID = @WeekID AND StudentID = @StudentID
END

GO
/****** Object:  StoredProcedure [dbo].[spStudentAssignmentDeallocateAll]    Script Date: 16/06/2026 14:02:30 ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO

-- =============================================
-- spStudentAssignmentDeallocateAll
-- Remove all students from a cell
-- =============================================
CREATE OR ALTER PROCEDURE [dbo].[spStudentAssignmentDeallocateAll]
    @WeekID INT
AS
BEGIN
    SET NOCOUNT ON;

    DELETE FROM dbo.tblStudentAssignment
    WHERE WeekID = @WeekID
END

GO
/****** Object:  StoredProcedure [dbo].[spStudentAssignmentGetAllocated]    Script Date: 16/06/2026 14:02:30 ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO

-- =============================================
-- spStudentAssignmentGetAllocated
-- Students currently allocated to a specific cell (WeekID = unit + week)
-- =============================================
CREATE OR ALTER PROCEDURE [dbo].[spStudentAssignmentGetAllocated]
    @WeekID INT
AS
BEGIN
    SET NOCOUNT ON;

    SELECT
        sw.StudentID,
        st.FirstName,
        st.LastName,
        st.IDCard,
        st.SchoolYear,
        o.StudentInstituteDesc
    FROM dbo.tblStudentAssignment sw
    INNER JOIN dbo.tblStudent st ON sw.StudentID = st.StudentID
    LEFT JOIN dbo.luStudentInstitute o ON st.StudentInstituteID = o.StudentInstituteID
    WHERE sw.WeekID = @WeekID
    ORDER BY st.LastName, st.FirstName
END

GO
/****** Object:  StoredProcedure [dbo].[spStudentAssignmentGetAllStudents]    Script Date: 16/06/2026 14:02:30 ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO

-- =============================================
-- spStudentAssignmentGetAllStudents
-- All students for the pre-selection panel
-- =============================================
CREATE OR ALTER PROCEDURE [dbo].[spStudentAssignmentGetAllStudents]
    @SectorCode VARCHAR(5)
AS
BEGIN
    SET NOCOUNT ON;

    SELECT st.StudentID, st.FirstName, st.LastName, st.IDCard, st.SchoolYear,
           o.StudentInstituteDesc
    FROM dbo.tblStudent st
    LEFT JOIN dbo.luStudentInstitute o ON st.StudentInstituteID = o.StudentInstituteID
    WHERE st.SectorCode = @SectorCode
    ORDER BY st.LastName, st.FirstName
END

GO
/****** Object:  StoredProcedure [dbo].[spStudentAssignmentGetAvailable]    Script Date: 16/06/2026 14:02:30 ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO

-- =============================================
-- spStudentAssignmentGetAvailable
-- Students available for a week (not allocated in any unit that week)
-- =============================================
CREATE OR ALTER PROCEDURE [dbo].[spStudentAssignmentGetAvailable]
    @SectorCode VARCHAR(5),
    @ScheduleID INT
AS
BEGIN
    SET NOCOUNT ON;

    SELECT
        st.StudentID,
        st.FirstName,
        st.LastName,
        st.IDCard,
        st.SchoolYear,
        o.StudentInstituteDesc
    FROM dbo.tblStudent st
    LEFT JOIN dbo.luStudentInstitute o ON st.StudentInstituteID = o.StudentInstituteID
    WHERE st.SectorCode = @SectorCode
      AND st.StudentID NOT IN (
          SELECT sw.StudentID
          FROM dbo.tblStudentAssignment sw
          INNER JOIN dbo.tblWeek w ON sw.WeekID = w.WeekID
          WHERE w.ScheduleID = @ScheduleID
      )
    ORDER BY st.LastName, st.FirstName
END

GO
/****** Object:  StoredProcedure [dbo].[spStudentAssignmentGetCapacity]    Script Date: 16/06/2026 14:02:30 ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO

-- =============================================
-- spStudentAssignmentGetCapacity
-- Get current allocation count and max for a cell
-- =============================================
CREATE OR ALTER PROCEDURE [dbo].[spStudentAssignmentGetCapacity]
    @WeekID INT
AS
BEGIN
    SET NOCOUNT ON;

    SELECT
        w.StudentCount AS MaxStudents,
        ISNULL(
            (SELECT COUNT(*) FROM dbo.tblStudentAssignment WHERE WeekID = @WeekID),
            0
        ) AS AllocatedCount,
        ISNULL(w.IsDeleted, 0) AS IsWeekLocked
    FROM dbo.tblWeek w
    WHERE w.WeekID = @WeekID
END

GO
/****** Object:  StoredProcedure [dbo].[spStudentAssignmentGetGrid]    Script Date: 16/06/2026 14:02:30 ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO

-- =============================================
-- spStudentAssignmentGetGrid
-- Grid data: units x weeks with allocation counts
-- Example:spStudentAssignmentGetGrid '0002', 8, 2026
-- =============================================
CREATE OR ALTER PROCEDURE [dbo].[spStudentAssignmentGetGrid]
    @SectorCode VARCHAR(5),
    @DivisionID INT,
    @Year SMALLINT,
    @Month TINYINT = 0
AS
BEGIN
    SET NOCOUNT ON;

    SELECT
        w.WeekID,
        w.UnitID,
        xu.UnitName,
        s.ScheduleID,
        s.WeekNo,
        s.StartDate,
        ISNULL(s.IsDeleted, 0) AS IsLocked,
        ISNULL(w.IsDeleted, 0) AS IsWeekLocked,
        w.StudentCount AS MaxStudents,
        ISNULL(alloc.AllocatedCount, 0) AS AllocatedCount
    FROM dbo.tblWeek w
    INNER JOIN dbo.tblSchedule s ON w.ScheduleID = s.ScheduleID
    INNER JOIN dbo.xvUnits xu ON w.UnitID = xu.UnitID
    LEFT JOIN (
        SELECT sw.WeekID, COUNT(*) AS AllocatedCount
        FROM dbo.tblStudentAssignment sw
        GROUP BY sw.WeekID
    ) alloc ON alloc.WeekID = w.WeekID
    LEFT JOIN dbo.luUnit u ON u.UnitID = xu.UnitID AND u.SectorCode = @SectorCode
    WHERE s.SectorCode = @SectorCode
      AND s.[Year] = @Year
      AND (@Month = 0 OR MONTH(s.StartDate) >= @Month)
      AND xu.DivisionID = @DivisionID
      AND (ISNULL(u.IsDeleted,0) = 0)
    ORDER BY xu.UnitName, s.WeekNo
END

GO
/****** Object:  StoredProcedure [dbo].[spStudentAssignmentGetStudentSchedules]    Script Date: 16/06/2026 14:02:30 ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO

-- =============================================
-- spStudentAssignmentGetStudentSchedules
-- All student-schedule pairs for conflict detection
-- =============================================
CREATE OR ALTER PROCEDURE [dbo].[spStudentAssignmentGetStudentSchedules]
    @SectorCode VARCHAR(5),
    @Year SMALLINT
AS
BEGIN
    SET NOCOUNT ON;

    SELECT sa.StudentID, w.ScheduleID, sa.WeekID
    FROM dbo.tblStudentAssignment sa
    INNER JOIN dbo.tblWeek w ON sa.WeekID = w.WeekID
    INNER JOIN dbo.tblSchedule s ON w.ScheduleID = s.ScheduleID
    INNER JOIN dbo.tblStudent st ON sa.StudentID = st.StudentID
    WHERE st.SectorCode = @SectorCode
      AND s.[Year] = @Year
    ORDER BY sa.StudentID, w.ScheduleID
END

GO
/****** Object:  StoredProcedure [dbo].[spStudentAssignmentGetTransferTargets]    Script Date: 16/06/2026 14:02:30 ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO

-- =============================================
-- spStudentAssignmentGetTransferTargets
-- Other units in the same schedule+division for transfer dropdown
-- =============================================
CREATE OR ALTER PROCEDURE [dbo].[spStudentAssignmentGetTransferTargets]
    @ScheduleID INT,
    @DivisionID INT,
    @ExcludeWeekID INT
AS
BEGIN
    SET NOCOUNT ON;

    SELECT
        w.WeekID,
        xu.UnitName,
        w.StudentCount AS MaxStudents,
        ISNULL(
            (SELECT COUNT(*) FROM dbo.tblStudentAssignment WHERE WeekID = w.WeekID),
            0
        ) AS AllocatedCount
    FROM dbo.tblWeek w
    INNER JOIN dbo.xvUnits xu ON w.UnitID = xu.UnitID
    WHERE w.ScheduleID = @ScheduleID
      AND xu.DivisionID = @DivisionID
      AND w.WeekID <> @ExcludeWeekID
    ORDER BY xu.UnitName
END

GO
/****** Object:  StoredProcedure [dbo].[spStudentAssignmentTransfer]    Script Date: 16/06/2026 14:02:30 ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO

-- =============================================
-- spStudentAssignmentTransfer
-- Move a student from one cell to another
-- =============================================
CREATE OR ALTER PROCEDURE [dbo].[spStudentAssignmentTransfer]
    @SourceWeekID INT,
    @TargetWeekID INT,
    @StudentID INT
AS
BEGIN
    SET NOCOUNT ON;

    -- Check student exists in source
    IF NOT EXISTS (SELECT 1 FROM dbo.tblStudentAssignment WHERE WeekID = @SourceWeekID AND StudentID = @StudentID)
        RETURN

    -- Check student not already in target
    IF EXISTS (SELECT 1 FROM dbo.tblStudentAssignment WHERE WeekID = @TargetWeekID AND StudentID = @StudentID)
    BEGIN
        RAISERROR(N'הסטודנט כבר משובץ ביחידת היעד', 16, 1)
        RETURN
    END

    -- Capacity check on target
    DECLARE @MaxStudents TINYINT
    DECLARE @CurrentCount INT

    SELECT @MaxStudents = w.StudentCount
    FROM dbo.tblWeek w
    WHERE w.WeekID = @TargetWeekID

    SELECT @CurrentCount = COUNT(*)
    FROM dbo.tblStudentAssignment
    WHERE WeekID = @TargetWeekID

    IF @CurrentCount >= @MaxStudents
    BEGIN
        RAISERROR(N'לא ניתן להעביר - יחידת היעד הגיעה למקסימום הסטודנטים המותר', 16, 1)
        RETURN
    END

    DELETE FROM dbo.tblStudentAssignment
    WHERE WeekID = @SourceWeekID AND StudentID = @StudentID

    INSERT INTO dbo.tblStudentAssignment (WeekID, StudentID)
    VALUES (@TargetWeekID, @StudentID)
END

GO
/****** Object:  StoredProcedure [dbo].[spStudentAssignmentUpdateMax]    Script Date: 16/06/2026 14:02:30 ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO

-- =============================================
-- spStudentAssignmentUpdateMax
-- Update max student count for a cell
-- =============================================
CREATE OR ALTER PROCEDURE [dbo].[spStudentAssignmentUpdateMax]
    @WeekID INT,
    @StudentCount TINYINT
AS
BEGIN
    SET NOCOUNT ON;

    UPDATE dbo.tblWeek
    SET StudentCount = @StudentCount
    WHERE WeekID = @WeekID
END

GO
/****** Object:  StoredProcedure [dbo].[spStudentDelete]    Script Date: 16/06/2026 14:02:30 ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO

CREATE OR ALTER PROCEDURE [dbo].[spStudentDelete]
    @StudentID INT
AS
BEGIN
    SET NOCOUNT ON;

    DELETE FROM dbo.tblStudent
    WHERE StudentID = @StudentID
END
GO
/****** Object:  StoredProcedure [dbo].[spStudentGetAll]    Script Date: 16/06/2026 14:02:30 ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO

-- =============================================
-- 7. Create all stored procedures
-- =============================================

CREATE OR ALTER PROCEDURE [dbo].[spStudentGetAll]
    @SectorCode VARCHAR(5)
AS
BEGIN
    SET NOCOUNT ON;

    SELECT
        s.StudentID,
        s.SectorCode,
        s.IDCard,
        s.FirstName,
        s.LastName,
        s.CreateDate,
        s.Email,
        s.Phone,
        s.SchoolYear,
        s.Remarks,
        s.StudentInstituteID,
        so.StudentInstituteDesc,
        s.Gender,
        s.OriginalCity
    FROM dbo.tblStudent s
    LEFT JOIN dbo.luStudentInstitute so
        ON s.StudentInstituteID = so.StudentInstituteID
        AND s.SectorCode = so.SectorCode
    WHERE s.SectorCode = @SectorCode
    ORDER BY s.LastName, s.FirstName
END
GO
/****** Object:  StoredProcedure [dbo].[spStudentGetByID]    Script Date: 16/06/2026 14:02:30 ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO

CREATE OR ALTER PROCEDURE [dbo].[spStudentGetByID]
    @StudentID INT
AS
BEGIN
    SET NOCOUNT ON;

    SELECT
        s.StudentID,
        s.SectorCode,
        s.IDCard,
        s.FirstName,
        s.LastName,
        s.CreateDate,
        s.Email,
        s.Phone,
        s.SchoolYear,
        s.Remarks,
        s.StudentInstituteID,
        so.StudentInstituteDesc,
        s.Gender,
        s.OriginalCity
    FROM dbo.tblStudent s
    LEFT JOIN dbo.luStudentInstitute so
        ON s.StudentInstituteID = so.StudentInstituteID
        AND s.SectorCode = so.SectorCode
    WHERE s.StudentID = @StudentID
END
GO
/****** Object:  StoredProcedure [dbo].[spStudentInsert]    Script Date: 16/06/2026 14:02:30 ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO

CREATE OR ALTER PROCEDURE [dbo].[spStudentInsert]
    @SectorCode VARCHAR(5),
    @IDCard VARCHAR(20),
    @FirstName NVARCHAR(50),
    @LastName NVARCHAR(50),
    @Email VARCHAR(50),
    @Phone VARCHAR(20),
    @SchoolYear TINYINT,
    @Remarks NVARCHAR(1000),
    @StudentInstituteID INT,
    @Gender TINYINT,
    @OriginalCity NVARCHAR(100)
AS
BEGIN
    SET NOCOUNT ON;

    INSERT INTO dbo.tblStudent
    (
        SectorCode,
        IDCard,
        FirstName,
        LastName,
        CreateDate,
        Email,
        Phone,
        SchoolYear,
        Remarks,
        StudentInstituteID,
        Gender,
        OriginalCity
    )
    VALUES
    (
        @SectorCode,
        @IDCard,
        @FirstName,
        @LastName,
        GETDATE(),
        @Email,
        @Phone,
        @SchoolYear,
        @Remarks,
        @StudentInstituteID,
        @Gender,
        @OriginalCity
    )

    SELECT SCOPE_IDENTITY() AS StudentID
END
GO
/****** Object:  StoredProcedure [dbo].[spStudentInstituteGetBySectorCode]    Script Date: 16/06/2026 14:02:30 ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO

CREATE OR ALTER PROCEDURE [dbo].[spStudentInstituteGetBySectorCode]
    @SectorCode VARCHAR(5)
AS
BEGIN
    SET NOCOUNT ON;

    SELECT
        StudentInstituteID,
        SectorCode,
        StudentInstituteDesc
    FROM dbo.luStudentInstitute
    WHERE SectorCode = @SectorCode
      AND ISNULL(IsDeleted, 0) = 0
    ORDER BY StudentInstituteDesc
END
GO
/****** Object:  StoredProcedure [dbo].[spStudentInstituteGetAll] ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO

CREATE OR ALTER PROCEDURE [dbo].[spStudentInstituteGetAll]
    @SectorCode VARCHAR(5)
AS
BEGIN
    SET NOCOUNT ON;

    SELECT
        StudentInstituteID,
        SectorCode,
        StudentInstituteDesc,
        ISNULL(IsDeleted, 0) AS IsDeleted
    FROM dbo.luStudentInstitute
    WHERE SectorCode = @SectorCode
    ORDER BY StudentInstituteDesc
END
GO
/****** Object:  StoredProcedure [dbo].[spStudentInstituteInsert] ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO

CREATE OR ALTER PROCEDURE [dbo].[spStudentInstituteInsert]
    @SectorCode VARCHAR(5),
    @StudentInstituteDesc NVARCHAR(100)
AS
BEGIN
    SET NOCOUNT ON;

    INSERT INTO dbo.luStudentInstitute (SectorCode, StudentInstituteDesc, IsDeleted)
    VALUES (@SectorCode, @StudentInstituteDesc, 0)

    SELECT SCOPE_IDENTITY() AS StudentInstituteID
END
GO
/****** Object:  StoredProcedure [dbo].[spStudentInstituteUpdate] ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO

CREATE OR ALTER PROCEDURE [dbo].[spStudentInstituteUpdate]
    @StudentInstituteID INT,
    @SectorCode VARCHAR(5),
    @StudentInstituteDesc NVARCHAR(100)
AS
BEGIN
    SET NOCOUNT ON;

    UPDATE dbo.luStudentInstitute
    SET StudentInstituteDesc = @StudentInstituteDesc
    WHERE StudentInstituteID = @StudentInstituteID
      AND SectorCode = @SectorCode
END
GO
/****** Object:  StoredProcedure [dbo].[spStudentInstituteDelete] ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO

CREATE OR ALTER PROCEDURE [dbo].[spStudentInstituteDelete]
    @StudentInstituteID INT,
    @SectorCode VARCHAR(5)
AS
BEGIN
    SET NOCOUNT ON;

    UPDATE dbo.luStudentInstitute
    SET IsDeleted = 1
    WHERE StudentInstituteID = @StudentInstituteID
      AND SectorCode = @SectorCode
END
GO
/****** Object:  StoredProcedure [dbo].[spStudentInstituteUndelete] ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO

CREATE OR ALTER PROCEDURE [dbo].[spStudentInstituteUndelete]
    @StudentInstituteID INT,
    @SectorCode VARCHAR(5)
AS
BEGIN
    SET NOCOUNT ON;

    UPDATE dbo.luStudentInstitute
    SET IsDeleted = 0
    WHERE StudentInstituteID = @StudentInstituteID
      AND SectorCode = @SectorCode
END
GO
/****** Object:  StoredProcedure [dbo].[spStudentReportGetAssignments]    Script Date: 16/06/2026 14:02:30 ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO

CREATE OR ALTER PROCEDURE [dbo].[spStudentReportGetAssignments]
    @SectorCode VARCHAR(5),
    @StudentID INT
AS
BEGIN
    SET NOCOUNT ON;

    SELECT
        s.[Year],
        s.WeekNo,
        s.StartDate,
        DATEADD(DAY, 6, s.StartDate) AS EndDate,
        w.UnitID,
        xu.UnitName,
        e.FirstName AS CoordinatorFirstName,
        e.LastName AS CoordinatorLastName
    FROM dbo.tblStudentAssignment sa
    INNER JOIN dbo.tblWeek w ON sa.WeekID = w.WeekID
    INNER JOIN dbo.tblSchedule s ON w.ScheduleID = s.ScheduleID
    INNER JOIN dbo.xvUnits xu ON w.UnitID = xu.UnitID
    OUTER APPLY (
        SELECT TOP 1 c.CoordinatorPERNR
        FROM dbo.tblCoordinator c
        WHERE c.UnitID = w.UnitID
          AND c.SectorCode = @SectorCode
          AND c.FromDate <= s.StartDate
          AND (c.ToDate IS NULL OR c.ToDate >= s.StartDate)
        ORDER BY c.FromDate DESC
    ) coord
    LEFT JOIN dbo.xvEmployee e ON coord.CoordinatorPERNR = e.PERNR
    WHERE sa.StudentID = @StudentID
      AND s.SectorCode = @SectorCode
    ORDER BY s.StartDate
END
GO
/****** Object:  StoredProcedure [dbo].[spStudentSummaryReportGetAssignments]    Script Date: 16/06/2026 14:02:30 ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO

CREATE OR ALTER PROCEDURE [dbo].[spStudentSummaryReportGetAssignments]
    @SectorCode VARCHAR(5),
    @Year SMALLINT,
    @StudentInstituteID INT = NULL
AS
BEGIN
    SET NOCOUNT ON;

    SELECT
        st.StudentID,
        st.IDCard,
        st.FirstName,
        st.LastName,
        st.Email,
        st.Phone,
        st.SchoolYear,
        so.StudentInstituteDesc,
        s.[Year],
        s.WeekNo,
        s.StartDate,
        DATEADD(DAY, 6, s.StartDate) AS EndDate,
        w.UnitID,
        xu.UnitName
    FROM dbo.tblStudentAssignment sa
    INNER JOIN dbo.tblWeek w ON sa.WeekID = w.WeekID
    INNER JOIN dbo.tblSchedule s ON w.ScheduleID = s.ScheduleID
    INNER JOIN dbo.xvUnits xu ON w.UnitID = xu.UnitID
    INNER JOIN dbo.tblStudent st ON sa.StudentID = st.StudentID
    LEFT JOIN dbo.luStudentInstitute so
        ON st.StudentInstituteID = so.StudentInstituteID
        AND st.SectorCode = so.SectorCode
    WHERE s.SectorCode = @SectorCode
      AND s.[Year] = @Year
      AND st.SectorCode = @SectorCode
      AND (@StudentInstituteID IS NULL OR st.StudentInstituteID = @StudentInstituteID)
    ORDER BY st.FirstName, st.LastName, s.StartDate
END
GO
/****** Object:  StoredProcedure [dbo].[spStudentUpdate]    Script Date: 16/06/2026 14:02:30 ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO

CREATE OR ALTER PROCEDURE [dbo].[spStudentUpdate]
    @StudentID INT,
    @SectorCode VARCHAR(5),
    @IDCard VARCHAR(20),
    @FirstName NVARCHAR(50),
    @LastName NVARCHAR(50),
    @Email VARCHAR(50),
    @Phone VARCHAR(20),
    @SchoolYear TINYINT,
    @Remarks NVARCHAR(1000),
    @StudentInstituteID INT,
    @Gender TINYINT,
    @OriginalCity NVARCHAR(100)
AS
BEGIN
    SET NOCOUNT ON;

    UPDATE dbo.tblStudent
    SET
        SectorCode = @SectorCode,
        IDCard = @IDCard,
        FirstName = @FirstName,
        LastName = @LastName,
        Email = @Email,
        Phone = @Phone,
        SchoolYear = @SchoolYear,
        Remarks = @Remarks,
        StudentInstituteID = @StudentInstituteID,
        Gender = @Gender,
        OriginalCity = @OriginalCity
    WHERE StudentID = @StudentID
END
GO
/****** Object:  StoredProcedure [dbo].[spUnitDelete]    Script Date: 16/06/2026 14:02:30 ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO

CREATE OR ALTER PROCEDURE [dbo].[spUnitDelete]
    @UnitID VARCHAR(10),
    @SectorCode VARCHAR(5)
AS
BEGIN
    SET NOCOUNT ON;

    IF EXISTS (SELECT NULL FROM dbo.luUnit WHERE UnitID = @UnitID)
    BEGIN
        UPDATE dbo.luUnit
        SET IsDeleted = 1
        WHERE UnitID = @UnitID
              AND SectorCode = @SectorCode;
    END;
    ELSE
    BEGIN
        INSERT INTO dbo.luUnit
        (
            UnitID,
            SectorCode,
            DefaultStudentCount,
            IsDeleted
        )
        VALUES
        (@UnitID, @SectorCode, NULL, 1);
    END;
END;
GO
/****** Object:  StoredProcedure [dbo].[spUnitGetAll]    Script Date: 16/06/2026 14:02:30 ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO

CREATE OR ALTER PROCEDURE [dbo].[spUnitGetAll]
    @SectorCode VARCHAR(5)
AS
BEGIN
    SET NOCOUNT ON;

    SELECT
        xv.UnitID,
        xv.UnitName,
        xv.DivisionID,
        u.DefaultStudentCount,
       -- CAST(CASE WHEN u.UnitID IS NOT NULL THEN 1 ELSE 0 END AS BIT) AS ExistsInSector,
       1 AS ExistsInSector,
        CAST(ISNULL(u.IsDeleted, 0) AS BIT) AS IsDeleted
    FROM dbo.xvUnits xv
    LEFT JOIN dbo.luUnit u
        ON xv.UnitID = u.UnitID
        AND u.SectorCode = @SectorCode
    ORDER BY xv.UnitID
END
GO
/****** Object:  StoredProcedure [dbo].[spUnitInsert]    Script Date: 16/06/2026 14:02:30 ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO

CREATE OR ALTER PROCEDURE [dbo].[spUnitInsert]
    @UnitID VARCHAR(10),
    @SectorCode VARCHAR(5),
    @DefaultStudentCount TINYINT = NULL
AS
BEGIN
    SET NOCOUNT ON;

    IF EXISTS (SELECT 1 FROM dbo.luUnit WHERE UnitID = @UnitID AND SectorCode = @SectorCode AND (IsDeleted = 0 OR IsDeleted IS NULL))
    BEGIN
        RAISERROR(N'מחלקה עם קוד זה כבר קיימת', 16, 1)
        RETURN
    END

    IF EXISTS (SELECT 1 FROM dbo.luUnit WHERE UnitID = @UnitID AND SectorCode = @SectorCode AND IsDeleted = 1)
    BEGIN
        UPDATE dbo.luUnit
        SET IsDeleted = 0,
            DefaultStudentCount = @DefaultStudentCount
        WHERE UnitID = @UnitID
          AND SectorCode = @SectorCode
    END
    ELSE
    BEGIN
        INSERT INTO dbo.luUnit
        (
            UnitID,
            SectorCode,
            DefaultStudentCount,
            IsDeleted
        )
        VALUES
        (
            @UnitID,
            @SectorCode,
            @DefaultStudentCount,
            0
        )
    END
END
GO
/****** Object:  StoredProcedure [dbo].[spUnitUndelete]    Script Date: 16/06/2026 14:02:30 ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO

CREATE OR ALTER PROCEDURE [dbo].[spUnitUndelete]
    @UnitID VARCHAR(10),
    @SectorCode VARCHAR(5)
AS
BEGIN
    SET NOCOUNT ON;

    UPDATE dbo.luUnit
    SET IsDeleted = 0
    WHERE UnitID = @UnitID
      AND SectorCode = @SectorCode
END
GO
/****** Object:  StoredProcedure [dbo].[spUnitUpdate]    Script Date: 16/06/2026 14:02:30 ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO


CREATE OR ALTER PROCEDURE [dbo].[spUnitUpdate]
    @UnitID VARCHAR(10),
    @SectorCode VARCHAR(5),
    @DefaultStudentCount TINYINT = NULL
AS
BEGIN
    SET NOCOUNT ON;

    DECLARE @OldDefault TINYINT
    SELECT @OldDefault = DefaultStudentCount
    FROM dbo.luUnit
    WHERE UnitID = @UnitID AND SectorCode = @SectorCode

    IF EXISTS (SELECT 1 FROM dbo.luUnit WHERE UnitID = @UnitID AND SectorCode = @SectorCode)
    BEGIN
        UPDATE dbo.luUnit
        SET DefaultStudentCount = @DefaultStudentCount,
            IsDeleted = 0
        WHERE UnitID = @UnitID
          AND SectorCode = @SectorCode
    END
    ELSE
    BEGIN
        INSERT INTO dbo.luUnit (UnitID, SectorCode, DefaultStudentCount, IsDeleted)
        VALUES (@UnitID, @SectorCode, @DefaultStudentCount, 0)
    END

    -- Cascade to weeks that still have the old default value
    IF @DefaultStudentCount IS NOT NULL
    BEGIN
        UPDATE w
        SET w.StudentCount = @DefaultStudentCount
        FROM dbo.tblWeek w
        INNER JOIN dbo.tblSchedule s ON w.ScheduleID = s.ScheduleID
        WHERE w.UnitID = @UnitID
          AND s.SectorCode = @SectorCode
          AND ISNULL(w.StudentCount,0) = ISNULL(@OldDefault,0)
    END
END
GO
/****** Object:  StoredProcedure [dbo].[spWeekInsertYear]    Script Date: 16/06/2026 14:02:30 ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO

--spWeekInsertYear 2026, '0002'

CREATE OR ALTER PROCEDURE [dbo].[spWeekInsertYear]
    @Year SMALLINT,
    @SectorCode VARCHAR(5)
AS
BEGIN
    SET NOCOUNT ON;

    DECLARE @MaxID INT = ISNULL((SELECT MAX(WeekID) FROM tblWeek), 0)

    INSERT INTO tblWeek (WeekID, ScheduleID, UnitID, StudentCount)
    SELECT @MaxID + ROW_NUMBER() OVER (ORDER BY s.ScheduleID, u.UnitID),
           s.ScheduleID,
           xv.UnitID,
           u.DefaultStudentCount
    FROM tblSchedule s
    CROSS JOIN xvUnits xv
    LEFT JOIN dbo.luUnit u ON xv.UnitID = u.UnitID AND u.SectorCode = @SectorCode
    WHERE s.[Year] = @Year
      AND s.SectorCode = @SectorCode
      AND ISNULL(u.IsDeleted, 0) = 0
      AND NOT EXISTS (
          SELECT 1 FROM tblWeek w
          WHERE w.ScheduleID = s.ScheduleID AND w.UnitID = u.UnitID
      )
END
GO
/****** Object:  StoredProcedure [dbo].[spWeekToggleLock]    Script Date: 16/06/2026 14:02:30 ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO

-- =============================================
-- spWeekToggleLock
-- Toggle the IsDeleted (lock) flag on tblWeek
-- =============================================
CREATE OR ALTER PROCEDURE [dbo].[spWeekToggleLock]
    @WeekID INT
AS
BEGIN
    SET NOCOUNT ON;

    UPDATE dbo.tblWeek
    SET IsDeleted = CASE WHEN IsDeleted = 1 THEN 0 ELSE 1 END
    WHERE WeekID = @WeekID
END

GO
