using FlowerShop.Domain;

namespace FlowerShop.Patterns.Facade;

// Subsistem: afișarea bonului.
public class ConsoleReceiptPrinter : IReceiptPrinter
{
    public void Print(IBouquet bouquet)
    {
        Console.WriteLine($"   [Bon] {bouquet.GetDescription()} -> {bouquet.GetPrice()} lei");
    }
}
