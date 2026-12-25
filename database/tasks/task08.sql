-- Задание 8. INNER JOIN
USE PracticeDB;
GO
SET NOCOUNT ON;
GO
SELECT e.EmployeeName, d.DepartmentName, e.Salary
FROM Employees e
INNER JOIN Departments d ON d.DepartmentId = e.DepartmentId
ORDER BY d.DepartmentName, e.Salary DESC;
GO
