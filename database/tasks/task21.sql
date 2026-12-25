-- Задание 21. Хранимые процедуры
USE PracticeDB;
GO
SET NOCOUNT ON;
GO
CREATE OR ALTER PROCEDURE sp_GetEmployeesByDepartment @DeptId INT AS
BEGIN
    SELECT EmployeeId, EmployeeName, Salary FROM Employees WHERE DepartmentId = @DeptId;
END
GO
CREATE OR ALTER PROCEDURE sp_GetAverageSalary @DeptId INT, @AvgSalary DECIMAL(10,2) OUTPUT AS
BEGIN
    SELECT @AvgSalary = AVG(Salary) FROM Employees WHERE DepartmentId = @DeptId;
END
GO
EXEC sp_GetEmployeesByDepartment @DeptId = 1;
DECLARE @result DECIMAL(10,2);
EXEC sp_GetAverageSalary @DeptId = 1, @AvgSalary = @result OUTPUT;
SELECT @result AS AvgSalary;
GO
