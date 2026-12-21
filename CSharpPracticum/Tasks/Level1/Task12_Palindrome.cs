using CSharpPracticum.Common;

namespace CSharpPracticum.Tasks.Level1;

/// <summary>Задание 12. Палиндром</summary>
[TaskInfo(12, "char.IsLetterOrDigit, char.ToLower, два указателя")]
public class Task12_Palindrome : ITask
{
    /// <inheritdoc />
    public string Title => "Палиндром";

    /// <inheritdoc />
    public string Description => "Проверить, является ли строка палиндромом.";

    /// <inheritdoc />
    public string[] Requirements => ["Игнорировать регистр", "Игнорировать пробелы и пунктуацию", "Без LINQ Reverse", "Пустая строка и один символ: палиндром"];

    /// <inheritdoc />
    public void Run()
    {
        string text = ConsoleHelper.ReadText("Введите строку: ");
        Console.WriteLine($"Палиндром: {IsPalindrome(text)}");
    }

    /// <summary>Сравнивает буквы и цифры с двух концов строки.</summary>
    /// <param name="text">Проверяемая строка.</param>
    public static bool IsPalindrome(string text)
    {
        int left = 0;
        int right = text.Length - 1;
        while (left < right)
        {
            if (!char.IsLetterOrDigit(text[left]))
            {
                left++;
            }
            else if (!char.IsLetterOrDigit(text[right]))
            {
                right--;
            }
            else if (char.ToLower(text[left++]) != char.ToLower(text[right--]))
            {
                return false;
            }
        }

        return true;
    }
}
