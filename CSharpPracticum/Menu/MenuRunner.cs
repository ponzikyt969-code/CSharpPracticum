using System.Reflection;
using CSharpPracticum.Common;

namespace CSharpPracticum.Menu;

/// <summary>Главное меню: регистрирует задания и открывает меню уровней.</summary>
public class MenuRunner
{
    private readonly List<LevelMenu> _levels;

    /// <summary>Находит все классы с <see cref="TaskInfoAttribute"/> и раскладывает их по уровням.</summary>
    public MenuRunner()
    {
        var tasks = Assembly.GetExecutingAssembly()
            .GetTypes()
            .Select(type => (Type: type, Info: type.GetCustomAttribute<TaskInfoAttribute>()))
            .Where(item => item.Info is not null)
            .Select(item => (Info: item.Info!, Task: (ITask)Activator.CreateInstance(item.Type)!))
            .OrderBy(item => item.Info.Number)
            .ToList();

        _levels =
        [
            new LevelMenu("Уровень 1: Базовый", tasks.Where(t => t.Info.Number <= 15).ToList()),
            new LevelMenu("Уровень 2: Средний", tasks.Where(t => t.Info.Number is > 15 and <= 35).ToList()),
            new LevelMenu("Уровень 3: Продвинутый", tasks.Where(t => t.Info.Number > 35).ToList()),
        ];
    }

    /// <summary>Показывает главное меню, пока пользователь не выберет выход.</summary>
    public void Run()
    {
        ConsoleHelper.SetupEncoding();

        while (true)
        {
            Console.WriteLine();
            Console.WriteLine("=== Практикум по C# ===");
            Console.WriteLine("1. Уровень 1 — Базовый (задания 1–15)");
            Console.WriteLine("2. Уровень 2 — Средний (задания 16–35)");
            Console.WriteLine("3. Уровень 3 — Продвинутый (задания 36–50)");
            Console.WriteLine("4. Выход");
            Console.WriteLine();
            Console.Write("Выберите уровень: ");

            string? choice = Console.ReadLine()?.Trim().ToLowerInvariant();
            switch (choice)
            {
                case null or "4" or "0" or "q":
                    return;
                case "1" or "2" or "3":
                    if (!_levels[int.Parse(choice) - 1].Show())
                    {
                        return;
                    }

                    break;
                default:
                    Console.WriteLine("Нет такого пункта.");
                    break;
            }
        }
    }
}
