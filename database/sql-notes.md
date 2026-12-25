# SQL notes
> Учебная БД: PracticeDB. Скрипт создания: init.sql.
> Запросы выполнены через sqlcmd скриптом make_notes.ps1.

## Task 01 — Создание базы и таблиц
### SQL
```sql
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
```
### Результат
```text
TableName
---------
Departments
EmployeeProjects
Employees
Projects
ForeignKey|FromTable|ToTable
----------|---------|-------
FK_Employees_Departments|Employees|Departments
FK_Employees_Manager|Employees|Employees
FK_EP_Employees|EmployeeProjects|Employees
FK_EP_Projects|EmployeeProjects|Projects
DepartmentId|DepartmentName
------------|--------------
1|Разработка
2|Аналитика
3|Тестирование
4|Менеджмент
```
### Вывод
База и 4 таблицы созданы скриптом init.sql (CREATE DATABASE, PRIMARY KEY, FOREIGN KEY). ManagerId ссылается на ту же таблицу Employees.

## Task 02 — INSERT: заполнение данными
### SQL
```sql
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
```
### Результат
```text
Departments
-----------
4
Employees
---------
10
Projects
--------
5
EmployeeProjects
----------------
14
```
### Вывод
Данные вставлены в init.sql: одним INSERT с несколькими строками VALUES. COUNT(*) показывает 4, 10, 5 и 14 строк.

## Task 03 — SELECT + WHERE
### SQL
```sql
-- Задание 3. SELECT + WHERE
USE PracticeDB;
GO
SET NOCOUNT ON;
GO
SELECT EmployeeName, Salary FROM Employees WHERE Salary > 50000;
SELECT EmployeeName, HireDate FROM Employees WHERE YEAR(HireDate) = 2023;
SELECT EmployeeName FROM Employees WHERE EmployeeName LIKE N'А%';
SELECT EmployeeName, DepartmentId FROM Employees WHERE DepartmentId = 2;
SELECT EmployeeName, Salary FROM Employees WHERE Salary BETWEEN 40000 AND 60000;
GO
```
### Результат
```text
EmployeeName|Salary
------------|------
Анна Иванова|65000.00
Пётр Сидоров|72000.00
Мария Кузнецова|55000.00
Ольга Смирнова|61000.00
Дмитрий Орлов|58000.00
Елена Волкова|52000.00
Алексей Лебедев|90000.00
EmployeeName|HireDate
------------|--------
Иван Петров|2023-02-10
Елена Волкова|2023-06-01
EmployeeName
------------
Анна Иванова
Алексей Лебедев
EmployeeName|DepartmentId
------------|------------
Ольга Смирнова|2
Дмитрий Орлов|2
Елена Волкова|2
EmployeeName|Salary
------------|------
Мария Кузнецова|55000.00
Иван Петров|48000.00
Дмитрий Орлов|58000.00
Елена Волкова|52000.00
Сергей Морозов|45000.00
Наталья Соколова|43000.00
```
### Вывод
WHERE отбирает строки по условию. Для русских букв в строке нужна N перед кавычками.

## Task 04 — ORDER BY + TOP
### SQL
```sql
-- Задание 4. ORDER BY + TOP
USE PracticeDB;
GO
SET NOCOUNT ON;
GO
SELECT TOP 3 EmployeeName, Salary FROM Employees ORDER BY Salary DESC;
SELECT TOP 5 EmployeeName, HireDate FROM Employees ORDER BY HireDate ASC;
SELECT EmployeeName, DepartmentId, Salary FROM Employees ORDER BY DepartmentId ASC, Salary DESC;
GO
```
### Результат
```text
EmployeeName|Salary
------------|------
Алексей Лебедев|90000.00
Пётр Сидоров|72000.00
Анна Иванова|65000.00
EmployeeName|HireDate
------------|--------
Алексей Лебедев|2018-05-25
Пётр Сидоров|2019-07-01
Анна Иванова|2020-03-15
Ольга Смирнова|2020-09-05
Мария Кузнецова|2021-11-20
EmployeeName|DepartmentId|Salary
------------|------------|------
Пётр Сидоров|1|72000.00
Анна Иванова|1|65000.00
Мария Кузнецова|1|55000.00
Иван Петров|1|48000.00
Ольга Смирнова|2|61000.00
Дмитрий Орлов|2|58000.00
Елена Волкова|2|52000.00
Сергей Морозов|3|45000.00
Наталья Соколова|3|43000.00
Алексей Лебедев|4|90000.00
```
### Вывод
ORDER BY сортирует (ASC по возрастанию, DESC по убыванию), TOP берёт первые строки.

## Task 05 — Агрегаты
### SQL
```sql
-- Задание 5. Агрегаты
USE PracticeDB;
GO
SET NOCOUNT ON;
GO
SELECT COUNT(*) AS EmployeeCount,
       SUM(Salary) AS TotalSalary,
       CAST(ROUND(AVG(Salary), 2) AS DECIMAL(10,2)) AS AvgSalary,
       MIN(Salary) AS MinSalary,
       MAX(Salary) AS MaxSalary
FROM Employees;
SELECT COUNT(*) AS Over50000 FROM Employees WHERE Salary > 50000;
GO
```
### Результат
```text
EmployeeCount|TotalSalary|AvgSalary|MinSalary|MaxSalary
-------------|-----------|---------|---------|---------
10|589000.00|58900.00|43000.00|90000.00
Over50000
---------
7
```
### Вывод
COUNT считает строки, SUM складывает, AVG даёт среднее, MIN и MAX крайние значения.

