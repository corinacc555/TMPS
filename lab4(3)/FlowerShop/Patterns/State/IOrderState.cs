using FlowerShop.Domain;

namespace FlowerShop.Patterns.State;

// State: fiecare stare decide singură ce se întâmplă la "Next" și la "Cancel".
public interface IOrderState
{
    string Name { get; }
    void Next(Order order);
    void Cancel(Order order);
}
