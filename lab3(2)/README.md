# Laboratorul 2 — Structural Design Patterns (Florăria)

Aplicație consolă în C# (.NET 10) care plasează comenzi de buchete folosind
pattern-urile **Decorator**, **Adapter** și **Facade**, plus **Factory Method** din laboratorul cu pattern-uri creaționale.

## Cerințe

- .NET SDK 10.0 (`dotnet --version`)

## Structura

```text
lab3(2)/
├── FlowerShop.sln
├── LegacyLib/                  # bibliotecă "terță" (Adaptee) - nu se modifică
│   └── OldBankGateway.cs
├── FlowerShop/                 # aplicația
│   ├── Client/Program.cs       # codul client (demo)
│   ├── Domain/                 # modele: IBouquet, Bouquet
│   ├── Creational/             # Factory Method: BouquetCreator + subclase
│   └── Patterns/
│       ├── Decorator/          # BouquetDecorator + Ribbon/GiftCard/WrappingPaper
│       ├── Adapter/            # IPaymentProcessor + OldBankGatewayAdapter
│       └── Facade/             # OrderFacade + subsistemele lui
└── FlowerShop.Tests/           # teste xUnit
```

## Build și rulare

Din folderul `lab3(2)`:

```bash
dotnet build                     # compilează tot
dotnet run --project FlowerShop  # rulează programul (interactiv)
dotnet test                      # rulează toate testele (o singură comandă)
```

## Diagrame de clasă

### Decorator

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

### Adapter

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

### Facade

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

Raportul este în [REPORT.md](REPORT.md).
