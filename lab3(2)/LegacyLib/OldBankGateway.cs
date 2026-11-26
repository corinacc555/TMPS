namespace LegacyLib;

// Bibliotecă "legacy" a băncii (cod terț) - NU se modifică.
// Interfața ei este incompatibilă cu aplicația noastră:
//   - suma se trimite în BANI (long), nu în lei (double);
//   - trebuie trimis codul valutei;
//   - rezultatul este un cod numeric (0 = succes), nu un bool.
public class OldBankGateway
{
    public const int Success = 0;
    public const int InvalidAmount = 1;
    public const int UnsupportedCurrency = 2;

    public int ChargeInBani(long amountInBani, string currencyCode)
    {
        if (amountInBani <= 0) return InvalidAmount;
        if (currencyCode != "MDL") return UnsupportedCurrency;

        Console.WriteLine($"   [OldBankGateway] Debitat {amountInBani} bani ({currencyCode}).");
        return Success;
    }
}
