using FlowerShop.Domain;

namespace FlowerShop.Patterns.Decorator;

public class GiftCardDecorator : BouquetDecorator
{
    private const double GiftCardPrice = 5.0;

    public GiftCardDecorator(IBouquet wrapped) : base(wrapped) { }

    public override string GetDescription() => base.GetDescription() + " + felicitare";

    public override double GetPrice() => base.GetPrice() + GiftCardPrice;
}
