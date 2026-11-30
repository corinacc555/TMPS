namespace FlowerShop.Patterns.Strategy;

// Strategy: interfața comună pentru toate felurile de reducere.
public interface IDiscountStrategy
{
    string Name { get; }
    double Apply(double price);
}
