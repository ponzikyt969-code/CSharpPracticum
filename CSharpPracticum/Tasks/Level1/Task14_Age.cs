using System.Globalization;
using CSharpPracticum.Common;

namespace CSharpPracticum.Tasks.Level1;

/// <summary>Задание 14. Возраст по дате рождения</summary>
[TaskInfo(14, "TryParseExact, AddYears, AddMonths")]
public class Task14_Age : ITask
{
    /// <inheritdoc />
    public string Title => "Возраст по дате рождения";

    /// <inheritdoc />
    public string Description => "Вычислить точный возраст в годах, месяцах и днях.";

    /// <inheritdoc />
    public string[] Requirements => ["DateTime.TryParseExact", "Учесть, что день рождения мог не наступить", "Формат «X лет, Y месяцев, Z дней»", "Некорректная дата не роняет программу"];

    /// <inheritdoc />
    public void Run()
    {
        string text = ConsoleHelper.ReadText("Дата рождения (дд.мм.гггг): ").Trim();
        if (!DateTime.TryParseExact(text, "d.M.yyyy", CultureInfo.InvariantCulture, DateTimeStyles.None, out DateTime birth)
            || birth > DateTime.Today)
        {
            Console.WriteLine("Ошибка: некорректная дата или дата из будущего.");
            return;
        }

        var (years, months, days) = CalculateAge(birth, DateTime.Today);
        Console.WriteLine($"{years} лет, {months} месяцев, {days} дней");
    }

    /// <summary>Возраст на указанную дату.</summary>
    /// <param name="birth">Дата рождения, не позже <paramref name="today"/>.</param>
    /// <param name="today">Дата расчёта.</param>
    public static (int Years, int Months, int Days) CalculateAge(DateTime birth, DateTime today)
    {
        int totalMonths = ((today.Year - birth.Year) * 12) + today.Month - birth.Month;
        if (birth.AddMonths(totalMonths) > today)
        {
            totalMonths--;
        }

        int days = (today - birth.AddMonths(totalMonths)).Days;
        return (totalMonths / 12, totalMonths % 12, days);
    }
}
