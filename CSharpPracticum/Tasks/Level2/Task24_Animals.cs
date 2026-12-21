using CSharpPracticum.Common;

namespace CSharpPracticum.Tasks.Level2;

/// <summary>Задание 24. ООП: Animal → Dog, Cat, Bird</summary>
[TaskInfo(24, "abstract, override, сопоставление с образцом is")]
public class Task24_Animals : ITask
{
    /// <inheritdoc />
    public string Title => "ООП: Animal → Dog, Cat, Bird";

    /// <inheritdoc />
    public string Description => "Построить иерархию животных.";

    /// <inheritdoc />
    public string[] Requirements => ["Абстрактный Animal с Name, MakeSound, ToString", "Dog, Cat, Bird наследники", "У Bird есть Fly", "Полиморфизм через List<Animal>"];

    /// <inheritdoc />
    public void Run()
    {
        List<Animal> animals = [new Dog("Бобик"), new Cat("Мурка"), new Bird("Кеша")];
        foreach (Animal animal in animals)
        {
            Console.WriteLine($"{animal}: {animal.MakeSound()}");
            if (animal is Bird bird)
            {
                Console.WriteLine(bird.Fly());
            }
        }
    }
}

/// <summary>Базовое животное.</summary>
/// <param name="name">Кличка.</param>
public abstract class Animal(string name)
{
    /// <summary>Кличка.</summary>
    public string Name { get; } = name;

    /// <summary>Звук животного.</summary>
    public abstract string MakeSound();

    /// <inheritdoc />
    public override string ToString() => $"{GetType().Name} по кличке {Name}";
}

/// <summary>Собака.</summary>
/// <param name="name">Кличка.</param>
public class Dog(string name) : Animal(name)
{
    /// <inheritdoc />
    public override string MakeSound() => "Гав!";
}

/// <summary>Кошка.</summary>
/// <param name="name">Кличка.</param>
public class Cat(string name) : Animal(name)
{
    /// <inheritdoc />
    public override string MakeSound() => "Мяу!";
}

/// <summary>Птица.</summary>
/// <param name="name">Кличка.</param>
public class Bird(string name) : Animal(name)
{
    /// <inheritdoc />
    public override string MakeSound() => "Чирик!";

    /// <summary>Полёт.</summary>
    public string Fly() => $"{Name} летит.";
}
