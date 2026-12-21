using CSharpPracticum.Common;

namespace CSharpPracticum.Tasks.Level2;

/// <summary>Задание 33. LINQ: сотрудники</summary>
[TaskInfo(33, "OrderByDescending, Take, GroupBy, Average, Where")]
public class Task33_Employees : ITask
{
    /// <inheritdoc />
    public string Title => "LINQ: сотрудники";

    /// <inheritdoc />
    public string Description => "LINQ-запросы по списку сотрудников.";

    /// <inheritdoc />
    public string[] Requirements => ["Employee: Name, Age, Salary, Department", "10+ сотрудников", "Топ-3 по зарплате", "Средняя зарплата по отделам", "Старше 30"];

    private static readonly Employee[] Staff =
    [
        new("Анна", 28, 90_000, "IT"), new("Иван", 35, 120_000, "IT"), new("Пётр", 41, 150_000, "IT"),
        new("Елена", 31, 75_000, "HR"), new("Олег", 26, 60_000, "HR"), new("Дарья", 45, 110_000, "Финансы"),
        new("Сергей", 33, 95_000, "Финансы"), new("Ирина", 29, 70_000, "Маркетинг"),
        new("Максим", 38, 85_000, "Маркетинг"), new("Ксения", 24, 55_000, "Маркетинг"),
    ];

    /// <inheritdoc />
    public void Run()
    {
        Console.WriteLine("Топ-3 по зарплате:");
        foreach (Employee e in Staff.OrderByDescending(e => e.Salary).Take(3))
        {
            Console.WriteLine($"  {e.Name}: {e.Salary}");
        }

        Console.WriteLine("Средняя зарплата по отделам:");
        foreach (var group in Staff.GroupBy(e => e.Department))
        {
            Console.WriteLine($"  {group.Key}: {group.Average(e => e.Salary):F0}");
        }

        Console.WriteLine("Старше 30:");
        foreach (Employee e in Staff.Where(e => e.Age > 30))
        {
            Console.WriteLine($"  {e.Name}, {e.Age}");
        }
    }

    private sealed record Employee(string Name, int Age, decimal Salary, string Department);
}
