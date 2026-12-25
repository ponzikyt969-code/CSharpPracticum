# Выполняет init.sql и задания 1-27 на твоём SQL Server и собирает sql-notes.md с настоящими результатами.
param([string]$Server = "")
$ErrorActionPreference = "Stop"
$here = $PSScriptRoot
if (-not (Get-Command sqlcmd -ErrorAction SilentlyContinue)) { throw "Не найден sqlcmd. Установи SQL Server Express и SSMS." }

if (-not $Server) {
  foreach ($s in ".\SQLEXPRESS", "localhost", "(localdb)\MSSQLLocalDB") {
    $ErrorActionPreference = "Continue"
    sqlcmd -S $s -E -C -l 5 -Q "SELECT 1" *> $null
    $ok = $LASTEXITCODE -eq 0
    $ErrorActionPreference = "Stop"
    if ($ok) { $Server = $s; break }
  }
}
if (-not $Server) { throw "SQL Server не найден. Запусти: make_notes.bat ИМЯ_СЕРВЕРА (имя видно в SSMS при подключении)." }
Write-Host "Сервер: $Server"

function Invoke-Sql($file) {
  $out = [IO.Path]::GetTempFileName()
  sqlcmd -S $Server -E -C -I -b -f 65001 -W -s "|" -i $file -o $out
  $code = $LASTEXITCODE
  $text = (Get-Content $out -Encoding UTF8 | Where-Object { $_ -notmatch "^(Changed database context|Контекст базы данных изменен)" }) -join "`r`n"
  Remove-Item $out
  if ($code -ne 0) { throw "Ошибка в $file`r`n$text" }
  return $text.Trim()
}

$tasks = @(
  @{ N = 1; Title = 'Создание базы и таблиц'; Note = 'База и 4 таблицы созданы скриптом init.sql (CREATE DATABASE, PRIMARY KEY, FOREIGN KEY). ManagerId ссылается на ту же таблицу Employees.' }
  @{ N = 2; Title = 'INSERT: заполнение данными'; Note = 'Данные вставлены в init.sql: одним INSERT с несколькими строками VALUES. COUNT(*) показывает 4, 10, 5 и 14 строк.' }
  @{ N = 3; Title = 'SELECT + WHERE'; Note = 'WHERE отбирает строки по условию. Для русских букв в строке нужна N перед кавычками.' }
  @{ N = 4; Title = 'ORDER BY + TOP'; Note = 'ORDER BY сортирует (ASC по возрастанию, DESC по убыванию), TOP берёт первые строки.' }
  @{ N = 5; Title = 'Агрегаты'; Note = 'COUNT считает строки, SUM складывает, AVG даёт среднее, MIN и MAX крайние значения.' }
  @{ N = 6; Title = 'GROUP BY'; Note = 'GROUP BY объединяет строки одного отдела в одну и считает по ней итоги.' }
  @{ N = 7; Title = 'GROUP BY + HAVING'; Note = 'WHERE фильтрует строки до группировки, HAVING фильтрует уже готовые группы.' }
  @{ N = 8; Title = 'INNER JOIN'; Note = 'INNER JOIN соединяет таблицы и оставляет только строки, у которых есть пара.' }
  @{ N = 9; Title = 'LEFT JOIN: без проектов'; Note = 'LEFT JOIN оставляет всех сотрудников. У тех, кто без проекта, справа NULL.' }
  @{ N = 10; Title = 'Множественный JOIN'; Note = 'Четыре таблицы соединяются по цепочке через несколько JOIN.' }
  @{ N = 11; Title = 'Self-join'; Note = 'Таблица соединяется сама с собой: одна копия сотрудники, вторая руководители.' }
  @{ N = 12; Title = 'Подзапросы в WHERE'; Note = 'Подзапрос в скобках сначала считает среднее или максимум, потом внешний запрос сравнивает с ним.' }
  @{ N = 13; Title = 'Скалярные подзапросы'; Note = 'Подзапрос в SELECT считает среднюю зарплату отдела для каждой строки.' }
  @{ N = 14; Title = 'EXISTS / NOT EXISTS'; Note = 'EXISTS проверяет, есть ли связанные строки. NOT EXISTS дал тех же сотрудников, что задание 9, а EXISTS тех, кто есть в задании 10. В условии указано задание 8, но там выводятся все сотрудники.' }
  @{ N = 15; Title = 'UNION / UNION ALL'; Note = 'UNION убирает повторы, UNION ALL оставляет, поэтому строк в нём больше или столько же.' }
  @{ N = 16; Title = 'UPDATE'; Note = 'Перед изменением и после него SELECT показывает, что поменялись только нужные строки. UPDATE без WHERE изменил бы всю таблицу.' }
  @{ N = 17; Title = 'DELETE'; Note = 'Сначала удаляются назначения сотрудника, потом он сам, иначе не даст внешний ключ. DELETE без WHERE очищает всю таблицу, поэтому он показан на копии.' }
  @{ N = 18; Title = 'Транзакции'; Note = 'ROLLBACK отменяет изменения транзакции, COMMIT сохраняет.' }
  @{ N = 19; Title = 'Представления (VIEW)'; Note = 'Представление это сохранённый запрос, к нему обращаются как к таблице.' }
  @{ N = 20; Title = 'Индексы'; Note = 'Таблица очень маленькая, поэтому SQL Server может читать её целиком и после создания индексов: так ему дешевле. Чтобы показать работу индекса, последний запрос использует подсказку WITH (INDEX). План и logical reads видны в результате.' }
  @{ N = 21; Title = 'Хранимые процедуры'; Note = 'Процедура это сохранённый набор команд с параметрами. OUTPUT возвращает значение в переменную.' }
  @{ N = 22; Title = 'Функции'; Note = 'Скалярная функция возвращает одно значение и пишется в SELECT, табличная возвращает таблицу и пишется в FROM.' }
  @{ N = 23; Title = 'Оконные функции'; Note = 'В исходных данных нет одинаковых зарплат, поэтому во втором запросе они временно сделаны равными (потом ROLLBACK). RANK после равных пропускает номер, DENSE_RANK не пропускает.' }
  @{ N = 24; Title = 'SUM OVER и AVG OVER'; Note = 'Оконные агрегаты считают итог по отделу, но строки не объединяют.' }
  @{ N = 25; Title = 'CTE'; Note = 'Результат тот же, что у подзапроса в задании 12. CTE читается легче: сначала дали имя расчёту, потом использовали.' }
  @{ N = 26; Title = 'CASE'; Note = 'CASE работает как if: по условию подставляет слово в новую колонку.' }
  @{ N = 27; Title = 'Работа с датами'; Note = 'DATEDIFF(YEAR) считает смены календарного года, а не полные годы. Поэтому добавлена колонка FullYears с точным расчётом.' }
)

