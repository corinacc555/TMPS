using FlowerShop.Domain;

namespace FlowerShop.Patterns.Strategy;

// Context: calculează prețul folosind strategia curentă, care poate fi schimbată la runtime.
public class PriceCalculator
{
    private IDiscountStrategy _strategy;

    public PriceCalculator(IDiscountStrategy strategy)
    {
        _strategy = strategy;
    }

    public void SetStrategy(IDiscountStrategy strategy)
    {
        _strategy = strategy;
    }

    public double CalculateTotal(IBouquet bouquet) => _strategy.Apply(bouquet.GetPrice());
}
