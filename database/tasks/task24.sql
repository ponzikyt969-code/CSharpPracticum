-- Задание 24. SUM OVER и AVG OVER
USE PracticeDB;
GO
SET NOCOUNT ON;
GO
SELECT EmployeeName, DepartmentId, Salary,
       SUM(Salary) OVER (PARTITION BY DepartmentId) AS DeptTotal,
       CAST(AVG(Salary) OVER (PARTITION BY DepartmentId) AS DECIMAL(10,2)) AS DeptAvg,
       CAST(Salary - AVG(Salary) OVER (PARTITION BY DepartmentId) AS DECIMAL(10,2)) AS Diff
FROM Employees
ORDER BY DepartmentId;
SELECT DepartmentId, SUM(Salary) AS DeptTotal, CAST(AVG(Salary) AS DECIMAL(10,2)) AS DeptAvg
FROM Employees GROUP BY DepartmentId;
GO
