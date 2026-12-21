using CSharpPracticum.Common;

namespace CSharpPracticum.Tasks.Level3;

/// <summary>Задание 40. async/await и исключения</summary>
[TaskInfo(40, "async, await, Task.Delay")]
public class Task40_AsyncDownload : ITask
{
    /// <inheritdoc />
    public string Title => "async/await и исключения";

    /// <inheritdoc />
    public string Description => "Асинхронная имитация скачивания.";

    /// <inheritdoc />
    public string[] Requirements => ["Task<string> DownloadAsync(url) с Task.Delay(1000)", "Пустой url: ArgumentException", "await внутри try/catch", "Успешный и ошибочный вызов"];

    /// <inheritdoc />
    public void Run() => RunAsync().GetAwaiter().GetResult();

    /// <summary>Имитирует скачивание.</summary>
    /// <param name="url">Адрес.</param>
    /// <exception cref="ArgumentException">Адрес пустой.</exception>
    public static async Task<string> DownloadAsync(string url)
    {
        if (string.IsNullOrWhiteSpace(url))
        {
            throw new ArgumentException("URL пустой.");
        }

        await Task.Delay(1000);
        return $"Содержимое {url}";
    }

    private static async Task RunAsync()
    {
        foreach (string url in new[] { "https://example.com", string.Empty })
        {
            try
            {
                Console.WriteLine(await DownloadAsync(url));
            }
            catch (ArgumentException ex)
            {
                Console.WriteLine($"Ошибка: {ex.Message}");
            }
        }
    }
}
