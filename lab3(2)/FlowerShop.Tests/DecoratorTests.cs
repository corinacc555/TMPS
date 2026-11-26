using FlowerShop.Domain;
using FlowerShop.Patterns.Decorator;

namespace FlowerShop.Tests;

public class DecoratorTests
{
    private static IBouquet CreateBaseBouquet() => new Bouquet("Buchet test", 100.0);

    [Fact]
    public void Decorators_StackedInAnyOrder_GiveSamePrice()
    {
        IBouquet ribbonThenCard = new GiftCardDecorator(new RibbonDecorator(CreateBaseBouquet()));
        IBouquet cardThenRibbon = new RibbonDecorator(new GiftCardDecorator(CreateBaseBouquet()));

        Assert.Equal(115.0, ribbonThenCard.GetPrice());
        Assert.Equal(ribbonThenCard.GetPrice(), cardThenRibbon.GetPrice());
    }

    [Fact]
    public void Decorators_StackedThreeTimes_AddEveryExtraToDescriptionAndPrice()
    {
        IBouquet bouquet = new WrappingPaperDecorator(new GiftCardDecorator(new RibbonDecorator(CreateBaseBouquet())));

        Assert.Equal("Buchet test + panglică + felicitare + hârtie de ambalaj", bouquet.GetDescription());
        Assert.Equal(130.0, bouquet.GetPrice());
    }
}
