using CSharpPracticum.Common;

namespace CSharpPracticum.Tasks.Level3;

/// <summary>Задание 49. Git: восстановление через reflog</summary>
[TaskInfo(49, "git reflog, git reset --hard")]
public class Task49_GitReflog : ITask
{
    /// <inheritdoc />
    public string Title => "Git: восстановление через reflog";

    /// <inheritdoc />
    public string Description => "Удалить коммит и вернуть его.";

    /// <inheritdoc />
    public string[] Requirements => ["Сделать коммит", "git reset --hard HEAD~1", "Найти хеш в git reflog", "Восстановить и записать вывод"];

    /// <inheritdoc />
    public void Run() => GitNotesReader.PrintSection(49);
}
