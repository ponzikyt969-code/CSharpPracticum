namespace CSharpPracticum.Common;

/// <summary>Показывает раздел git-notes.md для git-заданий.</summary>
public static class GitNotesReader
{
    /// <summary>Выводит раздел «## Task N».</summary>
    /// <param name="number">Номер задания.</param>
    public static void PrintSection(int number)
    {
        string? path = FindUpwards("git-notes.md");
        if (path is null)
        {
            Console.WriteLine("Файл git-notes.md не найден. Запустите программу из репозитория.");
            return;
        }

        var section = File.ReadLines(path)
            .SkipWhile(line => !line.StartsWith($"## Task {number} ", StringComparison.Ordinal))
            .ToList();
        if (section.Count == 0)
        {
            Console.WriteLine($"В git-notes.md пока нет раздела для задания {number}.");
            return;
        }

        Console.WriteLine(section[0]);
        foreach (string line in section.Skip(1).TakeWhile(l => !l.StartsWith("## Task ", StringComparison.Ordinal)))
        {
            Console.WriteLine(line);
        }
    }

    private static string? FindUpwards(string fileName)
    {
        foreach (string start in new[] { Directory.GetCurrentDirectory(), AppContext.BaseDirectory })
        {
            for (var dir = new DirectoryInfo(start); dir is not null; dir = dir.Parent)
            {
                string candidate = Path.Combine(dir.FullName, fileName);
                if (File.Exists(candidate))
                {
                    return candidate;
                }
            }
        }

        return null;
    }
}
