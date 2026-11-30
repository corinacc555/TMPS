using FlowerShop.Domain;

namespace FlowerShop.Patterns.Observer;

public class ShopLogObserver : IOrderObserver
{
    public void Update(Order order)
    {
        Console.WriteLine($"   [Jurnal florărie] {order.Bouquet.GetDescription()} -> {order.StatusName}");
    }
}
