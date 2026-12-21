using System.Text;

namespace CSharpPracticum.Common;

/// <summary>Вспомогательные методы для ввода и вывода.</summary>
public static class ConsoleHelper
{
    /// <summary>Настраивает кодировку консоли, чтобы кириллица читалась и выводилась.</summary>
    public static void SetupEncoding()
    {
        if (!Console.IsOutputRedirected)
        {
            Console.OutputEncoding = Encoding.UTF8;
        }

        if (OperatingSystem.IsWindows() && !Console.IsInputRedirected)
        {
            Console.InputEncoding = Encoding.Unicode;
        }
    }

    /// <summary>Выводит приглашение и читает строку. Конец ввода даёт пустую строку.</summary>
    /// <param name="prompt">Текст приглашения.</param>
    public static string ReadText(string prompt)
    {
        Console.Write(prompt);
        return Console.ReadLine() ?? string.Empty;
    }

    /// <summary>Читает целое число из диапазона, повторяя запрос при ошибке.</summary>
    /// <param name="prompt">Текст приглашения.</param>
    /// <param name="min">Наименьшее допустимое значение.</param>
    /// <param name="max">Наибольшее допустимое значение.</param>
    /// <exception cref="EndOfStreamException">Ввод закончился.</exception>
    public static int ReadInt(string prompt, int min = int.MinValue, int max = int.MaxValue)
    {
        while (true)
        {
            Console.Write(prompt);
            string line = Console.ReadLine() ?? throw new EndOfStreamException("Ввод закончился.");
            if (int.TryParse(line.Trim(), out int value) && value >= min && value <= max)
            {
                return value;
            }

            Console.WriteLine($"Введите целое число от {min} до {max}.");
        }
    }
}
