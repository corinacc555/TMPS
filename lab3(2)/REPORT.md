# Raport de Laborator 2: Structural Design Patterns

**Tema:** Plasarea comenzilor într-o florărie
**Disciplina:** Tehnici și Mecanisme de Proiectare Software (TMPS)
**Limbaj:** C# (.NET 10), aplicație consolă

## 1. Descrierea domeniului

Aplicația simulează plasarea unei comenzi într-o florărie. Clientul alege un buchet de bază
(trandafiri sau lalele), îi adaugă extra-uri (panglică, felicitare, hârtie de ambalaj),
apoi comanda este plătită printr-o bibliotecă veche a băncii, se tipărește bonul și se programează livrarea.

Fluxul principal trece prin toate pattern-urile:

```text
Program (client)
  -> BouquetCreator.CreateBouquet()        [Factory Method - din lab-ul creațional]
  -> RibbonDecorator / GiftCardDecorator   [Decorator]
  -> OrderFacade.PlaceOrder()              [Facade]
       -> OldBankGatewayAdapter.Pay()      [Adapter]
            -> OldBankGateway.ChargeInBani()  [LegacyLib - cod terț]
       -> IReceiptPrinter.Print()
       -> IDeliveryService.Schedule()
```

Programul este interactiv: utilizatorul alege buchetul, extra-urile și adresa.
Exemplu de rulare (`dotnet run --project FlowerShop`):

```text
=== FLORĂRIA - Structural Design Patterns ===
Alege buchetul:
1 - Trandafiri (350 lei)
2 - Lalele (300 lei)
> 1
Adaugi panglică (+10 lei)? (da/nu) > da
Adaugi felicitare (+5 lei)? (da/nu) > nu
Adaugi hârtie de ambalaj (+15 lei)? (da/nu) > da
Adresa de livrare > str. Ștefan cel Mare 1

=== Plasarea comenzii ===
   [OldBankGateway] Debitat 37500 bani (MDL).
   [Bon] Buchet de 7 trandafiri + panglică + hârtie de ambalaj -> 375 lei
   [Livrare] Curierul va livra comanda la adresa: str. Ștefan cel Mare 1
Rezultat: comanda a fost plasată cu succes.
```

Extra-urile alese sunt aplicate la runtime, câte un decorator pentru fiecare răspuns „da”
(metoda `AddExtras` din [Program.cs](FlowerShop/Client/Program.cs)).

### Privire de ansamblu asupra pattern-urilor structurale

| Pattern | Intenția | Folosit |
|---|---|---|
| Adapter | Face o clasă existentă, cu interfață incompatibilă, să lucreze cu codul nostru | ✅ |
| Bridge | Separă abstracția de implementare, ca ambele să varieze independent | – |
| Composite | Tratează uniform obiectele individuale și grupurile de obiecte | – |
| Decorator | Adaugă responsabilități unui obiect la runtime, prin împachetare | ✅ |
| Facade | Oferă o interfață simplă către un subsistem complex | ✅ |
| Flyweight | Partajează starea comună între multe obiecte mici, pentru a economisi memorie | – |
| Proxy | Controlează accesul la un obiect printr-un înlocuitor cu aceeași interfață | – |

## 2. Pattern-urile implementate

### 2.1 Decorator

**Problema rezolvată:** un buchet poate avea orice combinație de extra-uri. Fără Decorator ar trebui
câte o subclasă pentru fiecare combinație (`BouquetWithRibbon`, `BouquetWithRibbonAndCard`, ...).
Cu Decorator, fiecare extra este o clasă separată, iar combinațiile se fac la runtime.

```mermaid
classDiagram
    class IBouquet {
        <<interface>>
        +GetDescription() string
        +GetPrice() double
    }
    class Bouquet {
        -string _description
        -double _price
        +GetDescription() string
        +GetPrice() double
    }
    class BouquetDecorator {
        <<abstract>>
        -IBouquet _wrapped
        +GetDescription() string
        +GetPrice() double
    }
    class RibbonDecorator {
        +GetDescription() string
        +GetPrice() double
    }
    class GiftCardDecorator {
        +GetDescription() string
        +GetPrice() double
    }
    class WrappingPaperDecorator {
        +GetDescription() string
        +GetPrice() double
    }
    IBouquet <|.. Bouquet : Component / ConcreteComponent
    IBouquet <|.. BouquetDecorator : Decorator
    BouquetDecorator o-- IBouquet : wraps
    BouquetDecorator <|-- RibbonDecorator : ConcreteDecorator
    BouquetDecorator <|-- GiftCardDecorator : ConcreteDecorator
    BouquetDecorator <|-- WrappingPaperDecorator : ConcreteDecorator
```

Roluri: `IBouquet` = Component, `Bouquet` = ConcreteComponent, `BouquetDecorator` = Decorator de bază,
`RibbonDecorator`, `GiftCardDecorator`, `WrappingPaperDecorator` = ConcreteDecorator.

