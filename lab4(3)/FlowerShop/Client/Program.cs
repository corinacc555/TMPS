using System.Text;
using FlowerShop.Creational;
using FlowerShop.Domain;
using FlowerShop.Patterns.Observer;
using FlowerShop.Patterns.Strategy;
using FlowerShop.Structural.Decorator;

namespace FlowerShop.Client;

public static class Program
{
    private const string YesAnswer = "da";

    // Strategiile disponibile. O reducere nouă = o clasă nouă + o linie aici.
    private static readonly IDiscountStrategy[] Discounts =
    {
        new NoDiscount(),
        new StudentDiscount(),
        new LoyaltyCardDiscount()
    };

    public static void Main()
    {
        Console.OutputEncoding = Encoding.UTF8;
        Console.InputEncoding = Encoding.UTF8;
        PrintTitle("FLORĂRIA - Behavioral Design Patterns");

        IBouquet bouquet = AddExtras(ChooseBouquetCreator().CreateBouquet());
        IDiscountStrategy discount = ChooseDiscount();
        double total = new PriceCalculator(discount).CalculateTotal(bouquet);

        OrderNotifier notifier = new OrderNotifier();
        IOrderObserver smsObserver = new CustomerSmsObserver();
        notifier.Subscribe(smsObserver);
        notifier.Subscribe(new ShopLogObserver());

        Order order = new Order(bouquet, total, notifier);
        PrintOrderSummary(order, discount);
        RunOrderMenu(order, notifier, smsObserver);
    }

    // Factory Method (din laboratoarele anterioare): alege fabrica de buchete.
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

    // Decorator (din laboratorul anterior): fiecare "da" împachetează buchetul.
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

    // Strategy: utilizatorul alege la runtime ce reducere se aplică.
    private static IDiscountStrategy ChooseDiscount()
    {
        while (true)
        {
            PrintDiscountMenu();
            bool isNumber = int.TryParse(Console.ReadLine(), out int choice);

            if (isNumber && choice >= 1 && choice <= Discounts.Length) return Discounts[choice - 1];

            Console.WriteLine("[!] Opțiune invalidă, încearcă din nou.");
        }
    }

    private static void PrintDiscountMenu()
    {
        Console.WriteLine("Alege reducerea:");
        for (int i = 0; i < Discounts.Length; i++)
        {
            Console.WriteLine($"{i + 1} - {Discounts[i].Name}");
        }
        Console.Write("> ");
    }

    private static void PrintOrderSummary(Order order, IDiscountStrategy discount)
    {
        PrintTitle("Comanda a fost creată");
        Console.WriteLine($"Buchet: {order.Bouquet.GetDescription()}");
        Console.WriteLine($"Preț: {order.Bouquet.GetPrice()} lei, {discount.Name} -> Total: {order.Total} lei");
        Console.WriteLine($"Status: {order.StatusName}");
    }

    // Meniul comenzii: acțiunile utilizatorului schimbă State-ul,
    // iar fiecare schimbare este anunțată Observerilor.
    private static void RunOrderMenu(Order order, OrderNotifier notifier, IOrderObserver smsObserver)
    {
        while (true)
        {
            PrintOrderMenu(order);
            string? choice = Console.ReadLine();

            if (choice is null or "0") return;

            HandleOrderChoice(choice, order, notifier, smsObserver);
        }
    }

    private static void PrintOrderMenu(Order order)
    {
        PrintTitle($"Status curent: {order.StatusName}");
        Console.WriteLine("1 - Avansează comanda (pasul următor)");
        Console.WriteLine("2 - Anulează comanda");
        Console.WriteLine("3 - Dezabonează notificările SMS");
        Console.WriteLine("4 - Abonează notificările SMS");
        Console.WriteLine("0 - Ieșire");
        Console.Write("> ");
    }

    private static void HandleOrderChoice(string choice, Order order, OrderNotifier notifier, IOrderObserver smsObserver)
    {
        switch (choice)
        {
            case "1": TryChangeStatus(order.Next); break;
            case "2": TryChangeStatus(order.Cancel); break;
            case "3": notifier.Unsubscribe(smsObserver); Console.WriteLine("SMS-urile au fost oprite."); break;
            case "4": notifier.Subscribe(smsObserver); Console.WriteLine("SMS-urile au fost pornite."); break;
            default: Console.WriteLine("[!] Opțiune invalidă."); break;
        }
    }

    // Starea curentă poate refuza tranziția; afișăm motivul în loc să oprim programul.
    private static void TryChangeStatus(Action statusChange)
    {
        try
        {
            statusChange();
        }
        catch (InvalidOperationException error)
        {
            Console.WriteLine($"[!] {error.Message}");
        }
    }

    private static void PrintTitle(string title)
    {
        Console.WriteLine();
        Console.WriteLine($"=== {title} ===");
    }
}
