using FlowerShop.Domain;

namespace FlowerShop.Patterns.Observer;

// Observer: oricine vrea să afle când se schimbă statusul comenzii.
public interface IOrderObserver
{
    void Update(Order order);
}
