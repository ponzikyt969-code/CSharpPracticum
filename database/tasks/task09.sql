-- Задание 9. LEFT JOIN: без проектов
USE PracticeDB;
GO
SET NOCOUNT ON;
GO
SELECT e.EmployeeId, e.EmployeeName
FROM Employees e
LEFT JOIN EmployeeProjects ep ON ep.EmployeeId = e.EmployeeId
WHERE ep.EmployeeId IS NULL;
GO
