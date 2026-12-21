using System.Diagnostics;
using System.Text;
using CSharpPracticum.Common;

namespace CSharpPracticum.Tasks.Level2;

/// <summary>Задание 17. StringBuilder и конкатенация</summary>
[TaskInfo(17, "Stopwatch, StringBuilder.Append")]
public class Task17_StringBuilderBenchmark : ITask
{
    /// <inheritdoc />
    public string Title => "StringBuilder и конкатенация";

    /// <inheritdoc />
    public string Description => "Сравнить скорость + и StringBuilder.";

    /// <inheritdoc />
    public string[] Requirements => ["10 000 чисел двумя способами", "Stopwatch", "Вывести оба времени и разницу", "Объяснить в комментарии"];

    private const int Count = 10_000;

    /// <inheritdoc />
    public void Run()
    {
        var watch = Stopwatch.StartNew();
        string plain = Concatenate(Count);
        double plainMs = watch.Elapsed.TotalMilliseconds;

        watch.Restart();
        string built = Build(Count);
        double builtMs = watch.Elapsed.TotalMilliseconds;

        Console.WriteLine($"Конкатенация +: {plainMs:F2} мс");
        Console.WriteLine($"StringBuilder:  {builtMs:F2} мс");
        Console.WriteLine($"Разница: {plainMs - builtMs:F2} мс");
        Console.WriteLine($"Строки равны: {plain == built}");
    }

    private static string Concatenate(int count)
    {
        // Строки неизменяемы: каждый += создаёт новую строку и копирует в неё всю старую,
        // поэтому общая работа растёт квадратично.
        string result = string.Empty;
        for (int i = 0; i < count; i++)
        {
            result += i;
        }

        return result;
    }

    private static string Build(int count)
    {
        // StringBuilder дописывает в буфер и не копирует всё заново на каждом шаге.
        var builder = new StringBuilder();
        for (int i = 0; i < count; i++)
        {
            builder.Append(i);
        }

        return builder.ToString();
    }
}
