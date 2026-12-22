using CSharpPracticum.Common;

namespace CSharpPracticum.Tasks.Level2;

/// <summary>Задание 35. Git: PR, Conventional Commits, rebase</summary>
[TaskInfo(35, "git push, Pull Request, git rebase -i")]
public class Task35_GitWorkflow : ITask
{
    /// <inheritdoc />
    public string Title => "Git: PR, Conventional Commits, rebase";

    /// <inheritdoc />
    public string Description => "Продвинутый git-сценарий.";

    /// <inheritdoc />
    public string[] Requirements => [".gitignore и .editorconfig отдельным коммитом", "Ветка feature/task-35 и Pull Request", "Ветка feature/rebase-demo и squash трёх коммитов", "Результат в git-notes.md"];

    /// <inheritdoc />
    public void Run() => GitNotesReader.PrintSection(35);
}
