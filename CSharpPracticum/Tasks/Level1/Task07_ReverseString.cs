using CSharpPracticum.Common;

namespace CSharpPracticum.Tasks.Level1;

/// <summary>Задание 7. Реверс строки без LINQ</summary>
[TaskInfo(7, "ToCharArray, обмен через кортеж")]
public class Task07_ReverseString : ITask
{
    /// <inheritdoc />
    public string Title => "Реверс строки без LINQ";

    /// <inheritdoc />
    public string Description => "Перевернуть введённую строку.";

    /// <inheritdoc />
    public string[] Requirements => ["Без Array.Reverse и LINQ", "char[] и обмен элементов", "Пустая строка и один символ обрабатываются"];

    /// <inheritdoc />
    public void Run()
    {
        string text = ConsoleHelper.ReadText("Введите строку: ");
        Console.WriteLine($"«{text}» → «{Reverse(text)}»");
    }

    /// <summary>Переворачивает строку, меняя символы местами с двух концов.</summary>
    /// <param name="text">Исходная строка.</param>
    public static string Reverse(string text)
    {
        char[] chars = text.ToCharArray();
        for (int left = 0, right = chars.Length - 1; left < right; left++, right--)
        {
            (chars[left], chars[right]) = (chars[right], chars[left]);
        }

        return new string(chars);
    }
}
