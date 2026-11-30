# Raport de Laborator 3: Behavioral Design Patterns

**Tema:** Urmărirea unei comenzi într-o florărie
**Disciplina:** Tehnici și Mecanisme de Proiectare Software (TMPS)
**Limbaj:** C# (.NET 10), aplicație consolă interactivă

## 1. Descrierea domeniului

Aplicația continuă florăria din laboratoarele anterioare. Utilizatorul alege un buchet (Factory Method),
îi adaugă extra-uri (Decorator), apoi alege o reducere (**Strategy**). Se creează comanda, care trece prin
statusurile Nouă → Plătită → Livrată sau poate fi Anulată (**State**). La fiecare schimbare de status sunt anunțați
automat clientul, prin SMS, și jurnalul florăriei (**Observer**). Utilizatorul poate opri sau porni SMS-urile în timpul rulării.

Drumul principal prin pattern-uri:

```text
Utilizatorul alege "Avansează comanda"
  -> Order.Next()                      [State - Context]
       -> NewOrderState.Next(order)    [State - ConcreteState decide tranziția]
            -> order.ChangeState(new PaidOrderState())
                 -> OrderNotifier.Notify(order)        [Observer - Subject]
                      -> CustomerSmsObserver.Update()  [Observer - ConcreteObserver]
                      -> ShopLogObserver.Update()      [Observer - ConcreteObserver]
```

Comportamentul se schimbă la runtime (cerința avansată A): reducerea este aleasă de utilizator,
statusul se schimbă prin comenzile din meniu, iar observatorul SMS poate fi abonat sau dezabonat din meniu.

Exemplu de rulare (`dotnet run --project FlowerShop`):

```text
=== FLORĂRIA - Behavioral Design Patterns ===
Alege buchetul:
1 - Trandafiri (350 lei)
2 - Lalele (300 lei)
> 1
Adaugi panglică (+10 lei)? (da/nu) > da
Adaugi felicitare (+5 lei)? (da/nu) > nu
Adaugi hârtie de ambalaj (+15 lei)? (da/nu) > nu
Alege reducerea:
1 - Fără reducere
2 - Reducere student (-10%)
3 - Card de fidelitate (-50 lei)
> 2

=== Comanda a fost creată ===
Buchet: Buchet de 7 trandafiri + panglică
Preț: 360 lei, Reducere student (-10%) -> Total: 324 lei
Status: Nouă

=== Status curent: Nouă ===
1 - Avansează comanda (pasul următor)
2 - Anulează comanda
3 - Dezabonează notificările SMS
4 - Abonează notificările SMS
0 - Ieșire
> 1
   [SMS client] Comanda dvs. are acum statusul: Plătită
   [Jurnal florărie] Buchet de 7 trandafiri + panglică -> Plătită

=== Status curent: Plătită ===
> 3
SMS-urile au fost oprite.

=== Status curent: Plătită ===
> 1
   [Jurnal florărie] Buchet de 7 trandafiri + panglică -> Livrată

=== Status curent: Livrată ===
> 2
[!] O comandă livrată nu mai poate fi anulată.
```

### Privire de ansamblu asupra pattern-urilor comportamentale

| Pattern | Intenția | Folosit |
|---|---|---|
| Chain of Responsibility | Trimite o cerere de-a lungul unui lanț de handleri până o tratează unul | – |
| Command | Transformă o cerere într-un obiect, ca să poată fi pusă în coadă, logată sau anulată (undo) | – |
| Interpreter | Definește o gramatică și evaluează propoziții dintr-un limbaj simplu | – |
| Iterator | Parcurge o colecție fără să-i expună structura internă | – |
| Mediator | Obiectele comunică printr-un mediator central, nu direct între ele | – |
| Memento | Salvează și restaurează starea unui obiect fără a încălca încapsularea | – |
| Observer | Anunță automat obiectele dependente când se schimbă starea unui obiect | ✅ |
| State | Schimbă comportamentul unui obiect când i se schimbă starea internă | ✅ |
| Strategy | Algoritmi interschimbabili, aleși la runtime | ✅ |
| Template Method | Scheletul algoritmului în clasa de bază, pașii în subclase | – |
| Visitor | Adaugă operații noi pe o structură de obiecte fără a-i modifica clasele | – |

## 2. Pattern-urile implementate

### 2.1 Strategy

**Problema rezolvată:** florăria are mai multe feluri de reducere, unele procentuale, altele fixe. Fără Strategy,
calculul prețului ar fi un `if/else` lung care trebuie modificat la fiecare reducere nouă. Cu Strategy, fiecare reducere
e o clasă separată, iar `PriceCalculator` folosește doar interfața `IDiscountStrategy`. Utilizatorul alege reducerea la runtime.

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

