-- Задание 6. GROUP BY
USE PracticeDB;
GO
SET NOCOUNT ON;
GO
SELECT DepartmentId, COUNT(*) AS EmployeeCount,
       CAST(AVG(Salary) AS DECIMAL(10,2)) AS AvgSalary, SUM(Salary) AS TotalSalary
FROM Employees
GROUP BY DepartmentId
ORDER BY AVG(Salary) DESC;
GO
