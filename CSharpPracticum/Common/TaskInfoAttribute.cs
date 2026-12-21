namespace CSharpPracticum.Common;

/// <summary>Метаданные задания: номер и подсказка. По атрибуту меню находит задания.</summary>
/// <param name="number">Номер задания (1–50).</param>
/// <param name="hint">Какие классы и методы использованы.</param>
[AttributeUsage(AttributeTargets.Class, Inherited = false)]
public sealed class TaskInfoAttribute(int number, string hint) : Attribute
{
    /// <summary>Номер задания.</summary>
    public int Number { get; } = number;

    /// <summary>Подсказка по реализации.</summary>
    public string Hint { get; } = hint;
}