## Task 06 — GROUP BY
### SQL
```sql
-- Задание 6. GROUP BY
USE PracticeDB;
GO
SET NOCOUNT ON;
GO
SELECT DepartmentId, COUNT(*) AS EmployeeCount,
       CAST(AVG(Salary) AS DECIMAL(10,2)) AS AvgSalary, SUM(Salary) AS TotalSalary
FROM Employees
GROUP BY DepartmentId
ORDER BY AVG(Salary) DESC;
GO
```
### Результат
```text
DepartmentId|EmployeeCount|AvgSalary|TotalSalary
------------|-------------|---------|-----------
4|1|90000.00|90000.00
1|4|60000.00|240000.00
2|3|57000.00|171000.00
3|2|44000.00|88000.00
```
### Вывод
GROUP BY объединяет строки одного отдела в одну и считает по ней итоги.

## Task 07 — GROUP BY + HAVING
### SQL
```sql
-- Задание 7. GROUP BY + HAVING
USE PracticeDB;
GO
SET NOCOUNT ON;
GO
SELECT DepartmentId, COUNT(*) AS EmployeeCount FROM Employees GROUP BY DepartmentId HAVING COUNT(*) > 2;
SELECT DepartmentId, CAST(AVG(Salary) AS DECIMAL(10,2)) AS AvgSalary FROM Employees GROUP BY DepartmentId HAVING AVG(Salary) > 55000;
SELECT DepartmentId, SUM(Salary) AS TotalSalary FROM Employees GROUP BY DepartmentId HAVING SUM(Salary) > 150000;
GO
```
### Результат
```text
DepartmentId|EmployeeCount
------------|-------------
1|4
2|3
DepartmentId|AvgSalary
------------|---------
1|60000.00
2|57000.00
4|90000.00
DepartmentId|TotalSalary
------------|-----------
1|240000.00
2|171000.00
```
### Вывод
WHERE фильтрует строки до группировки, HAVING фильтрует уже готовые группы.

## Task 08 — INNER JOIN
### SQL
```sql
-- Задание 8. INNER JOIN
USE PracticeDB;
GO
SET NOCOUNT ON;
GO
SELECT e.EmployeeName, d.DepartmentName, e.Salary
FROM Employees e
INNER JOIN Departments d ON d.DepartmentId = e.DepartmentId
ORDER BY d.DepartmentName, e.Salary DESC;
GO
```
### Результат
```text
EmployeeName|DepartmentName|Salary
------------|--------------|------
Ольга Смирнова|Аналитика|61000.00
Дмитрий Орлов|Аналитика|58000.00
Елена Волкова|Аналитика|52000.00
Алексей Лебедев|Менеджмент|90000.00
Пётр Сидоров|Разработка|72000.00
Анна Иванова|Разработка|65000.00
Мария Кузнецова|Разработка|55000.00
Иван Петров|Разработка|48000.00
Сергей Морозов|Тестирование|45000.00
Наталья Соколова|Тестирование|43000.00
```
### Вывод
INNER JOIN соединяет таблицы и оставляет только строки, у которых есть пара.

## Task 09 — LEFT JOIN: без проектов
### SQL
```sql
-- Задание 9. LEFT JOIN: без проектов
USE PracticeDB;
GO
SET NOCOUNT ON;
GO
SELECT e.EmployeeId, e.EmployeeName
FROM Employees e
LEFT JOIN EmployeeProjects ep ON ep.EmployeeId = e.EmployeeId
WHERE ep.EmployeeId IS NULL;
GO
```
### Результат
```text
EmployeeId|EmployeeName
----------|------------
9|Наталья Соколова
```
### Вывод
LEFT JOIN оставляет всех сотрудников. У тех, кто без проекта, справа NULL.

## Task 10 — Множественный JOIN
### SQL
```sql
-- Задание 10. Множественный JOIN
USE PracticeDB;
GO
SET NOCOUNT ON;
GO
SELECT e.EmployeeName, d.DepartmentName, p.ProjectName, ep.Hours
FROM Employees e
INNER JOIN Departments d ON d.DepartmentId = e.DepartmentId
INNER JOIN EmployeeProjects ep ON ep.EmployeeId = e.EmployeeId
INNER JOIN Projects p ON p.ProjectId = ep.ProjectId
ORDER BY d.DepartmentName, e.EmployeeName, p.ProjectName;
GO
```
### Результат
```text
EmployeeName|DepartmentName|ProjectName|Hours
------------|--------------|-----------|-----
Дмитрий Орлов|Аналитика|AI Assistant|50
Дмитрий Орлов|Аналитика|Data Warehouse|70
Елена Волкова|Аналитика|Mobile App|95
Ольга Смирнова|Аналитика|Data Warehouse|110
Алексей Лебедев|Менеджмент|AI Assistant|200
Алексей Лебедев|Менеджмент|CRM System|30
Анна Иванова|Разработка|CRM System|120
Анна Иванова|Разработка|Data Warehouse|80
Иван Петров|Разработка|Legacy Refactor|40
Иван Петров|Разработка|Mobile App|90
Мария Кузнецова|Разработка|Mobile App|100
Пётр Сидоров|Разработка|AI Assistant|60
Пётр Сидоров|Разработка|CRM System|150
Сергей Морозов|Тестирование|Legacy Refactor|130
```
### Вывод
Четыре таблицы соединяются по цепочке через несколько JOIN.

