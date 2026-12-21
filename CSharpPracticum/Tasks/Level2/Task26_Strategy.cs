using CSharpPracticum.Common;

namespace CSharpPracticum.Tasks.Level2;

/// <summary>Задание 26. Паттерн «Стратегия» (скидки)</summary>
[TaskInfo(26, "interface, внедрение через конструктор")]
public class Task26_Strategy : ITask
{
    /// <inheritdoc />
    public string Title => "Паттерн «Стратегия» (скидки)";

    /// <inheritdoc />
    public string Description => "Калькулятор скидок через паттерн «Стратегия».";

    /// <inheritdoc />
    public string[] Requirements => ["IDiscountStrategy.Apply", "NoDiscount, VipDiscount 10%, PromoDiscount 20%", "PriceCalculator получает стратегию в конструкторе"];

    /// <inheritdoc />
    public void Run()
    {
        const decimal price = 1000m;
        IDiscountStrategy[] strategies = [new NoDiscount(), new VipDiscount(), new PromoDiscount()];
        foreach (IDiscountStrategy strategy in strategies)
        {
            var calculator = new PriceCalculator(strategy);
            Console.WriteLine($"{strategy.GetType().Name}: {price} → {calculator.Calculate(price):F2}");
        }
    }
}

/// <summary>Стратегия скидки.</summary>
public interface IDiscountStrategy
{
    /// <summary>Возвращает цену со скидкой.</summary>
    /// <param name="price">Исходная цена.</param>
    decimal Apply(decimal price);
}

/// <summary>Без скидки.</summary>
public class NoDiscount : IDiscountStrategy
{
    /// <inheritdoc />
    public decimal Apply(decimal price) => price;
}

/// <summary>VIP-скидка 10%.</summary>
public class VipDiscount : IDiscountStrategy
{
    /// <inheritdoc />
    public decimal Apply(decimal price) => price * 0.9m;
}

/// <summary>Промо-скидка 20%.</summary>
public class PromoDiscount : IDiscountStrategy
{
    /// <inheritdoc />
    public decimal Apply(decimal price) => price * 0.8m;
}

/// <summary>Калькулятор цены, не знающий деталей скидок.</summary>
/// <param name="strategy">Стратегия скидки.</param>
public class PriceCalculator(IDiscountStrategy strategy)
{
    /// <summary>Итоговая цена.</summary>
    /// <param name="price">Исходная цена, не меньше 0.</param>
    public decimal Calculate(decimal price)
    {
        ArgumentOutOfRangeException.ThrowIfNegative(price);
        return strategy.Apply(price);
    }
}
