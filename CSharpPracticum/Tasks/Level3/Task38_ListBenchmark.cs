using System.Diagnostics;
using CSharpPracticum.Common;

namespace CSharpPracticum.Tasks.Level3;

/// <summary>Задание 38. List&lt;T&gt; и LinkedList&lt;T&gt;</summary>
[TaskInfo(38, "List.Insert, LinkedList.AddBefore")]
public class Task38_ListBenchmark : ITask
{
    /// <inheritdoc />
    public string Title => "List<T> и LinkedList<T>";

    /// <inheritdoc />
    public string Description => "Сравнить вставку в середину.";

    /// <inheritdoc />
    public string[] Requirements => ["По 100 000 элементов", "Вставить 1000 в середину", "Stopwatch", "Объяснить результат в комментарии"];

    private const int Size = 100_000;
    private const int Inserts = 1000;

    /// <inheritdoc />
    public void Run()
    {
        var list = Enumerable.Range(0, Size).ToList();
        var linked = new LinkedList<int>(list);

        var watch = Stopwatch.StartNew();
        for (int i = 0; i < Inserts; i++)
        {
            list.Insert(list.Count / 2, i);
        }

        double listMs = watch.Elapsed.TotalMilliseconds;

        // Узел в середине ищем один раз: поиск по LinkedList стоит O(n).
        watch.Restart();
        LinkedListNode<int> middle = linked.First!;
        for (int i = 0; i < Size / 2; i++)
        {
            middle = middle.Next!;
        }

        for (int i = 0; i < Inserts; i++)
        {
            linked.AddBefore(middle, i);
        }

        double linkedMs = watch.Elapsed.TotalMilliseconds;

        // List сдвигает половину массива на каждой вставке: O(n).
        // LinkedList при известном узле меняет только ссылки: O(1),
        // зато доступа по индексу у него нет и поиск узла стоит O(n).
        Console.WriteLine($"List<int>:       {listMs:F3} мс");
        Console.WriteLine($"LinkedList<int>: {linkedMs:F3} мс (вместе с поиском середины)");
    }
}
