using CSharpPracticum.Common;

namespace CSharpPracticum.Tasks.Level2;

/// <summary>Задание 21. enum дней недели</summary>
[TaskInfo(21, "enum, Enum.GetValues, switch-выражение")]
public class Task21_WeekDays : ITask
{
    /// <inheritdoc />
    public string Title => "enum дней недели";

    /// <inheritdoc />
    public string Description => "Описать дни недели через enum и определить тип дня.";

    /// <inheritdoc />
    public string[] Requirements => ["enum DayOfWeek", "IsWeekend", "GetRussianName", "Показать все 7 дней"];

    /// <summary>Дни недели.</summary>
    public enum DayOfWeek
    {
        /// <summary>Понедельник.</summary>
        Monday,

        /// <summary>Вторник.</summary>
        Tuesday,

        /// <summary>Среда.</summary>
        Wednesday,

        /// <summary>Четверг.</summary>
        Thursday,

        /// <summary>Пятница.</summary>
        Friday,

        /// <summary>Суббота.</summary>
        Saturday,

        /// <summary>Воскресенье.</summary>
        Sunday,
    }

    /// <inheritdoc />
    public void Run()
    {
        foreach (DayOfWeek day in Enum.GetValues<DayOfWeek>())
        {
            Console.WriteLine($"{GetRussianName(day),-12} {(IsWeekend(day) ? "выходной" : "будний")}");
        }
    }

    /// <summary>Является ли день выходным.</summary>
    /// <param name="day">День.</param>
    public static bool IsWeekend(DayOfWeek day) => day is DayOfWeek.Saturday or DayOfWeek.Sunday;

    /// <summary>Русское название дня.</summary>
    /// <param name="day">День.</param>
    public static string GetRussianName(DayOfWeek day) => day switch
    {
        DayOfWeek.Monday => "Понедельник",
        DayOfWeek.Tuesday => "Вторник",
        DayOfWeek.Wednesday => "Среда",
        DayOfWeek.Thursday => "Четверг",
        DayOfWeek.Friday => "Пятница",
        DayOfWeek.Saturday => "Суббота",
        DayOfWeek.Sunday => "Воскресенье",
        _ => throw new ArgumentOutOfRangeException(nameof(day)),
    };
}
