using CSharpPracticum.Common;

namespace CSharpPracticum.Tasks.Level1;

/// <summary>Задание 2. Переменные примитивных типов</summary>
[TaskInfo(2, "GetType().Name, nameof")]
public class Task02_Primitives : ITask
{
    /// <inheritdoc />
    public string Title => "Переменные примитивных типов";

    /// <inheritdoc />
    public string Description => "Объявить переменные примитивных типов и вывести значения и типы.";

    /// <inheritdoc />
    public string[] Requirements => ["int, long, double, float, decimal, bool, char, string", "Для каждой вывести значение и GetType().Name", "decimal с суффиксом m, float с f"];

    /// <inheritdoc />
    public void Run()
    {
        int age = 19;
        long population = 8_000_000_000L;
        double pi = 3.14159265358979;
        float ratio = 1.5f;
        decimal price = 199.99m;
        bool isStudent = true;
        char grade = 'A';
        string city = "Волгоград";

        Print(nameof(age), age);
        Print(nameof(population), population);
        Print(nameof(pi), pi);
        Print(nameof(ratio), ratio);
        Print(nameof(price), price);
        Print(nameof(isStudent), isStudent);
        Print(nameof(grade), grade);
        Print(nameof(city), city);
    }

    private static void Print(string name, object value) =>
        Console.WriteLine($"{name} = {value} ({value.GetType().Name})");
}
