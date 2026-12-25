-- Задание 5. Агрегаты
USE PracticeDB;
GO
SET NOCOUNT ON;
GO
SELECT COUNT(*) AS EmployeeCount,
       SUM(Salary) AS TotalSalary,
       CAST(ROUND(AVG(Salary), 2) AS DECIMAL(10,2)) AS AvgSalary,
       MIN(Salary) AS MinSalary,
       MAX(Salary) AS MaxSalary
FROM Employees;
SELECT COUNT(*) AS Over50000 FROM Employees WHERE Salary > 50000;
GO
