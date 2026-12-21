using CSharpPracticum.Common;

namespace CSharpPracticum.Tasks.Level2;

/// <summary>Задание 16. Методы расширения для string</summary>
[TaskInfo(16, "this в первом параметре статического метода")]
public class Task16_StringExtensions : ITask
{
    /// <inheritdoc />
    public string Title => "Методы расширения для string";

    /// <inheritdoc />
    public string Description => "Написать extension-методы для string.";

    /// <inheritdoc />
    public string[] Requirements => ["Статический класс StringExtensions", "IsPalindrome, WordCount, ReverseString", "public static с this string", "Показать на 2–3 строках"];

    /// <inheritdoc />
    public void Run()
    {
        foreach (string text in new[] { "abc", "Шалаш", "мама мыла раму" })
        {
            Console.WriteLine($"«{text}»: палиндром={text.IsPalindrome()}, слов={text.WordCount()}, реверс=«{text.ReverseString()}»");
        }
    }
}

/// <summary>Методы расширения для строк.</summary>
public static class StringExtensions
{
    /// <summary>Палиндром без учёта регистра, пробелов и пунктуации.</summary>
    /// <param name="text">Строка.</param>
    public static bool IsPalindrome(this string text) => Level1.Task12_Palindrome.IsPalindrome(text);

    /// <summary>Количество слов, разделённых пробельными символами.</summary>
    /// <param name="text">Строка.</param>
    public static int WordCount(this string text) =>
        text.Split((char[]?)null, StringSplitOptions.RemoveEmptyEntries).Length;

    /// <summary>Строка задом наперёд.</summary>
    /// <param name="text">Строка.</param>
    public static string ReverseString(this string text) => Level1.Task07_ReverseString.Reverse(text);
}
