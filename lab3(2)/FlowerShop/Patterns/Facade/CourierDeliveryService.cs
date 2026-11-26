using FlowerShop.Domain;

namespace FlowerShop.Patterns.Facade;

// Subsistem: programarea livrării.
public class CourierDeliveryService : IDeliveryService
{
    public void Schedule(IBouquet bouquet, string address)
    {
        Console.WriteLine($"   [Livrare] Curierul va livra comanda la adresa: {address}");
    }
}
