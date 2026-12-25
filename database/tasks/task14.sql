-- Задание 14. EXISTS / NOT EXISTS
USE PracticeDB;
GO
SET NOCOUNT ON;
GO
SELECT e.EmployeeId, e.EmployeeName FROM Employees e
WHERE EXISTS (SELECT 1 FROM EmployeeProjects ep WHERE ep.EmployeeId = e.EmployeeId);
SELECT e.EmployeeId, e.EmployeeName FROM Employees e
WHERE NOT EXISTS (SELECT 1 FROM EmployeeProjects ep WHERE ep.EmployeeId = e.EmployeeId);
GO
