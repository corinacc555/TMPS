using FlowerShop.Domain;

namespace FlowerShop.Structural.Decorator;

public class WrappingPaperDecorator : BouquetDecorator
{
    private const double WrappingPrice = 15.0;

    public WrappingPaperDecorator(IBouquet wrapped) : base(wrapped) { }

    public override string GetDescription() => base.GetDescription() + " + hârtie de ambalaj";

    public override double GetPrice() => base.GetPrice() + WrappingPrice;
}
