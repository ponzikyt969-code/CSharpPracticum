using CSharpPracticum.Common;

namespace CSharpPracticum.Tasks.Level1;

/// <summary>Задание 4. Чётность числа (два способа)</summary>
[TaskInfo(4, "Оператор %, тернарный оператор ? :")]
public class Task04_EvenOdd : ITask
{
    /// <inheritdoc />
    public string Title => "Чётность числа (два способа)";

    /// <inheritdoc />
    public string Description => "Определить, чётное ли введённое число.";

    /// <inheritdoc />
    public string[] Requirements => ["Способ 1: % 2 == 0", "Способ 2: тернарный оператор", "Два отдельных метода", "Вывести оба результата"];

    /// <inheritdoc />
    public void Run()
    {
        int number = ConsoleHelper.ReadInt("Введите целое число: ");
        Console.WriteLine($"Способ 1 (%): чётное = {IsEvenByRemainder(number)}");
        Console.WriteLine($"Способ 2 (?:): {DescribeByTernary(number)}");
    }

    /// <summary>Проверяет чётность по остатку от деления.</summary>
    /// <param name="number">Число.</param>
    public static bool IsEvenByRemainder(int number) => number % 2 == 0;

    /// <summary>Возвращает словесный ответ через тернарный оператор.</summary>
    /// <param name="number">Число.</param>
    public static string DescribeByTernary(int number) => number % 2 == 0 ? "чётное" : "нечётное";
}