## Task 11 — Self-join
### SQL
```sql
-- Задание 11. Self-join
USE PracticeDB;
GO
SET NOCOUNT ON;
GO
SELECT e.EmployeeName, m.EmployeeName AS ManagerName
FROM Employees e
LEFT JOIN Employees m ON m.EmployeeId = e.ManagerId;
GO
```
### Результат
```text
EmployeeName|ManagerName
------------|-----------
Анна Иванова|NULL
Пётр Сидоров|NULL
Мария Кузнецова|Пётр Сидоров
Иван Петров|Анна Иванова
Ольга Смирнова|NULL
Дмитрий Орлов|Ольга Смирнова
Елена Волкова|NULL
Сергей Морозов|NULL
Наталья Соколова|Алексей Лебедев
Алексей Лебедев|NULL
```
### Вывод
Таблица соединяется сама с собой: одна копия сотрудники, вторая руководители.

## Task 12 — Подзапросы в WHERE
### SQL
```sql
-- Задание 12. Подзапросы в WHERE
USE PracticeDB;
GO
SET NOCOUNT ON;
GO
SELECT EmployeeName, Salary FROM Employees WHERE Salary > (SELECT AVG(Salary) FROM Employees);
SELECT EmployeeName, Salary FROM Employees WHERE Salary = (SELECT MAX(Salary) FROM Employees);
GO
```
### Результат
```text
EmployeeName|Salary
------------|------
Анна Иванова|65000.00
Пётр Сидоров|72000.00
Ольга Смирнова|61000.00
Алексей Лебедев|90000.00
EmployeeName|Salary
------------|------
Алексей Лебедев|90000.00
```
### Вывод
Подзапрос в скобках сначала считает среднее или максимум, потом внешний запрос сравнивает с ним.

## Task 13 — Скалярные подзапросы
### SQL
```sql
-- Задание 13. Скалярные подзапросы
USE PracticeDB;
GO
SET NOCOUNT ON;
GO
SELECT e.EmployeeName, e.Salary, e.DepartmentId,
       CAST((SELECT AVG(x.Salary) FROM Employees x WHERE x.DepartmentId = e.DepartmentId) AS DECIMAL(10,2)) AS DeptAvg,
       CAST(ROUND(e.Salary - (SELECT AVG(x.Salary) FROM Employees x WHERE x.DepartmentId = e.DepartmentId), 2) AS DECIMAL(10,2)) AS Diff
FROM Employees e;
GO
```
### Результат
```text
EmployeeName|Salary|DepartmentId|DeptAvg|Diff
------------|------|------------|-------|----
Анна Иванова|65000.00|1|60000.00|5000.00
Пётр Сидоров|72000.00|1|60000.00|12000.00
Мария Кузнецова|55000.00|1|60000.00|-5000.00
Иван Петров|48000.00|1|60000.00|-12000.00
Ольга Смирнова|61000.00|2|57000.00|4000.00
Дмитрий Орлов|58000.00|2|57000.00|1000.00
Елена Волкова|52000.00|2|57000.00|-5000.00
Сергей Морозов|45000.00|3|44000.00|1000.00
Наталья Соколова|43000.00|3|44000.00|-1000.00
Алексей Лебедев|90000.00|4|90000.00|.00
```
### Вывод
Подзапрос в SELECT считает среднюю зарплату отдела для каждой строки.

## Task 14 — EXISTS / NOT EXISTS
### SQL
```sql
-- Задание 14. EXISTS / NOT EXISTS
USE PracticeDB;
GO
SET NOCOUNT ON;
GO
SELECT e.EmployeeId, e.EmployeeName FROM Employees e
WHERE EXISTS (SELECT 1 FROM EmployeeProjects ep WHERE ep.EmployeeId = e.EmployeeId);
SELECT e.EmployeeId, e.EmployeeName FROM Employees e
WHERE NOT EXISTS (SELECT 1 FROM EmployeeProjects ep WHERE ep.EmployeeId = e.EmployeeId);
GO
```
### Результат
```text
EmployeeId|EmployeeName
----------|------------
1|Анна Иванова
2|Пётр Сидоров
3|Мария Кузнецова
4|Иван Петров
5|Ольга Смирнова
6|Дмитрий Орлов
7|Елена Волкова
8|Сергей Морозов
10|Алексей Лебедев
EmployeeId|EmployeeName
----------|------------
9|Наталья Соколова
```
### Вывод
EXISTS проверяет, есть ли связанные строки. NOT EXISTS дал тех же сотрудников, что задание 9, а EXISTS тех, кто есть в задании 10. В условии указано задание 8, но там выводятся все сотрудники.

