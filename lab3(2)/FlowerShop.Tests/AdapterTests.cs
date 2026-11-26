using FlowerShop.Patterns.Adapter;
using LegacyLib;

namespace FlowerShop.Tests;

public class AdapterTests
{
    private static IPaymentProcessor CreateAdapter() => new OldBankGatewayAdapter(new OldBankGateway());

    [Fact]
    public void Pay_ValidAmount_TranslatesLeiToBaniAndReturnsTrue()
    {
        var output = new StringWriter();
        Console.SetOut(output);

        bool result = CreateAdapter().Pay(350.50);

        Assert.True(result);
        Assert.Contains("Debitat 35050 bani (MDL)", output.ToString());
    }

    [Fact]
    public void Pay_InvalidAmount_TranslatesErrorCodeToFalse()
    {
        bool result = CreateAdapter().Pay(0);

        Assert.False(result);
    }
}
