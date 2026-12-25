-- Задание 3. SELECT + WHERE
USE PracticeDB;
GO
SET NOCOUNT ON;
GO
SELECT EmployeeName, Salary FROM Employees WHERE Salary > 50000;
SELECT EmployeeName, HireDate FROM Employees WHERE YEAR(HireDate) = 2023;
SELECT EmployeeName FROM Employees WHERE EmployeeName LIKE N'А%';
SELECT EmployeeName, DepartmentId FROM Employees WHERE DepartmentId = 2;
SELECT EmployeeName, Salary FROM Employees WHERE Salary BETWEEN 40000 AND 60000;
GO
