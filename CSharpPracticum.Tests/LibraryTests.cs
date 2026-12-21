using CSharpPracticum.Tasks.Level3.Library;
using Xunit;

namespace CSharpPracticum.Tests;

/// <summary>Тесты библиотеки (задание 45).</summary>
public class LibraryTests
{
    private readonly BookLibrary _library = new();
    private readonly Reader _reader = new("Тест");

    private static Book NewBook() => new("Книга", "Автор");

    /// <summary>Выдача делает книгу недоступной.</summary>
    [Fact]
    public void Lend_MarksBookUnavailable()
    {
        Book book = NewBook();
        _library.Lend(book, _reader);
        Assert.False(book.IsAvailable);
        Assert.Contains(book, _reader.BorrowedBooks);
    }

    /// <summary>Возврат делает книгу доступной.</summary>
    [Fact]
    public void Return_MakesBookAvailable()
    {
        Book book = NewBook();
        _library.Lend(book, _reader);
        _library.Return(book, _reader);
        Assert.True(book.IsAvailable);
        Assert.Empty(_reader.BorrowedBooks);
    }

    /// <summary>Выданную книгу нельзя выдать снова.</summary>
    [Fact]
    public void Lend_TakenBook_Throws()
    {
        Book book = NewBook();
        _library.Lend(book, _reader);
        Assert.Throws<InvalidOperationException>(() => _library.Lend(book, new Reader("Другой")));
    }

    /// <summary>Четвёртая книга превышает лимит.</summary>
    [Fact]
    public void Lend_OverLimit_Throws()
    {
        for (int i = 0; i < BookLibrary.Limit; i++)
        {
            _library.Lend(NewBook(), _reader);
        }

        Book extra = NewBook();
        Assert.Throws<InvalidOperationException>(() => _library.Lend(extra, _reader));
        Assert.True(extra.IsAvailable);
    }

    /// <summary>Нельзя вернуть книгу, которую не брали.</summary>
    [Fact]
    public void Return_NotBorrowed_Throws() =>
        Assert.Throws<InvalidOperationException>(() => _library.Return(NewBook(), _reader));

    /// <summary>После возврата лимит освобождается.</summary>
    [Fact]
    public void Return_FreesLimit()
    {
        Book first = NewBook();
        _library.Lend(first, _reader);
        _library.Lend(NewBook(), _reader);
        _library.Lend(NewBook(), _reader);
        _library.Return(first, _reader);
        _library.Lend(NewBook(), _reader);
        Assert.Equal(BookLibrary.Limit, _reader.BorrowedBooks.Count);
    }
}
