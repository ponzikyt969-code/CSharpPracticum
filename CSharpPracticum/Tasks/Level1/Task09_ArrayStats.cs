using CSharpPracticum.Common;

namespace CSharpPracticum.Tasks.Level1;

/// <summary>Задание 9. Массивы: min/max/sum/avg</summary>
[TaskInfo(9, "Random.Shared, foreach")]
public class Task09_ArrayStats : ITask
{
    /// <inheritdoc />
    public string Title => "Массивы: min/max/sum/avg";

    /// <inheritdoc />
    public string Description => "Найти минимум, максимум, сумму и среднее массива.";

    /// <inheritdoc />
    public string[] Requirements => ["Случайные числа 1–100, размер 20", "Без LINQ", "Четыре отдельных метода", "Пустой массив не роняет программу"];

    /// <inheritdoc />
    public void Run()
    {
        int[] numbers = new int[20];
        for (int i = 0; i < numbers.Length; i++)
        {
            numbers[i] = Random.Shared.Next(1, 101);
        }

        Console.WriteLine($"Массив: {string.Join(", ", numbers)}");
        Console.WriteLine($"Минимум: {Min(numbers)}");
        Console.WriteLine($"Максимум: {Max(numbers)}");
        Console.WriteLine($"Сумма: {Sum(numbers)}");
        Console.WriteLine($"Среднее: {Average(numbers):F2}");
    }

    /// <summary>Минимум; для пустого массива 0.</summary>
    /// <param name="numbers">Массив.</param>
    public static int Min(int[] numbers)
    {
        int min = numbers.Length == 0 ? 0 : numbers[0];
        foreach (int n in numbers)
        {
            if (n < min)
            {
                min = n;
            }
        }

        return min;
    }

    /// <summary>Максимум; для пустого массива 0.</summary>
    /// <param name="numbers">Массив.</param>
    public static int Max(int[] numbers)
    {
        int max = numbers.Length == 0 ? 0 : numbers[0];
        foreach (int n in numbers)
        {
            if (n > max)
            {
                max = n;
            }
        }

        return max;
    }

    /// <summary>Сумма элементов.</summary>
    /// <param name="numbers">Массив.</param>
    public static long Sum(int[] numbers)
    {
        long sum = 0;
        foreach (int n in numbers)
        {
            sum += n;
        }

        return sum;
    }

    /// <summary>Среднее; для пустого массива 0.</summary>
    /// <param name="numbers">Массив.</param>
    public static double Average(int[] numbers) =>
        numbers.Length == 0 ? 0 : (double)Sum(numbers) / numbers.Length;
}
