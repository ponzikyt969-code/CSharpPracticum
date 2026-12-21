using System.Globalization;
using CSharpPracticum.Common;

namespace CSharpPracticum.Tasks.Level1;

/// <summary>Задание 1. Hello, World + текущая дата</summary>
[TaskInfo(1, "DateTime.Now, ToString с форматом, CultureInfo")]
public class Task01_HelloWorld : ITask
{
    /// <inheritdoc />
    public string Title => "Hello, World + текущая дата";

    /// <inheritdoc />
    public string Description => "Вывести приветствие и текущую дату.";

    /// <inheritdoc />
    public string[] Requirements => ["Console.WriteLine", "Дата из DateTime.Now в формате dd.MM.yyyy", "Две строки: приветствие и дата"];

    /// <inheritdoc />
    public void Run()
    {
        Console.WriteLine("Hello, World!");
        Console.WriteLine(DateTime.Now.ToString("dd.MM.yyyy", CultureInfo.InvariantCulture));
    }
}
