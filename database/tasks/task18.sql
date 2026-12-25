-- Задание 18. Транзакции
USE PracticeDB;
GO
SET NOCOUNT ON;
GO
SELECT Salary AS BeforeTran FROM Employees WHERE EmployeeId = 1;
BEGIN TRANSACTION;
UPDATE Employees SET Salary = Salary + 1000 WHERE EmployeeId = 1;
SELECT Salary AS InsideTran FROM Employees WHERE EmployeeId = 1;
ROLLBACK;
SELECT Salary AS AfterRollback FROM Employees WHERE EmployeeId = 1;
BEGIN TRANSACTION;
UPDATE Employees SET Salary = Salary + 1000 WHERE EmployeeId = 1;
COMMIT;
SELECT Salary AS AfterCommit FROM Employees WHERE EmployeeId = 1;
GO
