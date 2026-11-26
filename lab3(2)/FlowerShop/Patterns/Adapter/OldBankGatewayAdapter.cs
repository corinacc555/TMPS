using LegacyLib;

namespace FlowerShop.Patterns.Adapter;

// Adapter: face ca OldBankGateway (Adaptee, cod terț) să arate ca un IPaymentProcessor.
public class OldBankGatewayAdapter : IPaymentProcessor
{
    private const string Currency = "MDL";
    private readonly OldBankGateway _gateway;

    public OldBankGatewayAdapter(OldBankGateway gateway)
    {
        _gateway = gateway;
    }

    public bool Pay(double amountInLei)
    {
        long amountInBani = ConvertToBani(amountInLei);
        int resultCode = _gateway.ChargeInBani(amountInBani, Currency);
        return IsSuccess(resultCode);
    }

    private static long ConvertToBani(double amountInLei) => (long)Math.Round(amountInLei * 100);

    private static bool IsSuccess(int resultCode) => resultCode == OldBankGateway.Success;
}
