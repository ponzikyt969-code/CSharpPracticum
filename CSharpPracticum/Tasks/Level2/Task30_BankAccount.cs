using CSharpPracticum.Common;

namespace CSharpPracticum.Tasks.Level2;

/// <summary>Задание 30. BankAccount и своё исключение</summary>
[TaskInfo(30, "Наследник Exception, throw")]
public class Task30_BankAccount : ITask
{
    /// <inheritdoc />
    public string Title => "BankAccount и своё исключение";

    /// <inheritdoc />
    public string Description => "Банковский счёт с собственным исключением.";

    /// <inheritdoc />
    public string[] Requirements => ["Приватный баланс", "Deposit и Withdraw", "InsufficientFundsException", "Показать успех и ошибку с try/catch"];

    /// <inheritdoc />
    public void Run()
    {
        var account = new BankAccount();
        account.Deposit(1000m);
        account.Withdraw(300m);
        Console.WriteLine($"Баланс после снятия 300: {account.Balance}");

        try
        {
            account.Withdraw(5000m);
        }
        catch (InsufficientFundsException ex)
        {
            Console.WriteLine(ex.Message);
        }

        Console.WriteLine($"Баланс: {account.Balance}");
    }
}

/// <summary>Недостаточно средств.</summary>
/// <param name="message">Описание.</param>
public class InsufficientFundsException(string message) : Exception(message);

/// <summary>Банковский счёт.</summary>
public class BankAccount
{
    private decimal _balance;

    /// <summary>Текущий баланс.</summary>
    public decimal Balance => _balance;

    /// <summary>Пополнение.</summary>
    /// <param name="amount">Сумма больше 0.</param>
    public void Deposit(decimal amount)
    {
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(amount);
        _balance += amount;
    }

    /// <summary>Снятие.</summary>
    /// <param name="amount">Сумма больше 0.</param>
    /// <exception cref="InsufficientFundsException">Сумма больше баланса.</exception>
    public void Withdraw(decimal amount)
    {
        ArgumentOutOfRangeException.ThrowIfNegativeOrZero(amount);
        if (amount > _balance)
        {
            throw new InsufficientFundsException($"Недостаточно средств: на счёте {_balance}, запрошено {amount}.");
        }

        _balance -= amount;
    }
}
