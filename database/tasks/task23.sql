-- Задание 23. Оконные функции
USE PracticeDB;
GO
SET NOCOUNT ON;
GO
SELECT EmployeeName, DepartmentId, Salary,
       ROW_NUMBER() OVER (ORDER BY Salary DESC) AS RowNum,
       RANK() OVER (PARTITION BY DepartmentId ORDER BY Salary DESC) AS DeptRank,
       DENSE_RANK() OVER (PARTITION BY DepartmentId ORDER BY Salary DESC) AS DeptDenseRank
FROM Employees
ORDER BY DepartmentId, Salary DESC;
BEGIN TRANSACTION;
UPDATE Employees SET Salary = 65000 WHERE EmployeeId = 3;
SELECT EmployeeName, DepartmentId, Salary,
       ROW_NUMBER() OVER (ORDER BY Salary DESC) AS RowNum,
       RANK() OVER (PARTITION BY DepartmentId ORDER BY Salary DESC) AS DeptRank,
       DENSE_RANK() OVER (PARTITION BY DepartmentId ORDER BY Salary DESC) AS DeptDenseRank
FROM Employees
ORDER BY DepartmentId, Salary DESC;
ROLLBACK;
GO
