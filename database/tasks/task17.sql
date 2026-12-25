-- Задание 17. DELETE
USE PracticeDB;
GO
SET NOCOUNT ON;
GO
DELETE FROM EmployeeProjects WHERE Hours = 0;
SELECT COUNT(*) AS Assignments FROM EmployeeProjects;
DELETE FROM EmployeeProjects WHERE EmployeeId = 8;
SELECT COUNT(*) AS Assignments FROM EmployeeProjects;
DELETE FROM Employees WHERE EmployeeId = 8;
SELECT COUNT(*) AS Employees FROM Employees;

DROP TABLE IF EXISTS EmployeesCopy;
SELECT * INTO EmployeesCopy FROM Employees;
DELETE FROM EmployeesCopy WHERE DepartmentId = 2;
SELECT COUNT(*) AS CopyAfterWhere FROM EmployeesCopy;
DELETE FROM EmployeesCopy;
SELECT COUNT(*) AS CopyAfterDeleteAll FROM EmployeesCopy;
DROP TABLE EmployeesCopy;
GO
