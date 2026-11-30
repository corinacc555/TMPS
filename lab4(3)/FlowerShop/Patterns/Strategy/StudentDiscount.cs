namespace FlowerShop.Patterns.Strategy;

// Reducere procentuală: -10%.
public class StudentDiscount : IDiscountStrategy
{
    private const double Percent = 0.10;

    public string Name => "Reducere student (-10%)";

    public double Apply(double price) => price - price * Percent;
}
