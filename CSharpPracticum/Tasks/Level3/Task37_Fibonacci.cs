using System.Diagnostics;
using CSharpPracticum.Common;

namespace CSharpPracticum.Tasks.Level3;

/// <summary>Задание 37. Мемоизация Фибоначчи</summary>
[TaskInfo(37, "Рекурсия, Dictionary.TryGetValue, Stopwatch")]
public class Task37_Fibonacci : ITask
{
    /// <inheritdoc />
    public string Title => "Мемоизация Фибоначчи";

    /// <inheritdoc />
    public string Description => "Мемоизированная функция Фибоначчи.";

    /// <inheritdoc />
    public string[] Requirements => ["Обычная рекурсия", "Мемоизация через Dictionary<int, long>", "Stopwatch при N = 30–35", "Оба времени и разница"];

    private const int N = 32;

    /// <inheritdoc />
    public void Run()
    {
        var watch = Stopwatch.StartNew();
        long plain = Plain(N);
        double plainMs = watch.Elapsed.TotalMilliseconds;

        watch.Restart();
        long memo = Memoized(N, []);
        double memoMs = watch.Elapsed.TotalMilliseconds;

        Console.WriteLine($"Обычная:        F({N}) = {plain}, {plainMs:F3} мс");
        Console.WriteLine($"С мемоизацией:  F({N}) = {memo}, {memoMs:F3} мс");
        Console.WriteLine($"Разница: {plainMs - memoMs:F3} мс");
    }

    /// <summary>Обычная рекурсия, экспоненциальное время.</summary>
    /// <param name="n">Номер числа.</param>
    public static long Plain(int n) => n < 2 ? n : Plain(n - 1) + Plain(n - 2);

    /// <summary>Рекурсия с запоминанием, линейное время.</summary>
    /// <param name="n">Номер числа.</param>
    /// <param name="cache">Уже посчитанные значения.</param>
    public static long Memoized(int n, Dictionary<int, long> cache)
    {
        if (n < 2)
        {
            return n;
        }

        if (!cache.TryGetValue(n, out long value))
        {
            value = Memoized(n - 1, cache) + Memoized(n - 2, cache);
            cache[n] = value;
        }

        return value;
    }
}
