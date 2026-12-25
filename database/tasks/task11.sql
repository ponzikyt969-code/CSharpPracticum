-- Задание 11. Self-join
USE PracticeDB;
GO
SET NOCOUNT ON;
GO
SELECT e.EmployeeName, m.EmployeeName AS ManagerName
FROM Employees e
LEFT JOIN Employees m ON m.EmployeeId = e.ManagerId;
GO
