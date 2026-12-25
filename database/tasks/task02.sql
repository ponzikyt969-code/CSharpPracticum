-- Задание 2. INSERT: заполнение данными
USE PracticeDB;
GO
SET NOCOUNT ON;
GO
-- Сами INSERT находятся в init.sql
SELECT COUNT(*) AS Departments FROM Departments;
SELECT COUNT(*) AS Employees FROM Employees;
SELECT COUNT(*) AS Projects FROM Projects;
SELECT COUNT(*) AS EmployeeProjects FROM EmployeeProjects;
GO