Roluri: `IDiscountStrategy` = Strategy, `NoDiscount` / `StudentDiscount` / `LoyaltyCardDiscount` = ConcreteStrategy, `PriceCalculator` = Context.

Cod: [PriceCalculator.cs](FlowerShop/Patterns/Strategy/PriceCalculator.cs), [StudentDiscount.cs](FlowerShop/Patterns/Strategy/StudentDiscount.cs)

```csharp
public class PriceCalculator
{
    private IDiscountStrategy _strategy;

    public PriceCalculator(IDiscountStrategy strategy)
    {
        _strategy = strategy;
    }

    public void SetStrategy(IDiscountStrategy strategy)
    {
        _strategy = strategy;
    }

    public double CalculateTotal(IBouquet bouquet) => _strategy.Apply(bouquet.GetPrice());
}

public class StudentDiscount : IDiscountStrategy
{
    private const double Percent = 0.10;

    public string Name => "Reducere student (-10%)";
    public double Apply(double price) => price - price * Percent;
}
```

`PriceCalculator` nu conține niciun `if` despre tipul reducerii: deleagă calculul strategiei curente,
care poate fi înlocuită oricând cu `SetStrategy`. Clientul alege strategia dintr-un tablou de `IDiscountStrategy`,
deci o reducere nouă înseamnă o clasă nouă și o linie în acel tablou.

**Teste** ([StrategyTests.cs](FlowerShop.Tests/StrategyTests.cs)):

| Test | Ce verifică |
|---|---|
| `EachStrategy_ProducesExpectedResult` | 200 lei → 200 (fără reducere), 180 (student), 150 (card) |
| `PriceCalculator_StrategySwappedAtRuntime_ChangesTotal` | Același calculator dă 200, apoi 180 după `SetStrategy` |
| `LoyaltyCardDiscount_NeverGoesBelowZero` | Reducerea fixă nu produce un preț negativ |

### 2.2 State

**Problema rezolvată:** ce poate face o comandă depinde de statusul ei. O comandă nouă poate fi plătită sau anulată,
dar una livrată nu mai poate fi anulată. Fără State, `Order` ar avea un `switch` pe un enum în fiecare metodă.
Cu State, fiecare status e o clasă care decide singură tranzițiile permise, iar `Order` doar deleagă.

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

Roluri: `Order` = Context, `IOrderState` = State, `NewOrderState` / `PaidOrderState` / `DeliveredOrderState` / `CancelledOrderState` = ConcreteState.

Cod: [Order.cs](FlowerShop/Domain/Order.cs), [NewOrderState.cs](FlowerShop/Patterns/State/NewOrderState.cs), [DeliveredOrderState.cs](FlowerShop/Patterns/State/DeliveredOrderState.cs)

```csharp
// Order (Context) - doar deleagă stării curente
public void Next() => _state.Next(this);
public void Cancel() => _state.Cancel(this);

internal void ChangeState(IOrderState newState)
{
    _state = newState;
    _notifier.Notify(this);
}

// NewOrderState - tranziții permise
public void Next(Order order) => order.ChangeState(new PaidOrderState());
public void Cancel(Order order) => order.ChangeState(new CancelledOrderState());

// DeliveredOrderState - tranziții interzise
public void Next(Order order) =>
    throw new InvalidOperationException("Comanda este deja livrată.");
public void Cancel(Order order) =>
    throw new InvalidOperationException("O comandă livrată nu mai poate fi anulată.");
```

`Order` nu are niciun `switch` pe status. Același apel `order.Next()` face lucruri diferite în funcție de obiectul-stare curent.
`ChangeState` este `internal`, deci doar stările pot schimba starea, nu codul client.

**Teste** ([StateTests.cs](FlowerShop.Tests/StateTests.cs)):

| Test | Ce verifică |
|---|---|
| `Next_AllowsValidTransitions_NewToPaidToDelivered` | Tranzițiile valide: Nouă → Plătită → Livrată |
| `Cancel_DeliveredOrder_IsRejectedAndStateStaysTheSame` | Anularea unei comenzi livrate e respinsă, iar starea rămâne „Livrată” |
| `Next_CancelledOrder_IsRejected` | Nouă → Anulată e permisă, dar o comandă anulată nu mai poate avansa |

### 2.3 Observer

**Problema rezolvată:** la fiecare schimbare de status trebuie anunțați clientul (SMS) și jurnalul florăriei, iar pe viitor
poate și alții (curier, email). Dacă `Order` i-ar apela direct, ar trebui modificată la fiecare destinatar nou.
Cu Observer, `OrderNotifier` ține o listă de `IOrderObserver` și îi anunță pe toți; observatorii se pot abona și dezabona la runtime.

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

