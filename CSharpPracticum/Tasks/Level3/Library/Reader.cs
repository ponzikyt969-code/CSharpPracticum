namespace CSharpPracticum.Tasks.Level3.Library;

/// <summary>Читатель.</summary>
/// <param name="name">Имя.</param>
public class Reader(string name)
{
    private readonly List<Book> _books = [];

    /// <summary>Имя.</summary>
    public string Name { get; } = name;

    /// <summary>Книги на руках.</summary>
    public IReadOnlyList<Book> BorrowedBooks => _books;

    internal void Take(Book book) => _books.Add(book);

    internal bool GiveBack(Book book) => _books.Remove(book);
}
