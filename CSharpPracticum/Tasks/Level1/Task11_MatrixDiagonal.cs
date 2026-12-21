using CSharpPracticum.Common;

namespace CSharpPracticum.Tasks.Level1;

/// <summary>Задание 11. Диагональ матрицы N×N</summary>
[TaskInfo(11, "int[,], GetLength")]
public class Task11_MatrixDiagonal : ITask
{
    /// <inheritdoc />
    public string Title => "Диагональ матрицы N×N";

    /// <inheritdoc />
    public string Description => "Найти сумму главной диагонали матрицы N×N.";

    /// <inheritdoc />
    public string[] Requirements => ["N вводится, минимум 2", "Случайные числа", "Сумма без LINQ в одном цикле for", "Вывести матрицу и сумму"];

    /// <inheritdoc />
    public void Run()
    {
        int n = ConsoleHelper.ReadInt("Размер N (2–20): ", 2, 20);
        int[,] matrix = new int[n, n];
        for (int row = 0; row < n; row++)
        {
            for (int column = 0; column < n; column++)
            {
                matrix[row, column] = Random.Shared.Next(1, 100);
                Console.Write($"{matrix[row, column],4}");
            }

            Console.WriteLine();
        }

        Console.WriteLine($"Сумма главной диагонали: {DiagonalSum(matrix)}");
    }

    /// <summary>Сумма элементов главной диагонали квадратной матрицы.</summary>
    /// <param name="matrix">Квадратная матрица.</param>
    public static int DiagonalSum(int[,] matrix)
    {
        int sum = 0;
        for (int i = 0; i < matrix.GetLength(0); i++)
        {
            sum += matrix[i, i];
        }

        return sum;
    }
}
