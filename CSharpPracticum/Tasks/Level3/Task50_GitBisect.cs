using CSharpPracticum.Common;

namespace CSharpPracticum.Tasks.Level3;

/// <summary>Задание 50. Git: поиск плохого коммита через bisect</summary>
[TaskInfo(50, "git bisect")]
public class Task50_GitBisect : ITask
{
    /// <inheritdoc />
    public string Title => "Git: поиск плохого коммита через bisect";

    /// <inheritdoc />
    public string Description => "Найти «плохой» коммит.";

    /// <inheritdoc />
    public string[] Requirements => ["10+ коммитов", "Сломать функцию в среднем коммите", "git bisect start, bad, good", "Найти коммит и выполнить reset"];

    /// <inheritdoc />
    public void Run()
    {
        Console.WriteLine($"Функция для бисекции: SumUpTo(10) = {SumUpTo(10)} (ожидается 55)\n");
        GitNotesReader.PrintSection(50);
    }

    /// <summary>Сумма чисел от 1 до <paramref name="n"/>.</summary>
    /// <param name="n">Верхняя граница.</param>
    public static int SumUpTo(int n)
    {
        int sum = 0;
        for (int i = 1; i <= n; i++)
        {
            sum += i;
        }

        return sum;
    }
}
