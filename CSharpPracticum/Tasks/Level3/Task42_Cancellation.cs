using CSharpPracticum.Common;

namespace CSharpPracticum.Tasks.Level3;

/// <summary>Задание 42. CancellationToken: отмена</summary>
[TaskInfo(42, "CancellationTokenSource.CancelAfter")]
public class Task42_Cancellation : ITask
{
    /// <inheritdoc />
    public string Title => "CancellationToken: отмена";

    /// <inheritdoc />
    public string Description => "Долгая операция с отменой.";

    /// <inheritdoc />
    public string[] Requirements => ["LongOperationAsync(token): 10 раз Task.Delay(500, token)", "Отменить через 2 секунды", "Обработать OperationCanceledException", "Вывести «операция отменена»"];

    /// <inheritdoc />
    public void Run() => RunAsync().GetAwaiter().GetResult();

    /// <summary>Десять шагов по 500 мс с проверкой отмены.</summary>
    /// <param name="token">Токен отмены.</param>
    public static async Task LongOperationAsync(CancellationToken token)
    {
        for (int step = 1; step <= 10; step++)
        {
            await Task.Delay(500, token);
            Console.WriteLine($"Шаг {step} из 10");
        }
    }

    private static async Task RunAsync()
    {
        using var source = new CancellationTokenSource();
        source.CancelAfter(TimeSpan.FromSeconds(2));

        try
        {
            await LongOperationAsync(source.Token);
        }
        catch (OperationCanceledException)
        {
            Console.WriteLine("операция отменена");
        }
    }
}
