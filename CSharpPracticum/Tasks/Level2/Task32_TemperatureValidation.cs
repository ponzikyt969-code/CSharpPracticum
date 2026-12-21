using CSharpPracticum.Common;

namespace CSharpPracticum.Tasks.Level2;

/// <summary>Задание 32. Свойства с валидацией (Temperature)</summary>
[TaskInfo(32, "Свойство с полем, вычисляемое свойство")]
public class Task32_TemperatureValidation : ITask
{
    /// <inheritdoc />
    public string Title => "Свойства с валидацией (Temperature)";

    /// <inheritdoc />
    public string Description => "Класс Temperature с проверкой в set.";

    /// <inheritdoc />
    public string[] Requirements => ["Celsius не ниже −273.15", "ArgumentOutOfRangeException", "Fahrenheit только get", "Показать верное и неверное значение"];

    /// <inheritdoc />
    public void Run()
    {
        var temperature = new Temperature { Celsius = 25 };
        Console.WriteLine($"{temperature.Celsius} °C = {temperature.Fahrenheit:F1} °F");

        try
        {
            temperature.Celsius = -300;
        }
        catch (ArgumentOutOfRangeException ex)
        {
            Console.WriteLine($"Ошибка: {ex.Message}");
        }
    }
}

/// <summary>Температура.</summary>
public class Temperature
{
    private const double AbsoluteZero = -273.15;
    private double _celsius;

    /// <summary>Градусы Цельсия, не ниже абсолютного нуля.</summary>
    public double Celsius
    {
        get => _celsius;
        set
        {
            if (value < AbsoluteZero)
            {
                throw new ArgumentOutOfRangeException(nameof(value), "Ниже абсолютного нуля.");
            }

            _celsius = value;
        }
    }

    /// <summary>Градусы Фаренгейта.</summary>
    public double Fahrenheit => (Celsius * 9 / 5) + 32;
}
