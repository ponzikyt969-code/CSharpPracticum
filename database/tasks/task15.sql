-- Задание 15. UNION / UNION ALL
USE PracticeDB;
GO
SET NOCOUNT ON;
GO
SELECT EmployeeName FROM Employees WHERE Salary > 60000
UNION
SELECT EmployeeName FROM Employees WHERE HireDate < '2022-01-01';
SELECT @@ROWCOUNT AS UnionRows;
SELECT EmployeeName FROM Employees WHERE Salary > 60000
UNION ALL
SELECT EmployeeName FROM Employees WHERE HireDate < '2022-01-01';
SELECT @@ROWCOUNT AS UnionAllRows;
GO
