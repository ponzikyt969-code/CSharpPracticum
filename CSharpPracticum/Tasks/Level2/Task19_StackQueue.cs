using CSharpPracticum.Common;

namespace CSharpPracticum.Tasks.Level2;

/// <summary>Задание 19. Свой стек и очередь на массиве</summary>
[TaskInfo(19, "Обобщённые классы, кольцевой буфер, Array.Resize")]
public class Task19_StackQueue : ITask
{
    /// <inheritdoc />
    public string Title => "Свой стек и очередь на массиве";

    /// <inheritdoc />
    public string Description => "Реализовать MyStack<T> и MyQueue<T> на массиве.";

    /// <inheritdoc />
    public string[] Requirements => ["Push, Pop, Peek, Count, IsEmpty", "Enqueue, Dequeue, Peek, Count, IsEmpty", "Удвоение массива при переполнении", "InvalidOperationException на пустой коллекции"];

    /// <inheritdoc />
    public void Run()
    {
        var stack = new MyStack<int>();
        var queue = new MyQueue<int>();
        for (int i = 1; i <= 6; i++)
        {
            stack.Push(i);
            queue.Enqueue(i);
        }

        Console.WriteLine($"Стек: Peek={stack.Peek()}, Pop={stack.Pop()}, Pop={stack.Pop()}, Count={stack.Count}");
        Console.WriteLine($"Очередь: Peek={queue.Peek()}, Dequeue={queue.Dequeue()}, Dequeue={queue.Dequeue()}, Count={queue.Count}");

        try
        {
            new MyStack<int>().Pop();
        }
        catch (InvalidOperationException ex)
        {
            Console.WriteLine($"Пустой стек: {ex.Message}");
        }

        try
        {
            new MyQueue<int>().Dequeue();
        }
        catch (InvalidOperationException ex)
        {
            Console.WriteLine($"Пустая очередь: {ex.Message}");
        }
    }
}

/// <summary>Стек на массиве (последним пришёл — первым ушёл).</summary>
/// <typeparam name="T">Тип элементов.</typeparam>
public class MyStack<T>
{
    private T[] _items = new T[4];

    /// <summary>Количество элементов.</summary>
    public int Count { get; private set; }

    /// <summary>Пуст ли стек.</summary>
    public bool IsEmpty => Count == 0;

    /// <summary>Кладёт элемент на вершину.</summary>
    /// <param name="item">Элемент.</param>
    public void Push(T item)
    {
        if (Count == _items.Length)
        {
            Array.Resize(ref _items, _items.Length * 2);
        }

        _items[Count++] = item;
    }

    /// <summary>Возвращает верхний элемент, не удаляя.</summary>
    public T Peek() => IsEmpty ? throw new InvalidOperationException("Стек пуст.") : _items[Count - 1];

    /// <summary>Снимает верхний элемент.</summary>
    public T Pop()
    {
        T item = Peek();
        _items[--Count] = default!;
        return item;
    }
}

/// <summary>Очередь на кольцевом массиве (первым пришёл — первым ушёл).</summary>
/// <typeparam name="T">Тип элементов.</typeparam>
public class MyQueue<T>
{
    private T[] _items = new T[4];
    private int _head;

    /// <summary>Количество элементов.</summary>
    public int Count { get; private set; }

    /// <summary>Пуста ли очередь.</summary>
    public bool IsEmpty => Count == 0;

    /// <summary>Добавляет элемент в конец.</summary>
    /// <param name="item">Элемент.</param>
    public void Enqueue(T item)
    {
        if (Count == _items.Length)
        {
            Grow();
        }

        _items[(_head + Count) % _items.Length] = item;
        Count++;
    }

    /// <summary>Возвращает первый элемент, не удаляя.</summary>
    public T Peek() => IsEmpty ? throw new InvalidOperationException("Очередь пуста.") : _items[_head];

    /// <summary>Извлекает первый элемент.</summary>
    public T Dequeue()
    {
        T item = Peek();
        _items[_head] = default!;
        _head = (_head + 1) % _items.Length;
        Count--;
        return item;
    }

    private void Grow()
    {
        var bigger = new T[_items.Length * 2];
        for (int i = 0; i < Count; i++)
        {
            bigger[i] = _items[(_head + i) % _items.Length];
        }

        _items = bigger;
        _head = 0;
    }
}
