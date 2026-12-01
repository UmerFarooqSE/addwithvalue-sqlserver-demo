-- AddWithValue demo: setup
-- Run once in SSMS against (localdb)\MSSQLLocalDB

IF DB_ID('AddWithValueDemo') IS NULL
    CREATE DATABASE AddWithValueDemo;
GO

-- LocalDB turns AUTO_CLOSE on by default. It drops cached data and plans
-- whenever the last connection closes, which makes timings unstable.
ALTER DATABASE AddWithValueDemo SET AUTO_CLOSE OFF;
GO

USE AddWithValueDemo;
GO

DROP TABLE IF EXISTS dbo.Customers;
GO

-- Email is VARCHAR with a SQL collation, like many older databases
CREATE TABLE dbo.Customers
(
    Id       INT IDENTITY(1,1) PRIMARY KEY,
    Email    VARCHAR(100) COLLATE SQL_Latin1_General_CP1_CI_AS NOT NULL,
    FullName VARCHAR(100) NOT NULL
);
GO

-- 200,000 rows: user1@example.com ... user200000@example.com
WITH n AS
(
    SELECT TOP (200000) ROW_NUMBER() OVER (ORDER BY (SELECT NULL)) AS i
    FROM sys.all_objects a
    CROSS JOIN sys.all_objects b
)
INSERT INTO dbo.Customers (Email, FullName)
SELECT CONCAT('user', i, '@example.com'), CONCAT('Customer ', i)
FROM n;
GO

CREATE INDEX IX_Customers_Email ON dbo.Customers (Email);
GO

SELECT COUNT(*) AS TotalRows FROM dbo.Customers;
