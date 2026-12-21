using System.Diagnostics;
using CSharpPracticum.Common;

namespace CSharpPracticum.Tasks.Level3;

/// <summary>Задание 41. Task.WhenAll: 10 задач</summary>
[TaskInfo(41, "Task.WhenAll, Stopwatch")]
public class Task41_WhenAll : ITask
{
    /// <inheritdoc />
    public string Title => "Task.WhenAll: 10 задач";

    /// <inheritdoc />
    public string Description => "Сравнить параллельное и последовательное выполнение.";

    /// <inheritdoc />
    public string[] Requirements => ["WorkAsync(id) с Task.Delay(500)", "Последовательно в цикле", "Параллельно через WhenAll", "Замерить и объяснить"];

    /// <inheritdoc />
    public void Run() => RunAsync().GetAwaiter().GetResult();

    private static async Task<int> WorkAsync(int id)
    {
        await Task.Delay(500);
        return id;
    }

    private static async Task RunAsync()
    {
        var watch = Stopwatch.StartNew();
        var sequential = new List<int>();
        for (int id = 1; id <= 10; id++)
        {
            sequential.Add(await WorkAsync(id));
        }

        Console.WriteLine($"Последовательно: {watch.ElapsedMilliseconds} мс");

        watch.Restart();
        int[] parallel = await Task.WhenAll(Enumerable.Range(1, 10).Select(WorkAsync));
        Console.WriteLine($"Параллельно:     {watch.ElapsedMilliseconds} мс");

        // Последовательно ожидания складываются (10 × 500 мс),
        // в WhenAll все задержки идут одновременно (около 500 мс).
        Console.WriteLine($"Результаты одинаковые: {sequential.SequenceEqual(parallel)}");
    }
}
