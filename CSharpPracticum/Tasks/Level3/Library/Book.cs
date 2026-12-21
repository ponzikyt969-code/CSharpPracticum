namespace CSharpPracticum.Tasks.Level3.Library;

/// <summary>Книга.</summary>
/// <param name="title">Название.</param>
/// <param name="author">Автор.</param>
public class Book(string title, string author)
{
    /// <summary>Название.</summary>
    public string Title { get; } = title;

    /// <summary>Автор.</summary>
    public string Author { get; } = author;

    /// <summary>Доступна ли для выдачи.</summary>
    public bool IsAvailable { get; internal set; } = true;
}
