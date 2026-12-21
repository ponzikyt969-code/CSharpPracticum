using CSharpPracticum.Common;

namespace CSharpPracticum.Tasks.Level3;

/// <summary>Задание 36. Дубликаты в List</summary>
[TaskInfo(36, "HashSet.Contains, GroupBy")]
public class Task36_Duplicates : ITask
{
    /// <inheritdoc />
    public string Title => "Дубликаты в List";

    /// <inheritdoc />
    public string Description => "Найти дубликаты двумя способами.";

    /// <inheritdoc />
    public string[] Requirements => ["Через HashSet<int>", "Через GroupBy и Where", "Два отдельных метода", "Показать на списке с повторами"];

    /// <inheritdoc />
    public void Run()
    {
        List<int> numbers = [1, 2, 3, 2, 4, 5, 1, 2, 6, 5];
        Console.WriteLine($"Список: {string.Join(", ", numbers)}");
        Console.WriteLine($"HashSet: {string.Join(", ", FindWithHashSet(numbers))}");
        Console.WriteLine($"GroupBy: {string.Join(", ", FindWithGroupBy(numbers))}");
    }

    /// <summary>Дубликаты через множество просмотренных.</summary>
    /// <param name="numbers">Числа.</param>
    public static List<int> FindWithHashSet(IEnumerable<int> numbers)
    {
        var seen = new HashSet<int>();
        var duplicates = new HashSet<int>();
        foreach (int number in numbers)
        {
            if (seen.Contains(number))
            {
                duplicates.Add(number);
            }
            else
            {
                seen.Add(number);
            }
        }

        return duplicates.Order().ToList();
    }

    /// <summary>Дубликаты через группировку.</summary>
    /// <param name="numbers">Числа.</param>
    public static List<int> FindWithGroupBy(IEnumerable<int> numbers) =>
        numbers.GroupBy(x => x).Where(g => g.Count() > 1).Select(g => g.Key).Order().ToList();
}
