-- Задание 22. Функции
USE PracticeDB;
GO
SET NOCOUNT ON;
GO
CREATE OR ALTER FUNCTION fn_GetAnnualSalary (@MonthlySalary DECIMAL(10,2))
RETURNS DECIMAL(12,2) AS
BEGIN
    RETURN @MonthlySalary * 12;
END
GO
CREATE OR ALTER FUNCTION fn_GetEmployeesBySalaryRange (@Min DECIMAL(10,2), @Max DECIMAL(10,2))
RETURNS TABLE AS
RETURN (SELECT EmployeeId, EmployeeName, Salary FROM Employees WHERE Salary BETWEEN @Min AND @Max);
GO
SELECT EmployeeName, Salary, dbo.fn_GetAnnualSalary(Salary) AS AnnualSalary FROM Employees;
SELECT * FROM dbo.fn_GetEmployeesBySalaryRange(50000, 65000);
GO
