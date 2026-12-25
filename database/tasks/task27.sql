-- Задание 27. Работа с датами
USE PracticeDB;
GO
SET NOCOUNT ON;
GO
SELECT EmployeeName,
       DATEDIFF(YEAR, HireDate, GETDATE()) AS YearsDatediff,
       DATEDIFF(YEAR, HireDate, GETDATE())
         - CASE WHEN DATEADD(YEAR, DATEDIFF(YEAR, HireDate, GETDATE()), HireDate) > CAST(GETDATE() AS DATE) THEN 1 ELSE 0 END AS FullYears,
       DATEDIFF(MONTH, HireDate, GETDATE()) AS Months,
       DATEADD(YEAR, 1, HireDate) AS FirstAnniversary,
       FORMAT(HireDate, 'dd.MM.yyyy') AS HireDateText
FROM Employees;
GO
