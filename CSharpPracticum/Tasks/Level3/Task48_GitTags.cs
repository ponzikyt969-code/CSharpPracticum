using CSharpPracticum.Common;

namespace CSharpPracticum.Tasks.Level3;

/// <summary>Задание 48. Git: аннотированный тег v1.0.0</summary>
[TaskInfo(48, "git tag -a, git show, git push")]
public class Task48_GitTags : ITask
{
    /// <inheritdoc />
    public string Title => "Git: аннотированный тег v1.0.0";

    /// <inheritdoc />
    public string Description => "Поставить тег на стабильный коммит.";

    /// <inheritdoc />
    public string[] Requirements => ["git tag -a v1.0.0", "git push origin v1.0.0", "git tag и git show", "Вывод в git-notes.md"];

    /// <inheritdoc />
    public void Run() => GitNotesReader.PrintSection(48);
}
