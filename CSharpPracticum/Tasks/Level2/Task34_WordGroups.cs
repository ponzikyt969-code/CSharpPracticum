using CSharpPracticum.Common;

namespace CSharpPracticum.Tasks.Level2;

/// <summary>Задание 34. LINQ: слова по первой букве</summary>
[TaskInfo(34, "GroupBy, OrderBy, string.Join")]
public class Task34_WordGroups : ITask
{
    /// <inheritdoc />
    public string Title => "LINQ: слова по первой букве";

    /// <inheritdoc />
    public string Description => "Сгруппировать слова по первой букве.";

    /// <inheritdoc />
    public string[] Requirements => ["10+ слов", "GroupBy(w => w[0])", "Группы по алфавиту", "Слова внутри по алфавиту", "Вывод «Буква: слова»"];

    /// <inheritdoc />
    public void Run()
    {
        string[] words =
        [
            "вишня", "арбуз", "банан", "абрикос", "груша", "виноград",
            "брусника", "ананас", "гранат", "дыня", "айва",
        ];

        foreach (var group in words.GroupBy(w => w[0]).OrderBy(g => g.Key))
        {
            Console.WriteLine($"{char.ToUpper(group.Key)}: {string.Join(", ", group.OrderBy(w => w))}");
        }
    }
}
