using CSharpPracticum.Common;

namespace CSharpPracticum.Tasks.Level1;

/// <summary>Задание 6. Сумма цифр числа</summary>
[TaskInfo(6, "Math.Abs, long.ToString, % и /")]
public class Task06_DigitSum : ITask
{
    /// <inheritdoc />
    public string Title => "Сумма цифр числа";

    /// <inheritdoc />
    public string Description => "Найти сумму цифр введённого числа двумя способами.";

    /// <inheritdoc />
    public string[] Requirements => ["Через строку и int.Parse", "Через цикл while и % 10", "Два отдельных метода", "Для отрицательных брать модуль"];

    /// <inheritdoc />
    public void Run()
    {
        int number = ConsoleHelper.ReadInt("Введите целое число: ");
        Console.WriteLine($"Через строку: {SumByString(number)}");
        Console.WriteLine($"Через арифметику: {SumByMath(number)}");
    }

    /// <summary>Считает сумму цифр, перебирая символы строки.</summary>
    /// <param name="number">Число.</param>
    public static int SumByString(int number)
    {
        int sum = 0;
        // long нужен, чтобы модуль int.MinValue не вызвал переполнение.
        foreach (char digit in Math.Abs((long)number).ToString())
        {
            sum += int.Parse(digit.ToString());
        }

        return sum;
    }

    /// <summary>Считает сумму цифр арифметически.</summary>
    /// <param name="number">Число.</param>
    public static int SumByMath(int number)
    {
        long rest = Math.Abs((long)number);
        int sum = 0;
        while (rest > 0)
        {
            sum += (int)(rest % 10);
            rest /= 10;
        }

        return sum;
    }
}
