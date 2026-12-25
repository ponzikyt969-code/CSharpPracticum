-- Задание 26. CASE
USE PracticeDB;
GO
SET NOCOUNT ON;
GO
SELECT EmployeeName, Salary,
       CASE WHEN Salary > 60000 THEN 'High'
            WHEN Salary >= 40000 THEN 'Medium'
            ELSE 'Low' END AS SalaryLevel,
       HireDate,
       CASE WHEN YEAR(HireDate) < 2020 THEN 'Senior'
            WHEN YEAR(HireDate) <= 2022 THEN 'Mid'
            ELSE 'Junior' END AS Tenure
FROM Employees;
GO
