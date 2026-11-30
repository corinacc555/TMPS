using FlowerShop.Domain;
using FlowerShop.Patterns.Observer;

namespace FlowerShop.Tests;

public class StateTests
{
    private static Order CreateOrder() => new(new Bouquet("Test", 100.0), 100.0, new OrderNotifier());

    [Fact]
    public void Next_AllowsValidTransitions_NewToPaidToDelivered()
    {
        Order order = CreateOrder();
        Assert.Equal("Nouă", order.StatusName);

        order.Next();
        Assert.Equal("Plătită", order.StatusName);

        order.Next();
        Assert.Equal("Livrată", order.StatusName);
    }

    [Fact]
    public void Cancel_DeliveredOrder_IsRejectedAndStateStaysTheSame()
    {
        Order order = CreateOrder();
        order.Next();
        order.Next();

        Assert.Throws<InvalidOperationException>(() => order.Cancel());
        Assert.Equal("Livrată", order.StatusName);
    }

    [Fact]
    public void Next_CancelledOrder_IsRejected()
    {
        Order order = CreateOrder();
        order.Cancel();

        Assert.Equal("Anulată", order.StatusName);
        Assert.Throws<InvalidOperationException>(() => order.Next());
    }
}
