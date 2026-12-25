-- Задание 4. ORDER BY + TOP
USE PracticeDB;
GO
SET NOCOUNT ON;
GO
SELECT TOP 3 EmployeeName, Salary FROM Employees ORDER BY Salary DESC;
SELECT TOP 5 EmployeeName, HireDate FROM Employees ORDER BY HireDate ASC;
SELECT EmployeeName, DepartmentId, Salary FROM Employees ORDER BY DepartmentId ASC, Salary DESC;
GO
