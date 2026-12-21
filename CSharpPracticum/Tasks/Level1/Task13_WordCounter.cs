using System.Text.RegularExpressions;
using CSharpPracticum.Common;

namespace CSharpPracticum.Tasks.Level1;

/// <summary>Задание 13. Счётчик слов (Dictionary)</summary>
[TaskInfo(13, "Regex, TryGetValue, OrderByDescending")]
public class Task13_WordCounter : ITask
{
    /// <inheritdoc />
    public string Title => "Счётчик слов (Dictionary)";

    /// <inheritdoc />
    public string Description => "Посчитать, сколько раз каждое слово встречается в тексте.";

    /// <inheritdoc />
    public string[] Requirements => ["Dictionary<string, int>", "Делить по пробелам и пунктуации", "Нижний регистр", "Сортировать по убыванию количества"];

    private const string Sample = "Кот спит, а пёс не спит. Кот ест! Пёс смотрит: кот спит?";

    /// <inheritdoc />
    public void Run()
    {
        string text = ConsoleHelper.ReadText("Текст (Enter — тестовый): ");
        if (string.IsNullOrWhiteSpace(text))
        {
            text = Sample;
            Console.WriteLine(text);
        }

        foreach (var (word, count) in CountWords(text).OrderByDescending(p => p.Value).ThenBy(p => p.Key))
        {
            Console.WriteLine($"{word} → {count}");
        }
    }

    /// <summary>Считает слова без учёта регистра.</summary>
    /// <param name="text">Текст.</param>
    public static Dictionary<string, int> CountWords(string text)
    {
        var counts = new Dictionary<string, int>();
        foreach (Match match in Regex.Matches(text.ToLower(), @"[\p{L}\p{Nd}]+"))
        {
            counts.TryGetValue(match.Value, out int current);
            counts[match.Value] = current + 1;
        }

        return counts;
    }
}
