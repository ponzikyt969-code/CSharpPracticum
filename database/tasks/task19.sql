-- Задание 19. Представления (VIEW)
USE PracticeDB;
GO
SET NOCOUNT ON;
GO
DROP VIEW IF EXISTS vw_EmployeeDetails;
GO
CREATE VIEW vw_EmployeeDetails AS
SELECT e.EmployeeName, d.DepartmentName, p.ProjectName, ep.Hours
FROM Employees e
INNER JOIN Departments d ON d.DepartmentId = e.DepartmentId
INNER JOIN EmployeeProjects ep ON ep.EmployeeId = e.EmployeeId
INNER JOIN Projects p ON p.ProjectId = ep.ProjectId;
GO
SELECT * FROM vw_EmployeeDetails;
DROP VIEW vw_EmployeeDetails;
GO
