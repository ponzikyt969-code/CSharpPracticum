using CSharpPracticum.Tasks.Level3;
using Xunit;

namespace CSharpPracticum.Tests;

/// <summary>Проверка функции, на которой демонстрируется git bisect.</summary>
public class BisectTests
{
    /// <summary>Сумма от 1 до 10 равна 55.</summary>
    [Fact]
    public void SumUpTo_Ten_Returns55() => Assert.Equal(55, Task50_GitBisect.SumUpTo(10));
}
