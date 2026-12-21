using CSharpPracticum.Tasks.Level3.TodoList;
using CSharpPracticum.Common;

namespace CSharpPracticum.Tasks.Level3;

/// <summary>Задание 44. Мини-проект «Todo List»</summary>
[TaskInfo(44, "JsonSerializer, File.Exists, JsonException")]
public class Task44_TodoApp : ITask
{
    /// <inheritdoc />
    public string Title => "Мини-проект «Todo List»";

    /// <inheritdoc />
    public string Description => "Список задач с сохранением в JSON.";

    /// <inheritdoc />
    public string[] Requirements => ["TaskItem, TaskRepository, TaskService", "Добавить, вывести, отметить, удалить", "System.Text.Json, файл tasks.json", "Меню действий", "Обработка ошибок"];

    /// <inheritdoc />
    public void Run()
    {
        var repository = new TaskRepository("tasks.json");
        var service = new TaskService(repository);
        if (repository.LoadWarning is not null)
        {
            Console.WriteLine(repository.LoadWarning);
        }

        while (true)
        {
            Console.WriteLine("\n1. Добавить  2. Показать  3. Выполнено  4. Удалить  0. Назад");
            string choice = ConsoleHelper.ReadText("Действие: ").Trim();
            if (choice is "0" or "")
            {
                return;
            }

            try
            {
                Execute(service, choice);
            }
            catch (Exception ex) when (ex is ArgumentException or KeyNotFoundException or IOException or UnauthorizedAccessException)
            {
                Console.WriteLine($"Ошибка: {ex.Message}");
            }
        }
    }

    private static void Execute(TaskService service, string choice)
    {
        switch (choice)
        {
            case "1":
                service.Add(ConsoleHelper.ReadText("Название: "));
                break;
            case "2":
                Show(service);
                break;
            case "3":
                service.Complete(ConsoleHelper.ReadInt("Id: ", 1));
                break;
            case "4":
                service.Remove(ConsoleHelper.ReadInt("Id: ", 1));
                break;
            default:
                Console.WriteLine("Нет такого действия.");
                break;
        }
    }

    private static void Show(TaskService service)
    {
        var items = service.GetAll();
        if (items.Count == 0)
        {
            Console.WriteLine("Список пуст.");
        }

        foreach (TaskItem item in items)
        {
            Console.WriteLine($"{item.Id}. [{(item.IsDone ? "x" : " ")}] {item.Title}");
        }
    }
}