## Task 15 — UNION / UNION ALL
### SQL
```sql
-- Задание 15. UNION / UNION ALL
USE PracticeDB;
GO
SET NOCOUNT ON;
GO
SELECT EmployeeName FROM Employees WHERE Salary > 60000
UNION
SELECT EmployeeName FROM Employees WHERE HireDate < '2022-01-01';
SELECT @@ROWCOUNT AS UnionRows;
SELECT EmployeeName FROM Employees WHERE Salary > 60000
UNION ALL
SELECT EmployeeName FROM Employees WHERE HireDate < '2022-01-01';
SELECT @@ROWCOUNT AS UnionAllRows;
GO
```
### Результат
```text
EmployeeName
------------
Алексей Лебедев
Анна Иванова
Мария Кузнецова
Ольга Смирнова
Пётр Сидоров
Сергей Морозов
UnionRows
---------
6
EmployeeName
------------
Анна Иванова
Пётр Сидоров
Ольга Смирнова
Алексей Лебедев
Анна Иванова
Пётр Сидоров
Мария Кузнецова
Ольга Смирнова
Сергей Морозов
Алексей Лебедев
UnionAllRows
------------
10
```
### Вывод
UNION убирает повторы, UNION ALL оставляет, поэтому строк в нём больше или столько же.

## Task 16 — UPDATE
### SQL
```sql
-- Задание 16. UPDATE
USE PracticeDB;
GO
SET NOCOUNT ON;
GO
SELECT EmployeeId, EmployeeName, Salary, HireDate, DepartmentId FROM Employees;
UPDATE Employees SET Salary = Salary * 1.10 WHERE DepartmentId = 1;
UPDATE Employees SET Salary = Salary + 5000 WHERE HireDate < '2022-01-01';
UPDATE Employees SET HireDate = '2024-03-01' WHERE EmployeeId = 9;
SELECT EmployeeId, EmployeeName, Salary, HireDate, DepartmentId FROM Employees;
GO
```
### Результат
```text
EmployeeId|EmployeeName|Salary|HireDate|DepartmentId
----------|------------|------|--------|------------
1|Анна Иванова|65000.00|2020-03-15|1
2|Пётр Сидоров|72000.00|2019-07-01|1
3|Мария Кузнецова|55000.00|2021-11-20|1
4|Иван Петров|48000.00|2023-02-10|1
5|Ольга Смирнова|61000.00|2020-09-05|2
6|Дмитрий Орлов|58000.00|2022-04-18|2
7|Елена Волкова|52000.00|2023-06-01|2
8|Сергей Морозов|45000.00|2021-12-12|3
9|Наталья Соколова|43000.00|2024-01-15|3
10|Алексей Лебедев|90000.00|2018-05-25|4
EmployeeId|EmployeeName|Salary|HireDate|DepartmentId
----------|------------|------|--------|------------
1|Анна Иванова|76500.00|2020-03-15|1
2|Пётр Сидоров|84200.00|2019-07-01|1
3|Мария Кузнецова|65500.00|2021-11-20|1
4|Иван Петров|52800.00|2023-02-10|1
5|Ольга Смирнова|66000.00|2020-09-05|2
6|Дмитрий Орлов|58000.00|2022-04-18|2
7|Елена Волкова|52000.00|2023-06-01|2
8|Сергей Морозов|50000.00|2021-12-12|3
9|Наталья Соколова|43000.00|2024-03-01|3
10|Алексей Лебедев|95000.00|2018-05-25|4
```
### Вывод
Перед изменением и после него SELECT показывает, что поменялись только нужные строки. UPDATE без WHERE изменил бы всю таблицу.

## Task 17 — DELETE
### SQL
```sql
-- Задание 17. DELETE
USE PracticeDB;
GO
SET NOCOUNT ON;
GO
DELETE FROM EmployeeProjects WHERE Hours = 0;
SELECT COUNT(*) AS Assignments FROM EmployeeProjects;
DELETE FROM EmployeeProjects WHERE EmployeeId = 8;
SELECT COUNT(*) AS Assignments FROM EmployeeProjects;
DELETE FROM Employees WHERE EmployeeId = 8;
SELECT COUNT(*) AS Employees FROM Employees;

DROP TABLE IF EXISTS EmployeesCopy;
SELECT * INTO EmployeesCopy FROM Employees;
DELETE FROM EmployeesCopy WHERE DepartmentId = 2;
SELECT COUNT(*) AS CopyAfterWhere FROM EmployeesCopy;
DELETE FROM EmployeesCopy;
SELECT COUNT(*) AS CopyAfterDeleteAll FROM EmployeesCopy;
DROP TABLE EmployeesCopy;
GO
```
### Результат
```text
Assignments
-----------
14
Assignments
-----------
13
Employees
---------
9
CopyAfterWhere
--------------
6
CopyAfterDeleteAll
------------------
0
```
### Вывод
Сначала удаляются назначения сотрудника, потом он сам, иначе не даст внешний ключ. DELETE без WHERE очищает всю таблицу, поэтому он показан на копии.

## Task 18 — Транзакции
### SQL
```sql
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
```
### Результат
```text
BeforeTran
----------
76500.00
InsideTran
----------
77500.00
AfterRollback
-------------
76500.00
AfterCommit
-----------
77500.00
```
### Вывод
ROLLBACK отменяет изменения транзакции, COMMIT сохраняет.

