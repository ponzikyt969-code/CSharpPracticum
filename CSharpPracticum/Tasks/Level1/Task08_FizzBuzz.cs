using CSharpPracticum.Common;

namespace CSharpPracticum.Tasks.Level1;

/// <summary>Задание 8. FizzBuzz 1–100</summary>
[TaskInfo(8, "for, оператор %")]
public class Task08_FizzBuzz : ITask
{
    /// <inheritdoc />
    public string Title => "FizzBuzz 1–100";

    /// <inheritdoc />
    public string Description => "Вывести числа 1–100 с заменами.";

    /// <inheritdoc />
    public string[] Requirements => ["Кратно 3: Fizz", "Кратно 5: Buzz", "Кратно 15: FizzBuzz", "Сначала проверять 15"];

    /// <inheritdoc />
    public void Run()
    {
        for (int i = 1; i <= 100; i++)
        {
            Console.WriteLine(Convert(i));
        }
    }

    /// <summary>Возвращает слово или само число по правилам FizzBuzz.</summary>
    /// <param name="number">Число.</param>
    public static string Convert(int number)
    {
        if (number % 15 == 0)
        {
            return "FizzBuzz";
        }

        if (number % 3 == 0)
        {
            return "Fizz";
        }

        return number % 5 == 0 ? "Buzz" : number.ToString();
    }
}
