using CSharpPracticum.Common;

namespace CSharpPracticum.Tasks.Level2;

/// <summary>Задание 18. TryParse и try/catch</summary>
[TaskInfo(18, "int.TryParse, int.Parse, FormatException, OverflowException")]
public class Task18_SafeParse : ITask
{
    /// <inheritdoc />
    public string Title => "TryParse и try/catch";

    /// <inheritdoc />
    public string Description => "Сравнить два способа обработки неверного ввода.";

    /// <inheritdoc />
    public string[] Requirements => ["int.TryParse с out", "int.Parse в try/catch с FormatException", "Два отдельных метода", "Показать на верном и неверном вводе"];

    /// <inheritdoc />
    public void Run()
    {
        foreach (string input in new[] { "123", "abc", "99999999999" })
        {
            bool first = ParseWithTryParse(input, out int a);
            bool second = ParseWithTryCatch(input, out int b);
            Console.WriteLine($"«{input}»: TryParse → {first}, {a}; try/catch → {second}, {b}");
        }
    }

    /// <summary>Разбор без исключений.</summary>
    /// <param name="text">Строка.</param>
    /// <param name="value">Результат или 0.</param>
    public static bool ParseWithTryParse(string text, out int value) => int.TryParse(text, out value);

    /// <summary>Разбор с перехватом исключений.</summary>
    /// <param name="text">Строка.</param>
    /// <param name="value">Результат или 0.</param>
    public static bool ParseWithTryCatch(string text, out int value)
    {
        try
        {
            value = int.Parse(text);
            return true;
        }
        catch (FormatException)
        {
            value = 0;
            return false;
        }
        catch (OverflowException)
        {
            value = 0;
            return false;
        }
    }
}
