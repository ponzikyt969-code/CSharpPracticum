using CSharpPracticum.Common;

namespace CSharpPracticum.Tasks.Level2;

/// <summary>Задание 23. Nullable-типы, ?? и ?.</summary>
[TaskInfo(23, "int?, ??, ?., TryGetValue")]
public class Task23_Nullables : ITask
{
    /// <inheritdoc />
    public string Title => "Nullable-типы, ?? и ?.";

    /// <inheritdoc />
    public string Description => "Показать работу с nullable.";

    /// <inheritdoc />
    public string[] Requirements => ["int? FindValue(string key)", "?? для значения по умолчанию", "?. для объекта, который может быть null", "HasValue и Value"];

    private static readonly Dictionary<string, int> Values = new() { ["apple"] = 5, ["pear"] = 3 };

    /// <inheritdoc />
    public void Run()
    {
        foreach (string key in new[] { "apple", "banana" })
        {
            int? found = FindValue(key);
            string text = found.HasValue ? $"найдено {found.Value}" : "не найдено";
            Console.WriteLine($"{key}: {text}; со значением по умолчанию: {found ?? 0}");

            Box? box = found is null ? null : new Box(found.Value);
            Console.WriteLine($"  box?.Size = {box?.Size.ToString() ?? "null"}");
        }
    }

    /// <summary>Ищет значение по ключу.</summary>
    /// <param name="key">Ключ.</param>
    /// <returns>Значение или <c>null</c>.</returns>
    public static int? FindValue(string key) => Values.TryGetValue(key, out int value) ? value : null;

    private sealed record Box(int Size);
}
