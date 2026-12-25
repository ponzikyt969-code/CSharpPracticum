-- Задание 13. Скалярные подзапросы
USE PracticeDB;
GO
SET NOCOUNT ON;
GO
SELECT e.EmployeeName, e.Salary, e.DepartmentId,
       CAST((SELECT AVG(x.Salary) FROM Employees x WHERE x.DepartmentId = e.DepartmentId) AS DECIMAL(10,2)) AS DeptAvg,
       CAST(ROUND(e.Salary - (SELECT AVG(x.Salary) FROM Employees x WHERE x.DepartmentId = e.DepartmentId), 2) AS DECIMAL(10,2)) AS Diff
FROM Employees e;
GO
