USE EmployeeDB;

CREATE TABLE [dbo].[Employees](
	[EmployeeID] [int] IDENTITY(1, 1) PRIMARY KEY,
	[FirstName] [nvarchar](50) NOT NULL,
	[LastName] [nvarchar](50) NOT NULL,
	[Email] [nvarchar](100) NOT NULL,
	[DateOfBirth] [date] NOT NULL,
	[Salary] [decimal](10, 0) NOT NULL
);