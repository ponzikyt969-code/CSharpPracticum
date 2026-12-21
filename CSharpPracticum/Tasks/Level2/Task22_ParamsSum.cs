using CSharpPracticum.Common;

namespace CSharpPracticum.Tasks.Level2;

/// <summary>Задание 22. params и перегрузка</summary>
[TaskInfo(22, "params, foreach")]
public class Task22_ParamsSum : ITask
{
    /// <inheritdoc />
    public string Title => "params и перегрузка";

    /// <inheritdoc />
    public string Description => "Метод суммы с params и его перегрузка.";

    /// <inheritdoc />
    public string[] Requirements => ["Sum(params int[] numbers)", "Перегрузка для массива", "Sum(1,2,3), Sum(new[]{1,2,3}), Sum()", "Пустой вызов даёт 0"];

    /// <inheritdoc />
    public void Run()
    {
        Console.WriteLine($"Sum(1, 2, 3) = {Sum(1, 2, 3)}");
        Console.WriteLine($"Sum(new[] {{ 1, 2, 3 }}) = {Sum(new[] { 1, 2, 3 })}");
        Console.WriteLine($"Sum() = {Sum()}");
    }

    // C# не позволяет объявить рядом Sum(params int[]) и Sum(int[]): сигнатуры совпадают.
    // Один метод с params принимает и список чисел, и готовый массив.
    // Перегрузкой служит вариант для IEnumerable<int> (массивы, списки и другие коллекции).

    /// <summary>Сумма произвольного числа аргументов или массива.</summary>
    /// <param name="numbers">Числа.</param>
    public static int Sum(params int[] numbers) => Sum((IEnumerable<int>)numbers);

    /// <summary>Перегрузка для любой последовательности.</summary>
    /// <param name="numbers">Числа.</param>
    public static int Sum(IEnumerable<int> numbers)
    {
        int total = 0;
        foreach (int number in numbers)
        {
            total += number;
        }

        return total;
    }
}
