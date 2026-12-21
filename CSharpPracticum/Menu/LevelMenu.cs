using CSharpPracticum.Common;

namespace CSharpPracticum.Menu;

/// <summary>Меню одного уровня.</summary>
/// <param name="title">Заголовок уровня.</param>
/// <param name="tasks">Задания уровня с метаданными.</param>
public class LevelMenu(string title, IReadOnlyList<(TaskInfoAttribute Info, ITask Task)> tasks)
{
    /// <summary>Показывает список заданий и запускает выбранное.</summary>
    /// <returns><c>false</c>, если пользователь решил выйти из программы.</returns>
    public bool Show()
    {
        while (true)
        {
            Console.WriteLine();
            Console.WriteLine($"--- {title} ---");
            foreach (var (info, task) in tasks)
            {
                Console.WriteLine($"{info.Number}. {task.Title}");
            }

            Console.WriteLine("0. Назад (q — выход)");
            Console.WriteLine();
            Console.Write("Выберите задание: ");

            string? choice = Console.ReadLine()?.Trim().ToLowerInvariant();
            if (choice is null or "q")
            {
                return false;
            }

            if (choice == "0")
            {
                return true;
            }

            var selected = tasks.FirstOrDefault(t => t.Info.Number.ToString() == choice);
            if (selected.Task is null)
            {
                Console.WriteLine("Нет такого задания.");
                continue;
            }

            Execute(selected.Info, selected.Task);
        }
    }

    private static void Execute(TaskInfoAttribute info, ITask task)
    {
        Console.WriteLine(new string('=', 50));
        Console.WriteLine($"Задание {info.Number}. {task.Title}");
        Console.WriteLine(new string('-', 50));
        Console.WriteLine($"Описание:\n  {task.Description}\n");
        Console.WriteLine("Требования:");
        foreach (string requirement in task.Requirements)
        {
            Console.WriteLine($"  - {requirement}");
        }

        Console.WriteLine($"Подсказка: {info.Hint}");
        Console.WriteLine(new string('-', 50));

        try
        {
            task.Run();
        }
        catch (Exception ex)
        {
            // Ошибка одного задания не должна закрывать всё приложение.
            Console.WriteLine($"Ошибка при выполнении: {ex.Message}");
        }

        ConsoleHelper.ReadText("\nНажмите Enter для возврата в меню...");
    }
}
