namespace FlowerShop.Patterns.Strategy;

public class NoDiscount : IDiscountStrategy
{
    public string Name => "Fără reducere";

    public double Apply(double price) => price;
}
