using System.Text;
using FlowerShop.Creational;
using FlowerShop.Domain;
using FlowerShop.Patterns.Adapter;
using FlowerShop.Patterns.Decorator;
using FlowerShop.Patterns.Facade;
using LegacyLib;

namespace FlowerShop.Client;

public static class Program
{
    public static void Main()
    {
        Console.OutputEncoding = Encoding.UTF8;
        PrintTitle("FLORĂRIA - Structural Design Patterns");

        OrderFacade orderFacade = CreateOrderFacade();

        PrintTitle("Comanda 1: trandafiri + panglică + felicitare");
        PlaceOrder(orderFacade, CreateRoseOrder(), "str. Ștefan cel Mare 1, Chișinău");

        PrintTitle("Comanda 2: lalele + hârtie de ambalaj + panglică");
        PlaceOrder(orderFacade, CreateTulipOrder(), "bd. Dacia 10, Chișinău");
    }

    // Asamblează Facade-ul și îi dă subsistemele (plata prin Adapter).
    private static OrderFacade CreateOrderFacade()
    {
        IPaymentProcessor payment = new OldBankGatewayAdapter(new OldBankGateway());
        return new OrderFacade(payment, new ConsoleReceiptPrinter(), new CourierDeliveryService());
    }

    // Factory Method creează buchetul, Decoratorii adaugă extra-uri.
    private static IBouquet CreateRoseOrder()
    {
        BouquetCreator creator = new RoseBouquetCreator();
        IBouquet bouquet = creator.CreateBouquet();
        return new GiftCardDecorator(new RibbonDecorator(bouquet));
    }

    private static IBouquet CreateTulipOrder()
    {
        BouquetCreator creator = new TulipBouquetCreator();
        IBouquet bouquet = creator.CreateBouquet();
        return new RibbonDecorator(new WrappingPaperDecorator(bouquet));
    }

    private static void PlaceOrder(OrderFacade orderFacade, IBouquet bouquet, string address)
    {
        bool success = orderFacade.PlaceOrder(bouquet, address);
        Console.WriteLine(success ? "   Rezultat: comanda a fost plasată cu succes." : "   Rezultat: plata a eșuat.");
    }

    private static void PrintTitle(string title)
    {
        Console.WriteLine();
        Console.WriteLine($"=== {title} ===");
    }
}
