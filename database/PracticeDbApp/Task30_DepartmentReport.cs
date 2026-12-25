using Microsoft.Data.SqlClient;

namespace PracticeDbApp;

/// <summary>Задание 30: отчёт по отделам.</summary>
public class Task30_DepartmentReport : IDbTask
{
    /// <inheritdoc />
    public int Number => 30;

    /// <inheritdoc />
    public string Title => "Отчёт по отделам";

    /// <inheritdoc />
    public async Task RunAsync(string connectionString)
    {
        const string query = @"
            SELECT d.DepartmentName, COUNT(e.EmployeeId) AS EmpCount, AVG(e.Salary) AS AvgSalary
            FROM Departments d
            LEFT JOIN Employees e ON d.DepartmentId = e.DepartmentId
            GROUP BY d.DepartmentName";

        await using var connection = new SqlConnection(connectionString);
        await connection.OpenAsync();
        await using var command = new SqlCommand(query, connection);
        using SqlDataReader reader = command.ExecuteReader();

        if (!reader.HasRows)
        {
            Console.WriteLine("Отделов нет.");
            return;
        }

        Console.WriteLine($"{"Отдел",-20} {"Людей",6} {"Средняя",12}");
        while (reader.Read())
        {
            string average = reader.IsDBNull(2) ? "N/A" : reader.GetDecimal(2).ToString("F2");
            Console.WriteLine($"{reader.GetString(0),-20} {reader.GetInt32(1),6} {average,12}");
        }
    }
}
