namespace FlowerShop.Domain;

// Buchetul simplu, fără extra-uri (ConcreteComponent în Decorator).
public class Bouquet : IBouquet
{
    private readonly string _description;
    private readonly double _price;

    public Bouquet(string description, double price)
    {
        _description = description;
        _price = price;
    }

    public string GetDescription() => _description;

    public double GetPrice() => _price;
}