$notes = New-Object System.Collections.Generic.List[string]
$notes.Add("# SQL notes")
$notes.Add("> Учебная БД: PracticeDB. Скрипт создания: init.sql.")
$notes.Add("> Запросы выполнены через sqlcmd скриптом make_notes.ps1.")
$fence = '```'
Invoke-Sql (Join-Path $here "init.sql") | Out-Null

foreach ($t in $tasks) {
  # Задания 16-18 меняют данные, поэтому перед 19 база создаётся заново.
  if ($t.N -eq 19) { Invoke-Sql (Join-Path $here "init.sql") | Out-Null }
  $name = "task{0:D2}.sql" -f $t.N
  $file = Join-Path $here "tasks\$name"
  Write-Host "Задание $($t.N)"
  $sql = (Get-Content $file -Encoding UTF8 -Raw).Trim()
  $result = Invoke-Sql $file
  $notes.Add("")
  $notes.Add(("## Task {0:D2} — {1}" -f $t.N, $t.Title))
  $notes.Add("### SQL"); $notes.Add($fence + "sql"); $notes.Add($sql); $notes.Add($fence)
  $notes.Add("### Результат"); $notes.Add($fence + "text"); $notes.Add($result); $notes.Add($fence)
  $notes.Add("### Вывод"); $notes.Add($t.Note)
}

$notes | Set-Content (Join-Path $here "sql-notes.md") -Encoding UTF8
Write-Host "Готово: database\sql-notes.md"
Write-Host "Для заданий 28-30 выполни один раз и открой новое окно cmd:"
Write-Host "setx PRACTICE_DB_CONNECTION `"Server=$Server;Database=PracticeDB;Integrated Security=True;TrustServerCertificate=True`""
