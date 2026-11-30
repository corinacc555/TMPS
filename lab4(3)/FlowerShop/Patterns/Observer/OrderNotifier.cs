using FlowerShop.Domain;

namespace FlowerShop.Patterns.Observer;

// Subject: ține lista de observatori și îi anunță pe toți.
// Lucrează doar cu interfața IOrderObserver, nu cu clase concrete.
public class OrderNotifier
{
    private readonly List<IOrderObserver> _observers = new();

    public void Subscribe(IOrderObserver observer)
    {
        if (!_observers.Contains(observer)) _observers.Add(observer);
    }

    public void Unsubscribe(IOrderObserver observer)
    {
        _observers.Remove(observer);
    }

    public void Notify(Order order)
    {
        foreach (IOrderObserver observer in _observers.ToList())
        {
            observer.Update(order);
        }
    }
}
