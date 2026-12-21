using CSharpPracticum.Common;

namespace CSharpPracticum.Tasks.Level1;

/// <summary>Задание 5. Таблица умножения 10×10</summary>
[TaskInfo(5, "for, выравнивание {value,4}")]
public class Task05_MultiplicationTable : ITask
{
    /// <inheritdoc />
    public string Title => "Таблица умножения 10×10";

    /// <inheritdoc />
    public string Description => "Вывести таблицу умножения 10×10.";

    /// <inheritdoc />
    public string[] Requirements => ["Вложенные циклы for", "Выровнять столбцы"];

    private const int Size = 10;

    /// <inheritdoc />
    public void Run()
    {
        Console.Write("    ");
        for (int column = 1; column <= Size; column++)
        {
            Console.Write($"{column,4}");
        }

        Console.WriteLine();
        for (int row = 1; row <= Size; row++)
        {
            Console.Write($"{row,3}|");
            for (int column = 1; column <= Size; column++)
            {
                Console.Write($"{row * column,4}");
            }

            Console.WriteLine();
        }
    }
}
