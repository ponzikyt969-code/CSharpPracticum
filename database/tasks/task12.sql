-- Задание 12. Подзапросы в WHERE
USE PracticeDB;
GO
SET NOCOUNT ON;
GO
SELECT EmployeeName, Salary FROM Employees WHERE Salary > (SELECT AVG(Salary) FROM Employees);
SELECT EmployeeName, Salary FROM Employees WHERE Salary = (SELECT MAX(Salary) FROM Employees);
GO
