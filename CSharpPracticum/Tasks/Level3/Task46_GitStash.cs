using CSharpPracticum.Common;

namespace CSharpPracticum.Tasks.Level3;

/// <summary>Задание 46. Git: stash и stash pop</summary>
[TaskInfo(46, "git stash, git stash list, git stash pop")]
public class Task46_GitStash : ITask
{
    /// <inheritdoc />
    public string Title => "Git: stash и stash pop";

    /// <inheritdoc />
    public string Description => "Работа со stash.";

    /// <inheritdoc />
    public string[] Requirements => ["Незакоммиченные изменения", "git stash и git stash list", "Переключить ветку и вернуться", "git stash pop"];

    /// <inheritdoc />
    public void Run() => GitNotesReader.PrintSection(46);
}