## Task 19 — Представления (VIEW)
### SQL
```sql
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
```
### Результат
```text
EmployeeName|DepartmentName|ProjectName|Hours
------------|--------------|-----------|-----
Анна Иванова|Разработка|CRM System|120
Анна Иванова|Разработка|Data Warehouse|80
Пётр Сидоров|Разработка|CRM System|150
Пётр Сидоров|Разработка|AI Assistant|60
Мария Кузнецова|Разработка|Mobile App|100
Иван Петров|Разработка|Mobile App|90
Иван Петров|Разработка|Legacy Refactor|40
Ольга Смирнова|Аналитика|Data Warehouse|110
Дмитрий Орлов|Аналитика|Data Warehouse|70
Дмитрий Орлов|Аналитика|AI Assistant|50
Елена Волкова|Аналитика|Mobile App|95
Сергей Морозов|Тестирование|Legacy Refactor|130
Алексей Лебедев|Менеджмент|CRM System|30
Алексей Лебедев|Менеджмент|AI Assistant|200
```
### Вывод
Представление это сохранённый запрос, к нему обращаются как к таблице.

## Task 20 — Индексы
### SQL
```sql
-- Задание 20. Индексы
USE PracticeDB;
GO
SET NOCOUNT ON;
GO
DROP INDEX IF EXISTS IX_Employees_DepartmentId ON Employees;
DROP INDEX IF EXISTS IX_Employees_Salary ON Employees;
GO
SET STATISTICS IO ON;
SET STATISTICS PROFILE ON;
GO
SELECT EmployeeName, Salary FROM Employees WHERE DepartmentId = 1 AND Salary > 50000;
GO
SET STATISTICS PROFILE OFF;
CREATE INDEX IX_Employees_DepartmentId ON Employees(DepartmentId);
CREATE INDEX IX_Employees_Salary ON Employees(Salary);
SET STATISTICS PROFILE ON;
GO
SELECT EmployeeName, Salary FROM Employees WHERE DepartmentId = 1 AND Salary > 50000;
SELECT EmployeeName, Salary FROM Employees WITH (INDEX(IX_Employees_DepartmentId)) WHERE DepartmentId = 1 AND Salary > 50000;
GO
SET STATISTICS PROFILE OFF;
SET STATISTICS IO OFF;
GO
```
### Результат
```text
EmployeeName|Salary
------------|------
Анна Иванова|65000.00
Пётр Сидоров|72000.00
Мария Кузнецова|55000.00
Таблица "Employees". Сканирований 1, логических операций чтения 2, физических операций чтения 0, операций чтения страничного сервера 0, операций чтения, выполненных с упреждением 0, операций чтения страничного сервера, выполненных с упреждением 0, логических операций чтения LOB 0, физических операций чтения LOB 0, операций чтения LOB страничного сервера 0, операций чтения LOB, выполненных с упреждением 0, операций чтения LOB страничного сервера, выполненных с упреждением 0.
Rows|Executes|StmtText|StmtId|NodeId|Parent|PhysicalOp|LogicalOp|Argument|DefinedValues|EstimateRows|EstimateIO|EstimateCPU|AvgRowSize|TotalSubtreeCost|OutputList|Warnings|Type|Parallel|EstimateExecutions
----|--------|--------|------|------|------|----------|---------|--------|-------------|------------|----------|-----------|----------|----------------|----------|--------|----|--------|------------------
3|1|SELECT [EmployeeName],[Salary] FROM [Employees] WHERE [DepartmentId]=@1 AND [Salary]>@2|1|1|0|NULL|NULL|NULL|NULL|3.3466401|NULL|NULL|NULL|3.2929999E-3|NULL|NULL|SELECT|0|NULL
3|1|  |--Clustered Index Scan(OBJECT:([PracticeDB].[dbo].[Employees].[PK__Employee__7AD04F11FEF49D8D]), WHERE:([PracticeDB].[dbo].[Employees].[DepartmentId]=CONVERT_IMPLICIT(int,[@1],0) AND [PracticeDB].[dbo].[Employees].[Salary]>CONVERT_IMPLICIT(decimal(10,0),[@2],0)))|1|2|1|Clustered Index Scan|Clustered Index Scan|OBJECT:([PracticeDB].[dbo].[Employees].[PK__Employee__7AD04F11FEF49D8D]), WHERE:([PracticeDB].[dbo].[Employees].[DepartmentId]=CONVERT_IMPLICIT(int,[@1],0) AND [PracticeDB].[dbo].[Employees].[Salary]>CONVERT_IMPLICIT(decimal(10,0),[@2],0))|[PracticeDB].[dbo].[Employees].[EmployeeName], [PracticeDB].[dbo].[Employees].[Salary]|3.3466401|0.003125|0.000168|124|3.2929999E-3|[PracticeDB].[dbo].[Employees].[EmployeeName], [PracticeDB].[dbo].[Employees].[Salary]|NULL|PLAN_ROW|0|1.0
Таблица "Employees". Сканирований 1, логических операций чтения 2, физических операций чтения 0, операций чтения страничного сервера 0, операций чтения, выполненных с упреждением 0, операций чтения страничного сервера, выполненных с упреждением 0, логических операций чтения LOB 0, физических операций чтения LOB 0, операций чтения LOB страничного сервера 0, операций чтения LOB, выполненных с упреждением 0, операций чтения LOB страничного сервера, выполненных с упреждением 0.
Таблица "Employees". Сканирований 1, логических операций чтения 2, физических операций чтения 0, операций чтения страничного сервера 0, операций чтения, выполненных с упреждением 0, операций чтения страничного сервера, выполненных с упреждением 0, логических операций чтения LOB 0, физических операций чтения LOB 0, операций чтения LOB страничного сервера 0, операций чтения LOB, выполненных с упреждением 0, операций чтения LOB страничного сервера, выполненных с упреждением 0.
EmployeeName|Salary
------------|------
Анна Иванова|65000.00
Пётр Сидоров|72000.00
Мария Кузнецова|55000.00
Таблица "Employees". Сканирований 1, логических операций чтения 2, физических операций чтения 0, операций чтения страничного сервера 0, операций чтения, выполненных с упреждением 0, операций чтения страничного сервера, выполненных с упреждением 0, логических операций чтения LOB 0, физических операций чтения LOB 0, операций чтения LOB страничного сервера 0, операций чтения LOB, выполненных с упреждением 0, операций чтения LOB страничного сервера, выполненных с упреждением 0.
Rows|Executes|StmtText|StmtId|NodeId|Parent|PhysicalOp|LogicalOp|Argument|DefinedValues|EstimateRows|EstimateIO|EstimateCPU|AvgRowSize|TotalSubtreeCost|OutputList|Warnings|Type|Parallel|EstimateExecutions
----|--------|--------|------|------|------|----------|---------|--------|-------------|------------|----------|-----------|----------|----------------|----------|--------|----|--------|------------------
3|1|SELECT [EmployeeName],[Salary] FROM [Employees] WHERE [DepartmentId]=@1 AND [Salary]>@2|1|1|0|NULL|NULL|NULL|NULL|3.3466401|NULL|NULL|NULL|3.2929999E-3|NULL|NULL|SELECT|0|NULL
3|1|  |--Clustered Index Scan(OBJECT:([PracticeDB].[dbo].[Employees].[PK__Employee__7AD04F11FEF49D8D]), WHERE:([PracticeDB].[dbo].[Employees].[DepartmentId]=(1) AND [PracticeDB].[dbo].[Employees].[Salary]>(50000.)))|1|2|1|Clustered Index Scan|Clustered Index Scan|OBJECT:([PracticeDB].[dbo].[Employees].[PK__Employee__7AD04F11FEF49D8D]), WHERE:([PracticeDB].[dbo].[Employees].[DepartmentId]=(1) AND [PracticeDB].[dbo].[Employees].[Salary]>(50000.))|[PracticeDB].[dbo].[Employees].[EmployeeName], [PracticeDB].[dbo].[Employees].[Salary]|3.3466401|0.003125|0.000168|124|3.2929999E-3|[PracticeDB].[dbo].[Employees].[EmployeeName], [PracticeDB].[dbo].[Employees].[Salary]|NULL|PLAN_ROW|0|1.0
EmployeeName|Salary
------------|------
Анна Иванова|65000.00
Пётр Сидоров|72000.00
Мария Кузнецова|55000.00
Таблица "Employees". Сканирований 1, логических операций чтения 10, физических операций чтения 0, операций чтения страничного сервера 0, операций чтения, выполненных с упреждением 0, операций чтения страничного сервера, выполненных с упреждением 0, логических операций чтения LOB 0, физических операций чтения LOB 0, операций чтения LOB страничного сервера 0, операций чтения LOB, выполненных с упреждением 0, операций чтения LOB страничного сервера, выполненных с упреждением 0.
Rows|Executes|StmtText|StmtId|NodeId|Parent|PhysicalOp|LogicalOp|Argument|DefinedValues|EstimateRows|EstimateIO|EstimateCPU|AvgRowSize|TotalSubtreeCost|OutputList|Warnings|Type|Parallel|EstimateExecutions
----|--------|--------|------|------|------|----------|---------|--------|-------------|------------|----------|-----------|----------|----------------|----------|--------|----|--------|------------------
3|1|SELECT EmployeeName, Salary FROM Employees WITH (INDEX(IX_Employees_DepartmentId)) WHERE DepartmentId = 1 AND Salary > 50000|2|1|0|NULL|NULL|NULL|NULL|4.0|NULL|NULL|NULL|7.0605199E-3|NULL|NULL|SELECT|0|NULL
3|1|  |--Nested Loops(Inner Join, OUTER REFERENCES:([PracticeDB].[dbo].[Employees].[EmployeeId]))|2|2|1|Nested Loops|Inner Join|OUTER REFERENCES:([PracticeDB].[dbo].[Employees].[EmployeeId])|NULL|4.0|0.0|0.00001672|120|7.0605199E-3|[PracticeDB].[dbo].[Employees].[EmployeeName], [PracticeDB].[dbo].[Employees].[Salary]|NULL|PLAN_ROW|0|1.0
4|1|       |--Index Seek(OBJECT:([PracticeDB].[dbo].[Employees].[IX_Employees_DepartmentId]), SEEK:([PracticeDB].[dbo].[Employees].[DepartmentId]=(1)) ORDERED FORWARD)|2|3|2|Index Seek|Index Seek|OBJECT:([PracticeDB].[dbo].[Employees].[IX_Employees_DepartmentId]), SEEK:([PracticeDB].[dbo].[Employees].[DepartmentId]=(1)) ORDERED FORWARD, FORCEDINDEX|[PracticeDB].[dbo].[Employees].[EmployeeId]|4.0|0.003125|1.6140001E-4|11|3.2864001E-3|[PracticeDB].[dbo].[Employees].[EmployeeId]|NULL|PLAN_ROW|0|1.0
3|4|       |--Clustered Index Seek(OBJECT:([PracticeDB].[dbo].[Employees].[PK__Employee__7AD04F11FEF49D8D]), SEEK:([PracticeDB].[dbo].[Employees].[EmployeeId]=[PracticeDB].[dbo].[Employees].[EmployeeId]),  WHERE:([PracticeDB].[dbo].[Employees].[Salary]>(50000.)) LOOKUP ORDERED FORWARD)|2|5|2|Clustered Index Seek|Clustered Index Seek|OBJECT:([PracticeDB].[dbo].[Employees].[PK__Employee__7AD04F11FEF49D8D]), SEEK:([PracticeDB].[dbo].[Employees].[EmployeeId]=[PracticeDB].[dbo].[Employees].[EmployeeId]),  WHERE:([PracticeDB].[dbo].[Employees].[Salary]>(50000.)) LOOKUP ORDERED FORWARD, FORCEDINDEX|[PracticeDB].[dbo].[Employees].[EmployeeName], [PracticeDB].[dbo].[Employees].[Salary]|3.3466401|0.003125|0.0001581|120|0.0037574|[PracticeDB].[dbo].[Employees].[EmployeeName], [PracticeDB].[dbo].[Employees].[Salary]|NULL|PLAN_ROW|0|4.0
```
### Вывод
Таблица очень маленькая, поэтому SQL Server может читать её целиком и после создания индексов: так ему дешевле. Чтобы показать работу индекса, последний запрос использует подсказку WITH (INDEX). План и logical reads видны в результате.

