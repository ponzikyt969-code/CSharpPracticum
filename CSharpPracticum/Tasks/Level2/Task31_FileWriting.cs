using CSharpPracticum.Common;

namespace CSharpPracticum.Tasks.Level2;

/// <summary>Задание 31. IDisposable и using</summary>
[TaskInfo(31, "using, using var, Path.GetTempFileName")]
public class Task31_FileWriting : ITask
{
    /// <inheritdoc />
    public string Title => "IDisposable и using";

    /// <inheritdoc />
    public string Description => "Реализовать IDisposable для класса с файлом.";

    /// <inheritdoc />
    public string[] Requirements => ["FileWriter с полем StreamWriter", "Dispose закрывает поток", "Использование через using", "using var"];

    /// <inheritdoc />
    public void Run()
    {
        string path = Path.GetTempFileName();
        try
        {
            FileWriter closed;
            using (var writer = new FileWriter(path))
            {
                writer.Write("Запись внутри using");
                closed = writer;
            }

            Console.WriteLine($"Запись после Dispose выполнена: {closed.Write("поздняя запись")}");
            WriteWithDeclaration(path);
            Console.WriteLine(File.ReadAllText(path));
        }
        finally
        {
            File.Delete(path);
        }
    }

    private static void WriteWithDeclaration(string path)
    {
        using var writer = new FileWriter(path);
        writer.Write("Запись через using var");
    } // Здесь вызывается Dispose.
}

/// <summary>Дописывает строки в файл и закрывает его при освобождении.</summary>
/// <param name="path">Путь к файлу.</param>
public sealed class FileWriter(string path) : IDisposable
{
    private StreamWriter? _writer = new(path, append: true);

    /// <summary>Записывает строку.</summary>
    /// <param name="line">Строка.</param>
    /// <returns><c>false</c>, если файл уже закрыт.</returns>
    public bool Write(string line)
    {
        _writer?.WriteLine(line);
        return _writer is not null;
    }

    /// <inheritdoc />
    public void Dispose()
    {
        _writer?.Dispose();
        _writer = null;
    }
}
