namespace CSharpPracticum.Common;

/// <summary>Единый контракт задания практикума.</summary>
public interface ITask
{
    /// <summary>Название задания.</summary>
    string Title { get; }

    /// <summary>Что нужно было сделать.</summary>
    string Description { get; }

    /// <summary>Список требований.</summary>
    string[] Requirements { get; }

    /// <summary>Запускает решение.</summary>
    void Run();
}
