namespace FlowerShop.Patterns.Strategy;

// Reducere fixă: -50 lei, dar prețul nu coboară sub 0.
public class LoyaltyCardDiscount : IDiscountStrategy
{
    private const double FixedAmount = 50.0;

    public string Name => "Card de fidelitate (-50 lei)";

    public double Apply(double price) => Math.Max(0, price - FixedAmount);
}
