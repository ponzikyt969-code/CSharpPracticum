-- Задание 25. CTE
USE PracticeDB;
GO
SET NOCOUNT ON;
GO
WITH AvgSalary AS (SELECT AVG(Salary) AS Value FROM Employees)
SELECT e.EmployeeName, e.Salary
FROM Employees e CROSS JOIN AvgSalary a
WHERE e.Salary > a.Value;

WITH DeptAvg AS (SELECT DepartmentId, AVG(Salary) AS Value FROM Employees GROUP BY DepartmentId)
SELECT TOP 3 d.DepartmentName, CAST(a.Value AS DECIMAL(10,2)) AS AvgSalary
FROM DeptAvg a INNER JOIN Departments d ON d.DepartmentId = a.DepartmentId
ORDER BY a.Value DESC;
GO
