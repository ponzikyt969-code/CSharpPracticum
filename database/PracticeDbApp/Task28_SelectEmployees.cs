using Microsoft.Data.SqlClient;

namespace PracticeDbApp;

/// <summary>Задание 28: подключение и SELECT.</summary>
public class Task28_SelectEmployees : IDbTask
{
    /// <inheritdoc />
    public int Number => 28;

    /// <inheritdoc />
    public string Title => "Список сотрудников";

    /// <inheritdoc />
    public async Task RunAsync(string connectionString)
    {
        await using var connection = new SqlConnection(connectionString);
        await connection.OpenAsync();
        await using var command = new SqlCommand("SELECT EmployeeName, Salary FROM Employees", connection);
        await using SqlDataReader reader = await command.ExecuteReaderAsync();
        while (await reader.ReadAsync())
        {
            Console.WriteLine($"{reader.GetString(0),-25} {reader.GetDecimal(1),10:F2}");
        }
    }
}
