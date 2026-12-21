using CSharpPracticum.Common;

namespace CSharpPracticum.Tasks.Level2;

/// <summary>Задание 27. IComparable и IComparer для Student</summary>
[TaskInfo(27, "CompareTo, IComparer<T>, List.Sort")]
public class Task27_Students : ITask
{
    /// <inheritdoc />
    public string Title => "IComparable и IComparer для Student";

    /// <inheritdoc />
    public string Description => "Научить Student сортироваться.";

    /// <inheritdoc />
    public string[] Requirements => ["Student: Name, AverageGrade", "IComparable по баллу по убыванию", "ByNameComparer по имени", "Показать обе сортировки"];

    /// <inheritdoc />
    public void Run()
    {
        List<Student> students = [new("Мария", 4.8), new("Алексей", 3.9), new("Ольга", 4.3), new("Борис", 5.0)];

        students.Sort();
        Console.WriteLine("По среднему баллу:");
        students.ForEach(s => Console.WriteLine($"  {s.Name}: {s.AverageGrade:F1}"));

        students.Sort(new ByNameComparer());
        Console.WriteLine("По имени:");
        students.ForEach(s => Console.WriteLine($"  {s.Name}: {s.AverageGrade:F1}"));
    }
}

/// <summary>Студент; естественный порядок — по убыванию балла.</summary>
/// <param name="name">Имя.</param>
/// <param name="averageGrade">Средний балл.</param>
public class Student(string name, double averageGrade) : IComparable<Student>
{
    /// <summary>Имя.</summary>
    public string Name { get; } = name;

    /// <summary>Средний балл.</summary>
    public double AverageGrade { get; } = averageGrade;

    /// <inheritdoc />
    public int CompareTo(Student? other) =>
        other is null ? -1 : other.AverageGrade.CompareTo(AverageGrade);
}

/// <summary>Сравнение студентов по имени.</summary>
public class ByNameComparer : IComparer<Student>
{
    /// <inheritdoc />
    public int Compare(Student? x, Student? y) => string.Compare(x?.Name, y?.Name, StringComparison.CurrentCulture);
}
