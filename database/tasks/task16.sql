-- Задание 16. UPDATE
USE PracticeDB;
GO
SET NOCOUNT ON;
GO
SELECT EmployeeId, EmployeeName, Salary, HireDate, DepartmentId FROM Employees;
UPDATE Employees SET Salary = Salary * 1.10 WHERE DepartmentId = 1;
UPDATE Employees SET Salary = Salary + 5000 WHERE HireDate < '2022-01-01';
UPDATE Employees SET HireDate = '2024-03-01' WHERE EmployeeId = 9;
SELECT EmployeeId, EmployeeName, Salary, HireDate, DepartmentId FROM Employees;
GO
