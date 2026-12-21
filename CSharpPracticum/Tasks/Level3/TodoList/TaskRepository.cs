using System.Text.Json;

namespace CSharpPracticum.Tasks.Level3.TodoList;

/// <summary>Хранение задач в JSON-файле (CRUD).</summary>
public class TaskRepository
{
    private static readonly JsonSerializerOptions Options = new()
    {
        WriteIndented = true,
        Encoder = System.Text.Encodings.Web.JavaScriptEncoder.UnsafeRelaxedJsonEscaping,
    };

    private readonly string _path;
    private readonly List<TaskItem> _items;

    /// <summary>Загружает задачи. Отсутствующий файл означает пустой список.</summary>
    /// <param name="path">Путь к файлу.</param>
    public TaskRepository(string path)
    {
        _path = path;
        _items = Load();
    }

    /// <summary>Предупреждение, если файл был повреждён.</summary>
    public string? LoadWarning { get; private set; }

    /// <summary>Все задачи.</summary>
    public IReadOnlyList<TaskItem> GetAll() => _items;

    /// <summary>Добавляет задачу и назначает Id.</summary>
    /// <param name="title">Название.</param>
    public TaskItem Add(string title)
    {
        var item = new TaskItem { Id = _items.Count == 0 ? 1 : _items.Max(i => i.Id) + 1, Title = title };
        _items.Add(item);
        Save();
        return item;
    }

    /// <summary>Отмечает задачу выполненной.</summary>
    /// <param name="id">Идентификатор.</param>
    public void Complete(int id)
    {
        Find(id).IsDone = true;
        Save();
    }

    /// <summary>Удаляет задачу.</summary>
    /// <param name="id">Идентификатор.</param>
    public void Remove(int id)
    {
        _items.Remove(Find(id));
        Save();
    }

    private TaskItem Find(int id) =>
        _items.FirstOrDefault(i => i.Id == id) ?? throw new KeyNotFoundException($"Задачи с Id {id} нет.");

    private List<TaskItem> Load()
    {
        if (!File.Exists(_path))
        {
            return [];
        }

        try
        {
            return JsonSerializer.Deserialize<List<TaskItem>>(File.ReadAllText(_path)) ?? [];
        }
        catch (JsonException)
        {
            File.Copy(_path, _path + ".bak", overwrite: true);
            LoadWarning = "Файл задач повреждён, копия сохранена в .bak. Список начат заново.";
            return [];
        }
    }

    private void Save() => File.WriteAllText(_path, JsonSerializer.Serialize(_items, Options));
}
