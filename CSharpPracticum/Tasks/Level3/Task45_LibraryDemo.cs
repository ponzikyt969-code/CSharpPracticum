using CSharpPracticum.Tasks.Level3.Library;
using CSharpPracticum.Common;

namespace CSharpPracticum.Tasks.Level3;

/// <summary>Задание 45. Мини-проект «Библиотека» и тесты</summary>
[TaskInfo(45, "xUnit: [Fact], Assert.Throws")]
public class Task45_LibraryDemo : ITask
{
    /// <inheritdoc />
    public string Title => "Мини-проект «Библиотека» и тесты";

    /// <inheritdoc />
    public string Description => "Классы библиотеки и юнит-тесты.";

    /// <inheritdoc />
    public string[] Requirements => ["Book, Reader, Library", "Лимит 3 книги на читателя", "Исключения при ошибках", "5+ тестов xUnit"];

    /// <inheritdoc />
    public void Run()
    {
        var library = new BookLibrary();
        var reader = new Reader("Кирилл");
        Book[] books =
        [
            new("Мастер и Маргарита", "Булгаков"), new("Отцы и дети", "Тургенев"),
            new("Мы", "Замятин"), new("Обломов", "Гончаров"),
        ];

        foreach (Book book in books)
        {
            try
            {
                library.Lend(book, reader);
                Console.WriteLine($"Выдана: {book.Title}");
            }
            catch (InvalidOperationException ex)
            {
                Console.WriteLine($"Не выдана «{book.Title}»: {ex.Message}");
            }
        }

        library.Return(books[0], reader);
        Console.WriteLine($"Возвращена: {books[0].Title}. Книг на руках: {reader.BorrowedBooks.Count}");
        Console.WriteLine("Тесты запускаются командой: dotnet test");
    }
}
