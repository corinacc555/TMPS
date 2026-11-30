using FlowerShop.Domain;

namespace FlowerShop.Patterns.Observer;

public class CustomerSmsObserver : IOrderObserver
{
    public void Update(Order order)
    {
        Console.WriteLine($"   [SMS client] Comanda dvs. are acum statusul: {order.StatusName}");
    }
}