## Task 21 — Хранимые процедуры
### SQL
```sql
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
```
### Результат
```text
EmployeeId|EmployeeName|Salary
----------|------------|------
1|Анна Иванова|65000.00
2|Пётр Сидоров|72000.00
3|Мария Кузнецова|55000.00
4|Иван Петров|48000.00
AvgSalary
---------
60000.00
```
### Вывод
Процедура это сохранённый набор команд с параметрами. OUTPUT возвращает значение в переменную.

## Task 22 — Функции
### SQL
```sql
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
```
### Результат
```text
EmployeeName|Salary|AnnualSalary
------------|------|------------
Анна Иванова|65000.00|780000.00
Пётр Сидоров|72000.00|864000.00
Мария Кузнецова|55000.00|660000.00
Иван Петров|48000.00|576000.00
Ольга Смирнова|61000.00|732000.00
Дмитрий Орлов|58000.00|696000.00
Елена Волкова|52000.00|624000.00
Сергей Морозов|45000.00|540000.00
Наталья Соколова|43000.00|516000.00
Алексей Лебедев|90000.00|1080000.00
EmployeeId|EmployeeName|Salary
----------|------------|------
1|Анна Иванова|65000.00
3|Мария Кузнецова|55000.00
5|Ольга Смирнова|61000.00
6|Дмитрий Орлов|58000.00
7|Елена Волкова|52000.00
```
### Вывод
Скалярная функция возвращает одно значение и пишется в SELECT, табличная возвращает таблицу и пишется в FROM.

