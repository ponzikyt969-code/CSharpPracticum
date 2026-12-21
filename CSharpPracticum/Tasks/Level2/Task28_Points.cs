using CSharpPracticum.Common;

namespace CSharpPracticum.Tasks.Level2;

/// <summary>Задание 28. Equals и GetHashCode для Point</summary>
[TaskInfo(28, "HashCode.Combine, HashSet")]
public class Task28_Points : ITask
{
    /// <inheritdoc />
    public string Title => "Equals и GetHashCode для Point";

    /// <inheritdoc />
    public string Description => "Переопределить равенство для Point.";

    /// <inheritdoc />
    public string[] Requirements => ["Equals(object) и GetHashCode", "IEquatable<Point>", "Точки с одинаковыми координатами равны", "Дубликат в HashSet не увеличивает Count"];

    /// <inheritdoc />
    public void Run()
    {
        var a = new Point(1, 2);
        var b = new Point(1, 2);
        Console.WriteLine($"a.Equals(b) = {a.Equals(b)}");

        var set = new HashSet<Point> { a };
        set.Add(b);
        set.Add(new Point(3, 4));
        Console.WriteLine($"В HashSet элементов: {set.Count}");
    }
}

/// <summary>Неизменяемая точка.</summary>
/// <param name="x">Координата X.</param>
/// <param name="y">Координата Y.</param>
public class Point(int x, int y) : IEquatable<Point>
{
    /// <summary>Координата X.</summary>
    public int X { get; } = x;

    /// <summary>Координата Y.</summary>
    public int Y { get; } = y;

    /// <inheritdoc />
    public bool Equals(Point? other) => other is not null && X == other.X && Y == other.Y;

    /// <inheritdoc />
    public override bool Equals(object? obj) => Equals(obj as Point);

    /// <inheritdoc />
    public override int GetHashCode() => HashCode.Combine(X, Y);
}
