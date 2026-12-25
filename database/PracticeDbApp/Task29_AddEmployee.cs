using System.Data;
using System.Globalization;
using Microsoft.Data.SqlClient;

namespace PracticeDbApp;

/// <summary>Задание 29: параметризованный INSERT.</summary>
public class Task29_AddEmployee : IDbTask
{
    /// <inheritdoc />
    public int Number => 29;

    /// <inheritdoc />
    public string Title => "Добавить сотрудника";

    /// <inheritdoc />
    public async Task RunAsync(string connectionString)
    {
        Console.Write("Имя: ");
        string name = Console.ReadLine()?.Trim() ?? string.Empty;
        Console.Write("Зарплата: ");
        string salaryText = (Console.ReadLine() ?? string.Empty).Replace(',', '.');
        Console.Write("Id отдела: ");
        string departmentText = Console.ReadLine() ?? string.Empty;

        if (name.Length is 0 or > 100
            || !decimal.TryParse(salaryText, NumberStyles.Number, CultureInfo.InvariantCulture, out decimal salary)
            || salary <= 0
            || !int.TryParse(departmentText, out int departmentId))
        {
            throw new ArgumentException("проверьте имя, зарплату и номер отдела.");
        }

        await AddEmployee(connectionString, name, salary, departmentId);
    }

    private static async Task AddEmployee(string connectionString, string name, decimal salary, int departmentId)
    {
        await using var connection = new SqlConnection(connectionString);
        await connection.OpenAsync();

        // Значения передаются параметрами, а не склейкой строк: так нельзя внедрить SQL.
        const string insert = @"
            IF EXISTS (SELECT 1 FROM Employees WHERE EmployeeName = @name AND DepartmentId = @deptId)
                SELECT -1;
            ELSE
                INSERT INTO Employees (EmployeeName, Salary, HireDate, DepartmentId)
                OUTPUT INSERTED.EmployeeId
                VALUES (@name, @salary, CAST(GETDATE() AS DATE), @deptId);";

        await using var command = new SqlCommand(insert, connection);
        command.Parameters.Add("@name", SqlDbType.NVarChar, 100).Value = name;
        SqlParameter money = command.Parameters.Add("@salary", SqlDbType.Decimal);
        money.Precision = 10;
        money.Scale = 2;
        money.Value = salary;
        command.Parameters.Add("@deptId", SqlDbType.Int).Value = departmentId;

        int id;
        try
        {
            id = Convert.ToInt32(await command.ExecuteScalarAsync());
        }
        catch (SqlException ex) when (ex.Number == 547)
        {
            Console.WriteLine($"Отдела с Id {departmentId} нет (внешний ключ).");
            return;
        }

        if (id == -1)
        {
            Console.WriteLine("Такой сотрудник в этом отделе уже есть.");
            return;
        }

        await using var check = new SqlCommand("SELECT EmployeeName, Salary FROM Employees WHERE EmployeeId = @id", connection);
        check.Parameters.Add("@id", SqlDbType.Int).Value = id;
        await using SqlDataReader reader = await check.ExecuteReaderAsync();
        if (await reader.ReadAsync())
        {
            Console.WriteLine($"Добавлен №{id}: {reader.GetString(0)}, {reader.GetDecimal(1):F2}");
        }
    }
}