## Task 23 — Оконные функции
### SQL
```sql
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
```
### Результат
```text
EmployeeName|DepartmentId|Salary|RowNum|DeptRank|DeptDenseRank
------------|------------|------|------|--------|-------------
Пётр Сидоров|1|72000.00|2|1|1
Анна Иванова|1|65000.00|3|2|2
Мария Кузнецова|1|55000.00|6|3|3
Иван Петров|1|48000.00|8|4|4
Ольга Смирнова|2|61000.00|4|1|1
Дмитрий Орлов|2|58000.00|5|2|2
Елена Волкова|2|52000.00|7|3|3
Сергей Морозов|3|45000.00|9|1|1
Наталья Соколова|3|43000.00|10|2|2
Алексей Лебедев|4|90000.00|1|1|1
EmployeeName|DepartmentId|Salary|RowNum|DeptRank|DeptDenseRank
------------|------------|------|------|--------|-------------
Пётр Сидоров|1|72000.00|2|1|1
Мария Кузнецова|1|65000.00|3|2|2
Анна Иванова|1|65000.00|4|2|2
Иван Петров|1|48000.00|8|4|3
Ольга Смирнова|2|61000.00|5|1|1
Дмитрий Орлов|2|58000.00|6|2|2
Елена Волкова|2|52000.00|7|3|3
Сергей Морозов|3|45000.00|9|1|1
Наталья Соколова|3|43000.00|10|2|2
Алексей Лебедев|4|90000.00|1|1|1
```
### Вывод
В исходных данных нет одинаковых зарплат, поэтому во втором запросе они временно сделаны равными (потом ROLLBACK). RANK после равных пропускает номер, DENSE_RANK не пропускает.

