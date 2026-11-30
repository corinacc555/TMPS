using FlowerShop.Domain;
using FlowerShop.Patterns.Observer;

namespace FlowerShop.Tests;

public class ObserverTests
{
    // Stub: notează fiecare status primit.
    private class ObserverStub : IOrderObserver
    {
        public List<string> ReceivedStatuses { get; } = new();

        public void Update(Order order) => ReceivedStatuses.Add(order.StatusName);
    }

    private static Order CreateOrder(OrderNotifier notifier) => new(new Bouquet("Test", 100.0), 100.0, notifier);

    [Fact]
    public void StateChange_NotifiesAllSubscribedObservers()
    {
        var notifier = new OrderNotifier();
        var first = new ObserverStub();
        var second = new ObserverStub();
        notifier.Subscribe(first);
        notifier.Subscribe(second);

        CreateOrder(notifier).Next();

        Assert.Equal(["Plătită"], first.ReceivedStatuses);
        Assert.Equal(["Plătită"], second.ReceivedStatuses);
    }

    [Fact]
    public void UnsubscribedObserver_IsNotNotified()
    {
        var notifier = new OrderNotifier();
        var subscribed = new ObserverStub();
        var unsubscribed = new ObserverStub();
        notifier.Subscribe(subscribed);
        notifier.Subscribe(unsubscribed);
        notifier.Unsubscribe(unsubscribed);

        CreateOrder(notifier).Next();

        Assert.Single(subscribed.ReceivedStatuses);
        Assert.Empty(unsubscribed.ReceivedStatuses);
    }
}
