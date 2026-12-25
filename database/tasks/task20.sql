-- Задание 20. Индексы
USE PracticeDB;
GO
SET NOCOUNT ON;
GO
DROP INDEX IF EXISTS IX_Employees_DepartmentId ON Employees;
DROP INDEX IF EXISTS IX_Employees_Salary ON Employees;
GO
SET STATISTICS IO ON;
SET STATISTICS PROFILE ON;
GO
SELECT EmployeeName, Salary FROM Employees WHERE DepartmentId = 1 AND Salary > 50000;
GO
SET STATISTICS PROFILE OFF;
CREATE INDEX IX_Employees_DepartmentId ON Employees(DepartmentId);
CREATE INDEX IX_Employees_Salary ON Employees(Salary);
SET STATISTICS PROFILE ON;
GO
SELECT EmployeeName, Salary FROM Employees WHERE DepartmentId = 1 AND Salary > 50000;
SELECT EmployeeName, Salary FROM Employees WITH (INDEX(IX_Employees_DepartmentId)) WHERE DepartmentId = 1 AND Salary > 50000;
GO
SET STATISTICS PROFILE OFF;
SET STATISTICS IO OFF;
GO
