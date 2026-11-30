using FlowerShop.Domain;

namespace FlowerShop.Structural.Decorator;

// Decoratorul de bază: implementează IBouquet ȘI conține un IBouquet.
// Implicit doar deleagă apelurile către obiectul împachetat.
public abstract class BouquetDecorator : IBouquet
{
    private readonly IBouquet _wrapped;

    protected BouquetDecorator(IBouquet wrapped)
    {
        _wrapped = wrapped;
    }

    public virtual string GetDescription() => _wrapped.GetDescription();

    public virtual double GetPrice() => _wrapped.GetPrice();
}
