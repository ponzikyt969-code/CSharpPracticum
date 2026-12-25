using System.Reflection;
using System.Text;
using Microsoft.Data.SqlClient;
using PracticeDbApp;

Console.OutputEncoding = Encoding.UTF8;
if (OperatingSystem.IsWindows() && !Console.IsInputRedirected)
{
    Console.InputEncoding = Encoding.Unicode;
}

string? connectionString = Environment.GetEnvironmentVariable("PRACTICE_DB_CONNECTION");
if (string.IsNullOrWhiteSpace(connectionString))
{
    Console.WriteLine("Задайте переменную окружения PRACTICE_DB_CONNECTION и откройте новое окно терминала.");
    return;
}

var tasks = Assembly.GetExecutingAssembly().GetTypes()
    .Where(t => typeof(IDbTask).IsAssignableFrom(t) && t is { IsClass: true, IsAbstract: false })
    .Select(t => (IDbTask)Activator.CreateInstance(t)!)
    .OrderBy(t => t.Number)
    .ToList();

while (true)
{
    Console.WriteLine();
    tasks.ForEach(t => Console.WriteLine($"{t.Number}. {t.Title}"));
    Console.Write("0. Выход\nВыберите задание: ");
    string? choice = Console.ReadLine()?.Trim();
    if (choice is null or "0")
    {
        return;
    }

    IDbTask? task = tasks.FirstOrDefault(t => t.Number.ToString() == choice);
    if (task is null)
    {
        Console.WriteLine("Нет такого задания.");
        continue;
    }

    try
    {
        await task.RunAsync(connectionString);
    }
    catch (SqlException ex)
    {
        Console.WriteLine($"Ошибка SQL {ex.Number}: {ex.Message}");
    }
    catch (ArgumentException ex)
    {
        Console.WriteLine($"Ошибка: {ex.Message}");
    }
}
