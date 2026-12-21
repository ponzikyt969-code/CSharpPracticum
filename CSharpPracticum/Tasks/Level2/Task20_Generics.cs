using CSharpPracticum.Common;

namespace CSharpPracticum.Tasks.Level2;

/// <summary>Задание 20. Обобщения: Swap&lt;T&gt; и Max&lt;T&gt;</summary>
[TaskInfo(20, "ref, ограничение where, CompareTo")]
public class Task20_Generics : ITask
{
    /// <inheritdoc />
    public string Title => "Обобщения: Swap<T> и Max<T>";

    /// <inheritdoc />
    public string Description => "Написать обобщённые методы.";

    /// <inheritdoc />
    public string[] Requirements => ["Swap<T>(ref T a, ref T b)", "Max<T> where T : IComparable<T>", "Показать на int, string, double"];

    /// <inheritdoc />
    public void Run()
    {
        Demo(3, 7);
        Demo("яблоко", "банан");
        Demo(2.5, -1.5);
    }

    /// <summary>Меняет значения местами.</summary>
    /// <typeparam name="T">Любой тип.</typeparam>
    /// <param name="a">Первое значение.</param>
    /// <param name="b">Второе значение.</param>
    public static void Swap<T>(ref T a, ref T b) => (a, b) = (b, a);

    /// <summary>Возвращает большее из двух значений.</summary>
    /// <typeparam name="T">Сравнимый тип.</typeparam>
    /// <param name="a">Первое значение.</param>
    /// <param name="b">Второе значение.</param>
    public static T Max<T>(T a, T b)
        where T : IComparable<T> => a.CompareTo(b) >= 0 ? a : b;

    private static void Demo<T>(T a, T b)
        where T : IComparable<T>
    {
        Console.Write($"a={a}, b={b}, Max={Max(a, b)}");
        Swap(ref a, ref b);
        Console.WriteLine($", после Swap: a={a}, b={b}");
    }
}
