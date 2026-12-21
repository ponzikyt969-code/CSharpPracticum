using CSharpPracticum.Common;

namespace CSharpPracticum.Tasks.Level3;

/// <summary>Задание 43. Порядок catch-блоков</summary>
[TaskInfo(43, "catch, finally")]
public class Task43_CatchOrder : ITask
{
    /// <inheritdoc />
    public string Title => "Порядок catch-блоков";

    /// <inheritdoc />
    public string Description => "Показать порядок обработки исключений.";

    /// <inheritdoc />
    public string[] Requirements => ["FormatException, DivideByZeroException, CustomException", "От частного к общему", "Три сценария", "finally с «завершено»", "Объяснить порядок"];

    /// <inheritdoc />
    public void Run()
    {
        foreach (string input in new[] { "abc", "0", "-1", "5" })
        {
            Handle(input);
        }
    }

    private static int Process(string input)
    {
        int value = int.Parse(input);
        if (value < 0)
        {
            throw new CustomException("Отрицательные числа не поддерживаются.");
        }

        return 100 / value;
    }

    private static void Handle(string input)
    {
        Console.Write($"«{input}»: ");
        // Блоки проверяются сверху вниз. Если поставить catch (Exception) первым,
        // он перехватит всё, а компилятор не даст собрать недостижимые блоки ниже.
        try
        {
            Console.WriteLine($"100 / {input} = {Process(input)}");
        }
        catch (FormatException)
        {
            Console.WriteLine("FormatException: это не число");
        }
        catch (DivideByZeroException)
        {
            Console.WriteLine("DivideByZeroException: деление на ноль");
        }
        catch (CustomException ex)
        {
            Console.WriteLine($"CustomException: {ex.Message}");
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Прочая ошибка: {ex.Message}");
        }
        finally
        {
            Console.WriteLine("завершено");
        }
    }
}

/// <summary>Собственное исключение практикума.</summary>
/// <param name="message">Описание.</param>
public class CustomException(string message) : Exception(message);
