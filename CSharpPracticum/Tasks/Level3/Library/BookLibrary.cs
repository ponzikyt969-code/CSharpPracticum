namespace CSharpPracticum.Tasks.Level3.Library;

/// <summary>Библиотека (класс Library из задания): выдача и возврат книг.</summary>
public class BookLibrary
{
    /// <summary>Максимум книг у одного читателя.</summary>
    public const int Limit = 3;

    /// <summary>Выдаёт книгу читателю.</summary>
    /// <param name="book">Книга.</param>
    /// <param name="reader">Читатель.</param>
    /// <exception cref="InvalidOperationException">Книга выдана или превышен лимит.</exception>
    public void Lend(Book book, Reader reader)
    {
        if (!book.IsAvailable)
        {
            throw new InvalidOperationException("Книгу уже выдали.");
        }

        if (reader.BorrowedBooks.Count >= Limit)
        {
            throw new InvalidOperationException($"Превышен лимит: не больше {Limit} книг.");
        }

        reader.Take(book);
        book.IsAvailable = false;
    }

    /// <summary>Принимает книгу обратно.</summary>
    /// <param name="book">Книга.</param>
    /// <param name="reader">Читатель.</param>
    /// <exception cref="InvalidOperationException">Этой книги у читателя нет.</exception>
    public void Return(Book book, Reader reader)
    {
        if (!reader.GiveBack(book))
        {
            throw new InvalidOperationException("У читателя нет этой книги.");
        }

        book.IsAvailable = true;
    }
}
