using FlowerShop.Domain;

namespace FlowerShop.Patterns.Facade;

public interface IReceiptPrinter
{
    void Print(IBouquet bouquet);
}
