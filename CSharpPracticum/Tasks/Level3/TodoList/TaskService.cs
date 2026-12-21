namespace CSharpPracticum.Tasks.Level3.TodoList;

/// <summary>Бизнес-логика списка задач.</summary>
/// <param name="repository">Хранилище.</param>
public class TaskService(TaskRepository repository)
{
    /// <summary>Все задачи.</summary>
    public IReadOnlyList<TaskItem> GetAll() => repository.GetAll();

    /// <summary>Добавляет задачу с непустым названием.</summary>
    /// <param name="title">Название.</param>
    public TaskItem Add(string title)
    {
        if (string.IsNullOrWhiteSpace(title))
        {
            throw new ArgumentException("Название не может быть пустым.");
        }

        return repository.Add(title.Trim());
    }

    /// <summary>Отмечает выполненной.</summary>
    /// <param name="id">Идентификатор.</param>
    public void Complete(int id) => repository.Complete(id);

    /// <summary>Удаляет.</summary>
    /// <param name="id">Идентификатор.</param>
    public void Remove(int id) => repository.Remove(id);
}