## Task 24 — SUM OVER и AVG OVER
### SQL
```sql
-- Задание 24. SUM OVER и AVG OVER
USE PracticeDB;
GO
SET NOCOUNT ON;
GO
SELECT EmployeeName, DepartmentId, Salary,
       SUM(Salary) OVER (PARTITION BY DepartmentId) AS DeptTotal,
       CAST(AVG(Salary) OVER (PARTITION BY DepartmentId) AS DECIMAL(10,2)) AS DeptAvg,
       CAST(Salary - AVG(Salary) OVER (PARTITION BY DepartmentId) AS DECIMAL(10,2)) AS Diff
FROM Employees
ORDER BY DepartmentId;
SELECT DepartmentId, SUM(Salary) AS DeptTotal, CAST(AVG(Salary) AS DECIMAL(10,2)) AS DeptAvg
FROM Employees GROUP BY DepartmentId;
GO
```
### Результат
```text
EmployeeName|DepartmentId|Salary|DeptTotal|DeptAvg|Diff
------------|------------|------|---------|-------|----
Анна Иванова|1|65000.00|240000.00|60000.00|5000.00
Пётр Сидоров|1|72000.00|240000.00|60000.00|12000.00
Мария Кузнецова|1|55000.00|240000.00|60000.00|-5000.00
Иван Петров|1|48000.00|240000.00|60000.00|-12000.00
Ольга Смирнова|2|61000.00|171000.00|57000.00|4000.00
Дмитрий Орлов|2|58000.00|171000.00|57000.00|1000.00
Елена Волкова|2|52000.00|171000.00|57000.00|-5000.00
Сергей Морозов|3|45000.00|88000.00|44000.00|1000.00
Наталья Соколова|3|43000.00|88000.00|44000.00|-1000.00
Алексей Лебедев|4|90000.00|90000.00|90000.00|.00
DepartmentId|DeptTotal|DeptAvg
------------|---------|-------
1|240000.00|60000.00
2|171000.00|57000.00
3|88000.00|44000.00
4|90000.00|90000.00
```
### Вывод
Оконные агрегаты считают итог по отделу, но строки не объединяют.

## Task 25 — CTE
### SQL
```sql
-- Задание 25. CTE
USE PracticeDB;
GO
SET NOCOUNT ON;
GO
WITH AvgSalary AS (SELECT AVG(Salary) AS Value FROM Employees)
SELECT e.EmployeeName, e.Salary
FROM Employees e CROSS JOIN AvgSalary a
WHERE e.Salary > a.Value;

WITH DeptAvg AS (SELECT DepartmentId, AVG(Salary) AS Value FROM Employees GROUP BY DepartmentId)
SELECT TOP 3 d.DepartmentName, CAST(a.Value AS DECIMAL(10,2)) AS AvgSalary
FROM DeptAvg a INNER JOIN Departments d ON d.DepartmentId = a.DepartmentId
ORDER BY a.Value DESC;
GO
```
### Результат
```text
EmployeeName|Salary
------------|------
Ольга Смирнова|61000.00
Анна Иванова|65000.00
Пётр Сидоров|72000.00
Алексей Лебедев|90000.00
DepartmentName|AvgSalary
--------------|---------
Менеджмент|90000.00
Разработка|60000.00
Аналитика|57000.00
```
### Вывод
Результат тот же, что у подзапроса в задании 12. CTE читается легче: сначала дали имя расчёту, потом использовали.

## Task 26 — CASE
### SQL
```sql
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
```
### Результат
```text
EmployeeName|Salary|SalaryLevel|HireDate|Tenure
------------|------|-----------|--------|------
Анна Иванова|65000.00|High|2020-03-15|Mid
Пётр Сидоров|72000.00|High|2019-07-01|Senior
Мария Кузнецова|55000.00|Medium|2021-11-20|Mid
Иван Петров|48000.00|Medium|2023-02-10|Junior
Ольга Смирнова|61000.00|High|2020-09-05|Mid
Дмитрий Орлов|58000.00|Medium|2022-04-18|Mid
Елена Волкова|52000.00|Medium|2023-06-01|Junior
Сергей Морозов|45000.00|Medium|2021-12-12|Mid
Наталья Соколова|43000.00|Medium|2024-01-15|Junior
Алексей Лебедев|90000.00|High|2018-05-25|Senior
```
### Вывод
CASE работает как if: по условию подставляет слово в новую колонку.

## Task 27 — Работа с датами
### SQL
```sql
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
```
### Результат
```text
EmployeeName|YearsDatediff|FullYears|Months|FirstAnniversary|HireDateText
------------|-------------|---------|------|----------------|------------
Анна Иванова|6|6|81|2021-03-15|15.03.2020
Пётр Сидоров|7|7|89|2020-07-01|01.07.2019
Мария Кузнецова|5|5|61|2022-11-20|20.11.2021
Иван Петров|3|3|46|2024-02-10|10.02.2023
Ольга Смирнова|6|6|75|2021-09-05|05.09.2020
Дмитрий Орлов|4|4|56|2023-04-18|18.04.2022
Елена Волкова|3|3|42|2024-06-01|01.06.2023
Сергей Морозов|5|5|60|2022-12-12|12.12.2021
Наталья Соколова|2|2|35|2025-01-15|15.01.2024
Алексей Лебедев|8|8|103|2019-05-25|25.05.2018
```
### Вывод
DATEDIFF(YEAR) считает смены календарного года, а не полные годы. Поэтому добавлена колонка FullYears с точным расчётом.
