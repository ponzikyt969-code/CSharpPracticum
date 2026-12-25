namespace PracticeDbApp;

/// <summary>Задание, работающее с базой.</summary>
public interface IDbTask
{
    /// <summary>Номер задания.</summary>
    int Number { get; }

    /// <summary>Название.</summary>
    string Title { get; }

    /// <summary>Выполняет задание.</summary>
    /// <param name="connectionString">Строка подключения.</param>
    Task RunAsync(string connectionString);
}
