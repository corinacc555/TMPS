namespace FlowerShop.Domain;

// Interfața comună pentru orice buchet (Component în Decorator).
public interface IBouquet
{
    string GetDescription();
    double GetPrice();
}
