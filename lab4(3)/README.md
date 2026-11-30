# Laboratorul 3 — Behavioral Design Patterns (Florăria)

Aplicație consolă interactivă în C# (.NET 10) care urmărește o comandă de flori folosind
pattern-urile **Strategy**, **State** și **Observer**. Refolosește **Factory Method** și **Decorator**
din laboratoarele anterioare.

## Cerințe

- .NET SDK 10.0 (`dotnet --version`)

## Structura

```text
lab4(3)/
├── FlowerShop.sln
├── FlowerShop/
│   ├── Client/Program.cs           # codul client (meniul interactiv)
│   ├── Domain/                     # IBouquet, Bouquet, Order
│   ├── Creational/                 # Factory Method (din lab-urile anterioare)
│   ├── Structural/Decorator/       # Decorator (din lab-ul anterior)
│   └── Patterns/
│       ├── Strategy/               # reducerile: IDiscountStrategy + PriceCalculator
│       ├── State/                  # statusul comenzii: IOrderState + 4 stări
│       └── Observer/               # notificările: OrderNotifier + IOrderObserver
└── FlowerShop.Tests/               # teste xUnit
```

## Build și rulare

Din folderul `lab4(3)`:

```bash
dotnet build                     # compilează tot
dotnet run --project FlowerShop  # rulează programul (interactiv)
dotnet test                      # rulează toate testele (o singură comandă)
```

## Diagrame de clasă

### Strategy

```mermaid
classDiagram
    class IDiscountStrategy {
        <<interface>>
        +Name string
        +Apply(double price) double
    }
    class NoDiscount {
        +Apply(double price) double
    }
    class StudentDiscount {
        +Apply(double price) double
    }
    class LoyaltyCardDiscount {
        +Apply(double price) double
    }
    class PriceCalculator {
        -IDiscountStrategy _strategy
        +SetStrategy(IDiscountStrategy strategy)
        +CalculateTotal(IBouquet bouquet) double
    }
    IDiscountStrategy <|.. NoDiscount : ConcreteStrategy
    IDiscountStrategy <|.. StudentDiscount : ConcreteStrategy
    IDiscountStrategy <|.. LoyaltyCardDiscount : ConcreteStrategy
    PriceCalculator o-- IDiscountStrategy : Context has-a Strategy
```

### State

```mermaid
classDiagram
    class Order {
        -IOrderState _state
        -OrderNotifier _notifier
        +StatusName string
        +Next()
        +Cancel()
        ~ChangeState(IOrderState newState)
    }
    class IOrderState {
        <<interface>>
        +Name string
        +Next(Order order)
        +Cancel(Order order)
    }
    class NewOrderState
    class PaidOrderState
    class DeliveredOrderState
    class CancelledOrderState
    Order o-- IOrderState : Context has-a State
    IOrderState <|.. NewOrderState : ConcreteState
    IOrderState <|.. PaidOrderState : ConcreteState
    IOrderState <|.. DeliveredOrderState : ConcreteState
    IOrderState <|.. CancelledOrderState : ConcreteState
```

Tranzițiile dintre stări:

```mermaid
stateDiagram-v2
    [*] --> Nouă
    Nouă --> Plătită : Next
    Nouă --> Anulată : Cancel
    Plătită --> Livrată : Next
    Plătită --> Anulată : Cancel
    Livrată --> [*]
    Anulată --> [*]
```

### Observer

```mermaid
classDiagram
    class OrderNotifier {
        -List~IOrderObserver~ _observers
        +Subscribe(IOrderObserver observer)
        +Unsubscribe(IOrderObserver observer)
        +Notify(Order order)
    }
    class IOrderObserver {
        <<interface>>
        +Update(Order order)
    }
    class CustomerSmsObserver {
        +Update(Order order)
    }
    class ShopLogObserver {
        +Update(Order order)
    }
    class Order
    OrderNotifier o-- IOrderObserver : Subject has-many Observers
    IOrderObserver <|.. CustomerSmsObserver : ConcreteObserver
    IOrderObserver <|.. ShopLogObserver : ConcreteObserver
    Order --> OrderNotifier : notifies on state change
```

Raportul este în [REPORT.md](REPORT.md).
