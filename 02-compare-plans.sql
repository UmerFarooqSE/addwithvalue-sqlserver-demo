-- AddWithValue demo: compare execution plans in SSMS
-- 1. Turn on "Include Actual Execution Plan" (Ctrl + M)
-- 2. Run this whole script
-- 3. Screenshot the two plans and the Messages tab

USE AddWithValueDemo;
GO

SET STATISTICS IO ON;
GO

-- Query 1: NVARCHAR parameter, what AddWithValue sends for a C# string
DECLARE @nv NVARCHAR(22) = N'user150000@example.com';
SELECT Id FROM dbo.Customers WHERE Email = @nv;

-- Query 2: VARCHAR parameter, what a typed parameter sends
DECLARE @v VARCHAR(100) = 'user150000@example.com';
SELECT Id FROM dbo.Customers WHERE Email = @v;
GO

SET STATISTICS IO OFF;
GO
