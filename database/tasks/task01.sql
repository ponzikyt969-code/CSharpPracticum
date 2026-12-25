-- Задание 1. Создание базы и таблиц
USE PracticeDB;
GO
SET NOCOUNT ON;
GO
SELECT name AS TableName FROM sys.tables WHERE name IN ('Departments','Employees','Projects','EmployeeProjects') ORDER BY name;
SELECT name AS ForeignKey, OBJECT_NAME(parent_object_id) AS FromTable, OBJECT_NAME(referenced_object_id) AS ToTable
FROM sys.foreign_keys ORDER BY name;
SELECT * FROM Departments;
GO
