using FlowerShop.Domain;
using FlowerShop.Patterns.Strategy;

namespace FlowerShop.Tests;

public class StrategyTests
{
    [Fact]
    public void EachStrategy_ProducesExpectedResult()
    {
        Assert.Equal(200.0, new NoDiscount().Apply(200.0), 2);
        Assert.Equal(180.0, new StudentDiscount().Apply(200.0), 2);
        Assert.Equal(150.0, new LoyaltyCardDiscount().Apply(200.0), 2);
    }

    [Fact]
    public void PriceCalculator_StrategySwappedAtRuntime_ChangesTotal()
    {
        IBouquet bouquet = new Bouquet("Test", 200.0);
        var calculator = new PriceCalculator(new NoDiscount());

        double totalBefore = calculator.CalculateTotal(bouquet);
        calculator.SetStrategy(new StudentDiscount());
        double totalAfter = calculator.CalculateTotal(bouquet);

        Assert.Equal(200.0, totalBefore, 2);
        Assert.Equal(180.0, totalAfter, 2);
    }

    [Fact]
    public void LoyaltyCardDiscount_NeverGoesBelowZero()
    {
        Assert.Equal(0.0, new LoyaltyCardDiscount().Apply(30.0), 2);
    }
}
