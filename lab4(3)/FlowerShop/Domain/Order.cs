using FlowerShop.Patterns.Observer;
using FlowerShop.Patterns.State;

namespace FlowerShop.Domain;

// Comanda: Context pentru State. Nu conține if/switch pe status,
// ci deleagă totul stării curente.
public class Order
{
    private readonly OrderNotifier _notifier;
    private IOrderState _state;

    public IBouquet Bouquet { get; }
    public double Total { get; }

    public Order(IBouquet bouquet, double total, OrderNotifier notifier)
    {
        Bouquet = bouquet;
        Total = total;
        _notifier = notifier;
        _state = new NewOrderState();
    }

    public string StatusName => _state.Name;

    public void Next() => _state.Next(this);

    public void Cancel() => _state.Cancel(this);

    // Doar stările (din același proiect) pot schimba starea; clientul nu poate.
    internal void ChangeState(IOrderState newState)
    {
        _state = newState;
        _notifier.Notify(this);
    }
}