Roluri: `OrderNotifier` = Subject, `IOrderObserver` = Observer, `CustomerSmsObserver` / `ShopLogObserver` = ConcreteObserver.

Cod: [OrderNotifier.cs](FlowerShop/Patterns/Observer/OrderNotifier.cs)

```csharp
public class OrderNotifier
{
    private readonly List<IOrderObserver> _observers = new();

    public void Subscribe(IOrderObserver observer)
    {
        if (!_observers.Contains(observer)) _observers.Add(observer);
    }

    public void Unsubscribe(IOrderObserver observer)
    {
        _observers.Remove(observer);
    }

    public void Notify(Order order)
    {
        foreach (IOrderObserver observer in _observers.ToList())
        {
            observer.Update(order);
        }
    }
}
```

Subject-ul cunoaște doar interfața `IOrderObserver`, deci un observator nou nu necesită modificări aici.
`ToList()` parcurge o copie a listei, ca un observator care se dezabonează în timpul notificării să nu strice bucla.

**Teste** ([ObserverTests.cs](FlowerShop.Tests/ObserverTests.cs)):

| Test | Ce verifică |
|---|---|
| `StateChange_NotifiesAllSubscribedObservers` | O schimbare de stare ajunge la toți observatorii abonați |
| `UnsubscribedObserver_IsNotNotified` | Un observator dezabonat nu mai primește notificări |

### 2.4 Reutilizare din laboratoarele anterioare

- **Factory Method:** [BouquetCreator.cs](FlowerShop/Creational/BouquetCreator.cs), cu `RoseBouquetCreator` și `TulipBouquetCreator`, creează buchetul de bază.
- **Decorator:** [Structural/Decorator/](FlowerShop/Structural/Decorator/) adaugă extra-urile. Prețul buchetului decorat este cel pe care se aplică Strategy-ul.

### 2.5 Rezultatul testelor

Comanda: `dotnet test --logger "console;verbosity=normal"`

```text
  Passed FlowerShop.Tests.StateTests.Next_AllowsValidTransitions_NewToPaidToDelivered [201 ms]
  Passed FlowerShop.Tests.StrategyTests.EachStrategy_ProducesExpectedResult [201 ms]
  Passed FlowerShop.Tests.StrategyTests.PriceCalculator_StrategySwappedAtRuntime_ChangesTotal [< 1 ms]
  Passed FlowerShop.Tests.StrategyTests.LoyaltyCardDiscount_NeverGoesBelowZero [< 1 ms]
  Passed FlowerShop.Tests.StateTests.Cancel_DeliveredOrder_IsRejectedAndStateStaysTheSame [1 ms]
  Passed FlowerShop.Tests.StateTests.Next_CancelledOrder_IsRejected [< 1 ms]
  Passed FlowerShop.Tests.ObserverTests.StateChange_NotifiesAllSubscribedObservers [217 ms]
  Passed FlowerShop.Tests.ObserverTests.UnsubscribedObserver_IsNotNotified [1 ms]
Total tests: 8
     Passed: 8
```

### 2.6 Deschis pentru extindere (Open/Closed)

- **Reducere nouă** (ex. Black Friday -30%): clasă nouă `BlackFridayDiscount : IDiscountStrategy` și o linie în tabloul `Discounts` din `Program`.
- **Status nou** (ex. „În livrare” între Plătită și Livrată): clasă nouă `ShippingOrderState : IOrderState`; se schimbă doar tranziția din `PaidOrderState`, unde stă regula care se modifică.
- **Destinatar nou de notificări** (ex. curierul): clasă nouă `CourierObserver : IOrderObserver`, abonată cu `notifier.Subscribe(...)`.

## 3. Concluzii

Cel mai greu a fost să decid cine are voie să schimbe starea comenzii. Dacă `ChangeState` ar fi publică, clientul ar putea sări
direct de la „Nouă” la „Livrată” și tranzițiile ar ajunge împrăștiate prin cod. Făcând-o `internal`, doar clasele-stare decid tranzițiile.
O altă problemă a fost legătura dintre State și Observer: am ales ca notificarea să se facă într-un singur loc, în `ChangeState`,
ca nicio tranziție să nu poată „uita” să anunțe observatorii.

Ce aș face diferit: aș folosi `decimal` în loc de `double` pentru prețuri și aș adăuga pattern-ul Command peste acțiunile din meniu,
ca să existe un istoric al acțiunilor și posibilitatea de undo.
