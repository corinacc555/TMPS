using FlowerShop.Domain;

namespace FlowerShop.Structural.Decorator;

public class RibbonDecorator : BouquetDecorator
{
    private const double RibbonPrice = 10.0;

    public RibbonDecorator(IBouquet wrapped) : base(wrapped) { }

    public override string GetDescription() => base.GetDescription() + " + panglică";

    public override double GetPrice() => base.GetPrice() + RibbonPrice;
}
