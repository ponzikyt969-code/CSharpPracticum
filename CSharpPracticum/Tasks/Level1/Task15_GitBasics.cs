using CSharpPracticum.Common;

namespace CSharpPracticum.Tasks.Level1;

/// <summary>Задание 15. Git: ветка, merge, конфликт</summary>
[TaskInfo(15, "git init, branch, switch, merge, log")]
public class Task15_GitBasics : ITask
{
    /// <inheritdoc />
    public string Title => "Git: ветка, merge, конфликт";

    /// <inheritdoc />
    public string Description => "Базовый git-сценарий.";

    /// <inheritdoc />
    public string[] Requirements => ["git init и 2–3 коммита", "Ветка feature/git-basics и merge", "Конфликт в README.md разрешён вручную", "git log --graph в git-notes.md"];

    /// <inheritdoc />
    public void Run() => GitNotesReader.PrintSection(15);
}
