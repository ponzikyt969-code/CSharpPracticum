using CSharpPracticum.Common;

namespace CSharpPracticum.Tasks.Level1;

/// <summary>Задание 3. Калькулятор с делением на ноль</summary>
[TaskInfo(3, "switch, double.TryParse")]
public class Task03_Calculator : ITask
{
    /// <inheritdoc />
    public string Title => "Калькулятор с делением на ноль";

    /// <inheritdoc />
    public string Description => "Принять два числа и оператор (+ - * /), вывести результат.";

    /// <inheritdoc />
    public string[] Requirements => ["switch для оператора", "Не падать при делении на ноль", "Неверный оператор: «Неизвестная операция»", "double.TryParse для чисел"];

    /// <inheritdoc />
    public void Run()
    {
        if (!TryReadNumber("Первое число: ", out double a))
        {
            return;
        }

        string operation = ConsoleHelper.ReadText("Оператор (+ - * /): ").Trim();
        if (!TryReadNumber("Второе число: ", out double b))
        {
            return;
        }

        Console.WriteLine(Calculate(a, operation, b));
    }

    /// <summary>Выполняет операцию и возвращает результат или сообщение об ошибке.</summary>
    /// <param name="a">Первое число.</param>
    /// <param name="operation">Оператор.</param>
    /// <param name="b">Второе число.</param>
    public static string Calculate(double a, string operation, double b) => operation switch
    {
        "+" => $"Результат: {a + b}",
        "-" => $"Результат: {a - b}",
        "*" => $"Результат: {a * b}",
        "/" => b == 0 ? "Ошибка: деление на ноль" : $"Результат: {a / b}",
        _ => "Неизвестная операция",
    };

    private static bool TryReadNumber(string prompt, out double number)
    {
        // Принимаем и точку, и запятую независимо от настроек системы.
        string text = ConsoleHelper.ReadText(prompt).Trim().Replace(',', '.');
        bool ok = double.TryParse(text, System.Globalization.CultureInfo.InvariantCulture, out number);
        if (!ok)
        {
            Console.WriteLine("Это не число.");
        }

        return ok;
    }
}
