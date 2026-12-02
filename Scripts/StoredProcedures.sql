-- =============================================
-- DATA PERFORMANCE BENCHMARK - STORED PROCEDURES
-- =============================================
-- Run this script in SSMS against TestDB
-- BEFORE testing Technique #5 (Stored Procedure)
-- Table: Employe (EmpId, EmpName, Email, Phone, Gender, Age, Department, Designation, Salary, JoiningDate)
-- =============================================
USE TestDB;
GO

-- =============================================
-- SP 1: GET ALL EMPLOYEES (full table scan)
-- Used for READ benchmark - returns all 50,000+ rows
-- =============================================
IF OBJECT_ID('sp_GetAllEmployees', 'P') IS NOT NULL
    DROP PROCEDURE sp_GetAllEmployees;
GO

CREATE PROCEDURE sp_GetAllEmployees
AS
BEGIN
    SET NOCOUNT ON; -- Prevents row count messages (improves performance)
    SELECT EmpId, EmpName, Email, Phone, Gender, Age, Department, Designation, Salary, JoiningDate
    FROM Employe;
END
GO

-- =============================================
-- SP 2: GET TOP N EMPLOYEES (for record count testing)
-- Used to compare performance at different data sizes
-- =============================================
IF OBJECT_ID('sp_GetTopNEmployees', 'P') IS NOT NULL
    DROP PROCEDURE sp_GetTopNEmployees;
GO

CREATE PROCEDURE sp_GetTopNEmployees
    @TopN INT
AS
BEGIN
    SET NOCOUNT ON;
    SELECT TOP(@TopN) EmpId, EmpName, Email, Phone, Gender, Age, Department, Designation, Salary, JoiningDate
    FROM Employe;
END
GO

-- =============================================
-- SP 3: GET EMPLOYEE BY ID (single row lookup)
-- Uses primary key for fastest possible retrieval
-- =============================================
IF OBJECT_ID('sp_GetEmployeeById', 'P') IS NOT NULL
    DROP PROCEDURE sp_GetEmployeeById;
GO

CREATE PROCEDURE sp_GetEmployeeById
    @EmpId INT
AS
BEGIN
    SET NOCOUNT ON;
    SELECT EmpId, EmpName, Email, Phone, Gender, Age, Department, Designation, Salary, JoiningDate
    FROM Employe
    WHERE EmpId = @EmpId;
END
GO

-- =============================================
-- SP 4: INSERT EMPLOYEE
-- Returns the new identity (auto-generated EmpId)
-- =============================================
IF OBJECT_ID('sp_InsertEmployee', 'P') IS NOT NULL
    DROP PROCEDURE sp_InsertEmployee;
GO

CREATE PROCEDURE sp_InsertEmployee
    @EmpName     NVARCHAR(150),
    @Email       NVARCHAR(150) = NULL,
    @Phone       NVARCHAR(30)  = NULL,
    @Gender      NVARCHAR(20)  = NULL,
    @Age         INT           = NULL,
    @Department  NVARCHAR(100) = NULL,
    @Designation NVARCHAR(100) = NULL,
    @Salary      DECIMAL(18,2) = NULL,
    @JoiningDate DATETIME      = NULL
AS
BEGIN
    SET NOCOUNT ON;
    INSERT INTO Employe (EmpName, Email, Phone, Gender, Age, Department, Designation, Salary, JoiningDate)
    VALUES (@EmpName, @Email, @Phone, @Gender, @Age, @Department, @Designation, @Salary, @JoiningDate);

    SELECT SCOPE_IDENTITY(); -- Return the new auto-generated ID
END
GO

-- =============================================
-- SP 5: UPDATE EMPLOYEE
-- Updates all columns for a given EmpId
-- =============================================
IF OBJECT_ID('sp_UpdateEmployee', 'P') IS NOT NULL
    DROP PROCEDURE sp_UpdateEmployee;
GO

CREATE PROCEDURE sp_UpdateEmployee
    @EmpId       INT,
    @EmpName     NVARCHAR(150),
    @Email       NVARCHAR(150) = NULL,
    @Phone       NVARCHAR(30)  = NULL,
    @Gender      NVARCHAR(20)  = NULL,
    @Age         INT           = NULL,
    @Department  NVARCHAR(100) = NULL,
    @Designation NVARCHAR(100) = NULL,
    @Salary      DECIMAL(18,2) = NULL,
    @JoiningDate DATETIME      = NULL
AS
BEGIN
    SET NOCOUNT ON;
    UPDATE Employe
    SET EmpName     = @EmpName,
        Email       = @Email,
        Phone       = @Phone,
        Gender      = @Gender,
        Age         = @Age,
        Department  = @Department,
        Designation = @Designation,
        Salary      = @Salary,
        JoiningDate = @JoiningDate
    WHERE EmpId = @EmpId;
END
GO

-- =============================================
-- SP 6: DELETE EMPLOYEE
-- Deletes a single row by primary key
-- =============================================
IF OBJECT_ID('sp_DeleteEmployee', 'P') IS NOT NULL
    DROP PROCEDURE sp_DeleteEmployee;
GO

CREATE PROCEDURE sp_DeleteEmployee
    @EmpId INT
AS
BEGIN
    SET NOCOUNT ON;
    DELETE FROM Employe WHERE EmpId = @EmpId;
END
GO

PRINT 'All 6 stored procedures created successfully in TestDB!';
PRINT 'Procedures: sp_GetAllEmployees, sp_GetTopNEmployees, sp_GetEmployeeById, sp_InsertEmployee, sp_UpdateEmployee, sp_DeleteEmployee';
GO
