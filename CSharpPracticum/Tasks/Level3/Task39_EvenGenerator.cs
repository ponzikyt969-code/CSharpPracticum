using CSharpPracticum.Common;

namespace CSharpPracticum.Tasks.Level3;

/// <summary>Задание 39. yield return: чётные числа</summary>
[TaskInfo(39, "yield return, IEnumerable<T>")]
public class Task39_EvenGenerator : ITask
{
    /// <inheritdoc />
    public string Title => "yield return: чётные числа";

    /// <inheritdoc />
    public string Description => "Генератор чётных чисел.";

    /// <inheritdoc />
    public string[] Requirements => ["IEnumerable<int> GetEvenNumbers(int max)", "yield return без списка", "Показать в foreach", "Показать ленивость"];

    /// <inheritdoc />
    public void Run()
    {
        int max = ConsoleHelper.ReadInt("До какого числа (0–100): ", 0, 100);
        foreach (int number in GetEvenNumbers(max))
        {
            Console.WriteLine($"  получено в foreach: {number}");
        }
    }

    /// <summary>Чётные числа от 0 до <paramref name="max"/> включительно.</summary>
    /// <param name="max">Верхняя граница.</param>
    public static IEnumerable<int> GetEvenNumbers(int max)
    {
        for (int i = 0; i <= max; i += 2)
        {
            Console.WriteLine($"генератор: готовлю {i}");
            yield return i;
        }
    }
}
