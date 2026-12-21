namespace CSharpPracticum.Tasks.Level3.TodoList;

/// <summary>Задача списка дел.</summary>
public class TaskItem
{
    /// <summary>Идентификатор.</summary>
    public int Id { get; set; }

    /// <summary>Название.</summary>
    public string Title { get; set; } = string.Empty;

    /// <summary>Выполнена ли.</summary>
    public bool IsDone { get; set; }
}
