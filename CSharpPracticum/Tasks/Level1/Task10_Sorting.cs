using System.Diagnostics;
using CSharpPracticum.Common;

namespace CSharpPracticum.Tasks.Level1;

/// <summary>Задание 10. Сортировка пузырьком и вставками</summary>
[TaskInfo(10, "Stopwatch, копирование массива через диапазон [..]")]
public class Task10_Sorting : ITask
{
    /// <inheritdoc />
    public string Title => "Сортировка пузырьком и вставками";

    /// <inheritdoc />
    public string Description => "Отсортировать массив двумя алгоритмами и замерить время.";

    /// <inheritdoc />
    public string[] Requirements => ["BubbleSort и InsertionSort отдельно", "Без LINQ и Array.Sort", "Stopwatch на 10 000 элементов", "Вывести оба времени"];

    /// <inheritdoc />
    public void Run()
    {
        int[] source = new int[10_000];
        for (int i = 0; i < source.Length; i++)
        {
            source[i] = Random.Shared.Next(100_000);
        }

        int[] first = source[..];
        int[] second = source[..];

        var watch = Stopwatch.StartNew();
        BubbleSort(first);
        Console.WriteLine($"Пузырьком: {watch.Elapsed.TotalMilliseconds:F1} мс");

        watch.Restart();
        InsertionSort(second);
        Console.WriteLine($"Вставками: {watch.Elapsed.TotalMilliseconds:F1} мс");

        Console.WriteLine($"Результаты совпадают: {first.AsSpan().SequenceEqual(second)}");
    }

    /// <summary>Сортировка пузырьком.</summary>
    /// <param name="array">Массив, сортируется на месте.</param>
    public static void BubbleSort(int[] array)
    {
        for (int end = array.Length - 1; end > 0; end--)
        {
            bool swapped = false;
            for (int i = 0; i < end; i++)
            {
                if (array[i] > array[i + 1])
                {
                    (array[i], array[i + 1]) = (array[i + 1], array[i]);
                    swapped = true;
                }
            }

            if (!swapped)
            {
                return;
            }
        }
    }

    /// <summary>Сортировка вставками.</summary>
    /// <param name="array">Массив, сортируется на месте.</param>
    public static void InsertionSort(int[] array)
    {
        for (int i = 1; i < array.Length; i++)
        {
            int current = array[i];
            int j = i - 1;
            while (j >= 0 && array[j] > current)
            {
                array[j + 1] = array[j];
                j--;
            }

            array[j + 1] = current;
        }
    }
}
