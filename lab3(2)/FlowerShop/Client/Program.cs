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
    private const string YesAnswer = "da";

    public static void Main()
    {
        Console.OutputEncoding = Encoding.UTF8;
        Console.InputEncoding = Encoding.UTF8;
        PrintTitle("FLORĂRIA - Structural Design Patterns");

        OrderFacade orderFacade = CreateOrderFacade();

        BouquetCreator creator = ChooseBouquetCreator();
        IBouquet bouquet = AddExtras(creator.CreateBouquet());
        string address = AskAddress();

        PrintTitle("Plasarea comenzii");
        PlaceOrder(orderFacade, bouquet, address);
    }

    // Asamblează Facade-ul și îi dă subsistemele (plata prin Adapter).
    private static OrderFacade CreateOrderFacade()
    {
        IPaymentProcessor payment = new OldBankGatewayAdapter(new OldBankGateway());
        return new OrderFacade(payment, new ConsoleReceiptPrinter(), new CourierDeliveryService());
    }

    // Factory Method: utilizatorul alege ce fabrică de buchete se folosește.
    private static BouquetCreator ChooseBouquetCreator()
    {
        while (true)
        {
            PrintBouquetMenu();
            string? choice = Console.ReadLine();

            if (choice == "1") return new RoseBouquetCreator();
            if (choice == "2") return new TulipBouquetCreator();

            Console.WriteLine("[!] Opțiune invalidă, încearcă din nou.");
        }
    }

    private static void PrintBouquetMenu()
    {
        Console.WriteLine("Alege buchetul:");
        Console.WriteLine("1 - Trandafiri (350 lei)");
        Console.WriteLine("2 - Lalele (300 lei)");
        Console.Write("> ");
    }

    // Decorator: fiecare extra ales împachetează buchetul de până acum.
    private static IBouquet AddExtras(IBouquet bouquet)
    {
        if (AskYesNo("Adaugi panglică (+10 lei)?")) bouquet = new RibbonDecorator(bouquet);
        if (AskYesNo("Adaugi felicitare (+5 lei)?")) bouquet = new GiftCardDecorator(bouquet);
        if (AskYesNo("Adaugi hârtie de ambalaj (+15 lei)?")) bouquet = new WrappingPaperDecorator(bouquet);
        return bouquet;
    }

    private static bool AskYesNo(string question)
    {
        Console.Write($"{question} (da/nu) > ");
        string? answer = Console.ReadLine();
        return answer?.Trim().ToLower() == YesAnswer;
    }

    private static string AskAddress()
    {
        while (true)
        {
            Console.Write("Adresa de livrare > ");
            string? address = Console.ReadLine();

            if (!string.IsNullOrWhiteSpace(address)) return address.Trim();

            Console.WriteLine("[!] Adresa nu poate fi goală.");
        }
    }

    // Facade: o singură apelare plasează toată comanda.
    private static void PlaceOrder(OrderFacade orderFacade, IBouquet bouquet, string address)
    {
        bool success = orderFacade.PlaceOrder(bouquet, address);
        Console.WriteLine(success ? "Rezultat: comanda a fost plasată cu succes." : "Rezultat: plata a eșuat.");
    }

    private static void PrintTitle(string title)
    {
        Console.WriteLine();
        Console.WriteLine($"=== {title} ===");
    }
}