Cod: [BouquetDecorator.cs](FlowerShop/Patterns/Decorator/BouquetDecorator.cs), [RibbonDecorator.cs](FlowerShop/Patterns/Decorator/RibbonDecorator.cs)

```csharp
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

public class RibbonDecorator : BouquetDecorator
{
    private const double RibbonPrice = 10.0;

    public RibbonDecorator(IBouquet wrapped) : base(wrapped) { }

    public override string GetDescription() => base.GetDescription() + " + panglică";
    public override double GetPrice() => base.GetPrice() + RibbonPrice;
}
```

Decoratorul **implementează** `IBouquet` și în același timp **conține** un `IBouquet`. De aceea un decorator
poate împacheta un buchet simplu sau un alt decorator, iar fiecare adaugă doar partea lui peste rezultatul celui interior.

**Teste** ([DecoratorTests.cs](FlowerShop.Tests/DecoratorTests.cs)):

| Test | Ce verifică |
|---|---|
| `Decorators_StackedInAnyOrder_GiveSamePrice` | Panglică+felicitare și felicitare+panglică dau același preț (115 lei) |
| `Decorators_StackedThreeTimes_AddEveryExtraToDescriptionAndPrice` | 3 decoratori stivuiți adaugă fiecare extra în descriere și în preț |

### 2.2 Adapter

**Problema rezolvată:** banca ne oferă biblioteca `OldBankGateway` (proiectul separat `LegacyLib`, tratat ca
cod terț pe care nu îl modificăm). Interfața ei este incompatibilă cu aplicația: primește suma în **bani** (`long`),
cere codul valutei și întoarce un **cod numeric** de eroare. Aplicația vrea doar `bool Pay(double amountInLei)`.
Adapter-ul face traducerea, iar restul aplicației nu știe că există biblioteca veche.

```mermaid
classDiagram
    class IPaymentProcessor {
        <<interface>>
        +Pay(double amountInLei) bool
    }
    class OldBankGatewayAdapter {
        -OldBankGateway _gateway
        +Pay(double amountInLei) bool
        -ConvertToBani(double amountInLei) long
        -IsSuccess(int resultCode) bool
    }
    class OldBankGateway {
        +ChargeInBani(long amountInBani, string currencyCode) int
    }
    class OrderFacade {
        +PlaceOrder(IBouquet bouquet, string address) bool
    }
    IPaymentProcessor <|.. OldBankGatewayAdapter : Target / Adapter
    OldBankGatewayAdapter --> OldBankGateway : Adaptee
    OrderFacade --> IPaymentProcessor : Client
```

Roluri: `IPaymentProcessor` = Target, `OldBankGatewayAdapter` = Adapter, `OldBankGateway` = Adaptee, `OrderFacade` = Client.

Cod: [OldBankGatewayAdapter.cs](FlowerShop/Patterns/Adapter/OldBankGatewayAdapter.cs)

```csharp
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
```

`Pay` traduce în ambele direcții: datele de intrare (lei → bani, adaugă valuta) și rezultatul (cod numeric → `bool`).

**Teste** ([AdapterTests.cs](FlowerShop.Tests/AdapterTests.cs)):

| Test | Ce verifică |
|---|---|
| `Pay_ValidAmount_TranslatesLeiToBaniAndReturnsTrue` | 350.50 lei ajung în bibliotecă ca 35050 bani MDL, iar codul 0 devine `true` |
| `Pay_InvalidAmount_TranslatesErrorCodeToFalse` | Codul de eroare al bibliotecii (suma 0) devine `false` |

### 2.3 Facade

**Problema rezolvată:** plasarea unei comenzi înseamnă mai mulți pași în ordinea corectă: plata, bonul, livrarea
(și oprire dacă plata eșuează). În loc ca clientul să cunoască toate subsistemele, apelează o singură metodă:
`OrderFacade.PlaceOrder`. Facade-ul doar deleagă, nu conține logică de business.

```mermaid
classDiagram
    class OrderFacade {
        -IPaymentProcessor _payment
        -IReceiptPrinter _receiptPrinter
        -IDeliveryService _delivery
        +PlaceOrder(IBouquet bouquet, string address) bool
    }
    class IPaymentProcessor {
        <<interface>>
        +Pay(double amountInLei) bool
    }
    class IReceiptPrinter {
        <<interface>>
        +Print(IBouquet bouquet)
    }
    class IDeliveryService {
        <<interface>>
        +Schedule(IBouquet bouquet, string address)
    }
    class OldBankGatewayAdapter
    class ConsoleReceiptPrinter
    class CourierDeliveryService
    class Program {
        +Main()
    }
    Program --> OrderFacade : Client
    OrderFacade --> IPaymentProcessor : subsystem
    OrderFacade --> IReceiptPrinter : subsystem
    OrderFacade --> IDeliveryService : subsystem
    IPaymentProcessor <|.. OldBankGatewayAdapter
    IReceiptPrinter <|.. ConsoleReceiptPrinter
    IDeliveryService <|.. CourierDeliveryService
```

