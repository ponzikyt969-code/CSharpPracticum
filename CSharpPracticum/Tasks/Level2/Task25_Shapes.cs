using CSharpPracticum.Common;

namespace CSharpPracticum.Tasks.Level2;

/// <summary>Задание 25. Интерфейс IShape и сортировка фигур</summary>
[TaskInfo(25, "interface, List.Sort с лямбдой, формула Герона")]
public class Task25_Shapes : ITask
{
    /// <inheritdoc />
    public string Title => "Интерфейс IShape и сортировка фигур";

    /// <inheritdoc />
    public string Description => "Реализовать фигуры и отсортировать по площади.";

    /// <inheritdoc />
    public string[] Requirements => ["IShape с Area и Perimeter", "Circle, Rectangle, Triangle", "List<IShape> из 5+ фигур", "Сортировка по площади", "Вывод до и после"];

    /// <inheritdoc />
    public void Run()
    {
        List<IShape> shapes =
        [
            new Circle(3), new Rectangle(4, 5), new Triangle(3, 4, 5), new Circle(1), new Rectangle(2, 2),
        ];

        Print("До сортировки:", shapes);
        shapes.Sort((a, b) => a.Area().CompareTo(b.Area()));
        Print("После сортировки:", shapes);
    }

    private static void Print(string header, List<IShape> shapes)
    {
        Console.WriteLine(header);
        foreach (IShape shape in shapes)
        {
            Console.WriteLine($"  {shape}: площадь {shape.Area():F2}, периметр {shape.Perimeter():F2}");
        }
    }
}

/// <summary>Плоская фигура.</summary>
public interface IShape
{
    /// <summary>Площадь.</summary>
    double Area();

    /// <summary>Периметр.</summary>
    double Perimeter();
}

/// <summary>Круг.</summary>
/// <param name="Radius">Радиус.</param>
public record Circle(double Radius) : IShape
{
    /// <inheritdoc />
    public double Area() => Math.PI * Radius * Radius;

    /// <inheritdoc />
    public double Perimeter() => 2 * Math.PI * Radius;
}

/// <summary>Прямоугольник.</summary>
/// <param name="Width">Ширина.</param>
/// <param name="Height">Высота.</param>
public record Rectangle(double Width, double Height) : IShape
{
    /// <inheritdoc />
    public double Area() => Width * Height;

    /// <inheritdoc />
    public double Perimeter() => 2 * (Width + Height);
}

/// <summary>Треугольник по трём сторонам.</summary>
/// <param name="A">Сторона A.</param>
/// <param name="B">Сторона B.</param>
/// <param name="C">Сторона C.</param>
public record Triangle(double A, double B, double C) : IShape
{
    /// <inheritdoc />
    public double Area()
    {
        double p = Perimeter() / 2;
        return Math.Sqrt(p * (p - A) * (p - B) * (p - C));
    }

    /// <inheritdoc />
    public double Perimeter() => A + B + C;
}
