using FlowerShop.Domain;

namespace FlowerShop.Patterns.Facade;

public interface IDeliveryService
{
    void Schedule(IBouquet bouquet, string address);
}
