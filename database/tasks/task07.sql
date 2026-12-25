-- Задание 7. GROUP BY + HAVING
USE PracticeDB;
GO
SET NOCOUNT ON;
GO
SELECT DepartmentId, COUNT(*) AS EmployeeCount FROM Employees GROUP BY DepartmentId HAVING COUNT(*) > 2;
SELECT DepartmentId, CAST(AVG(Salary) AS DECIMAL(10,2)) AS AvgSalary FROM Employees GROUP BY DepartmentId HAVING AVG(Salary) > 55000;
SELECT DepartmentId, SUM(Salary) AS TotalSalary FROM Employees GROUP BY DepartmentId HAVING SUM(Salary) > 150000;
GO