Roluri: `OrderFacade` = Facade, `IPaymentProcessor` / `IReceiptPrinter` / `IDeliveryService` și implementările lor = Subsystem, `Program` = Client.

Cod: [OrderFacade.cs](FlowerShop/Patterns/Facade/OrderFacade.cs)

```csharp
public class OrderFacade
{
    private readonly IPaymentProcessor _payment;
    private readonly IReceiptPrinter _receiptPrinter;
    private readonly IDeliveryService _delivery;

    public OrderFacade(IPaymentProcessor payment, IReceiptPrinter receiptPrinter, IDeliveryService delivery)
    {
        _payment = payment;
        _receiptPrinter = receiptPrinter;
        _delivery = delivery;
    }

    public bool PlaceOrder(IBouquet bouquet, string address)
    {
        bool isPaid = _payment.Pay(bouquet.GetPrice());
        if (!isPaid) return false;

        _receiptPrinter.Print(bouquet);
        _delivery.Schedule(bouquet, address);
        return true;
    }
}
```

Facade-ul depinde doar de interfețe (primite în constructor), deci nu știe nici de Adapter, nici de biblioteca veche.
Singura lui responsabilitate este ordinea pașilor.

**Teste** ([FacadeTests.cs](FlowerShop.Tests/FacadeTests.cs)) — folosesc stub-uri care notează ce pas s-a apelat:

| Test | Ce verifică |
|---|---|
| `PlaceOrder_PaymentSucceeds_CallsSubsystemsInRightOrder` | Pașii sunt apelați exact în ordinea `pay → print → deliver` |
| `PlaceOrder_PaymentFails_DoesNotPrintOrDeliver` | Dacă plata eșuează, nu se tipărește bonul și nu se livrează |

### 2.4 Reutilizare din laboratorul creațional: Factory Method

Buchetele de bază (obiectele pe care lucrează Decoratorii) sunt create prin Factory Method:
[BouquetCreator.cs](FlowerShop/Creational/BouquetCreator.cs) cu subclasele `RoseBouquetCreator` și `TulipBouquetCreator`.

### 2.5 Rezultatul testelor

Comanda: `dotnet test --logger "console;verbosity=normal"`

```text
  Passed FlowerShop.Tests.DecoratorTests.Decorators_StackedInAnyOrder_GiveSamePrice [12 ms]
  Passed FlowerShop.Tests.AdapterTests.Pay_ValidAmount_TranslatesLeiToBaniAndReturnsTrue [9 ms]
  Passed FlowerShop.Tests.AdapterTests.Pay_InvalidAmount_TranslatesErrorCodeToFalse [< 1 ms]
  Passed FlowerShop.Tests.DecoratorTests.Decorators_StackedThreeTimes_AddEveryExtraToDescriptionAndPrice [2 ms]
  Passed FlowerShop.Tests.FacadeTests.PlaceOrder_PaymentSucceeds_CallsSubsystemsInRightOrder [22 ms]
  Passed FlowerShop.Tests.FacadeTests.PlaceOrder_PaymentFails_DoesNotPrintOrDeliver [< 1 ms]
Total tests: 6
     Passed: 6
```

### 2.6 Deschis pentru extindere (Open/Closed)

- **Extra nou** (ex. cutie cadou): o clasă nouă `GiftBoxDecorator : BouquetDecorator`. Nu se modifică nimic existent.
- **Metodă de plată nouă** (ex. cash): o clasă nouă `CashPaymentProcessor : IPaymentProcessor`, transmisă Facade-ului.
- **Buchet nou** (ex. bujori): o clasă nouă `PeonyBouquetCreator : BouquetCreator`.
- **Livrare nouă** (ex. ridicare din magazin): o clasă nouă `StorePickupService : IDeliveryService`.

## 3. Concluzii

Cel mai greu a fost să păstrez Facade-ul simplu: e tentant să pui în el și calculul prețului, și formatarea bonului,
dar atunci devine o „god class”. Am rezolvat asta dând fiecare pas unei interfețe separate și lăsând Facade-ului doar ordinea.
La Adapter a fost important ca biblioteca veche să stea într-un proiect separat (`LegacyLib`), ca să fie clar că nu o modificăm.

Ce aș face diferit: aș folosi `decimal` în loc de `double` pentru bani (evită erorile de rotunjire) și
aș adăuga un Proxy în fața plății (de ex. verificarea unei limite maxime) — se poate face fără a modifica
Facade-ul, pentru că Proxy-ul ar implementa tot `IPaymentProcessor`.
