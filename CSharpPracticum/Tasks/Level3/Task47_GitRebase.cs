using CSharpPracticum.Common;

namespace CSharpPracticum.Tasks.Level3;

/// <summary>Задание 47. Git: squash через rebase -i</summary>
[TaskInfo(47, "git rebase -i, squash")]
public class Task47_GitRebase : ITask
{
    /// <inheritdoc />
    public string Title => "Git: squash через rebase -i";

    /// <inheritdoc />
    public string Description => "Объединить несколько коммитов в один.";

    /// <inheritdoc />
    public string[] Requirements => ["Ветка feature/squash-demo", "4 коммита", "git rebase -i HEAD~4", "Лог до и после в git-notes.md"];

    /// <inheritdoc />
    public void Run() => GitNotesReader.PrintSection(47);
}
