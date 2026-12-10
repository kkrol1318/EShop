# EShop – Lab 2 – Architektura aplikacji

## Zadanie 2 – Katalog niezmienników biznesowych, maszyna stanów i wzorzec projektowy

### Maszyna stanów agregatu Order

Diagram przedstawia cykl życia zamówienia na podstawie tablicy Event Storming

```mermaid
stateDiagram-v2
    [*] --> Draft: CreateDraft

    Draft --> Placed: PlaceOrder [koszyk niepusty i dane dostawy poprawne]
    Draft --> Cancelled: CancelOrder

    Placed --> Paid: MarkAsPaid [produkt zarezerwowany i płatność potwierdzona]
    Placed --> Cancelled: CancelOrder [zamówienie nieopłacone]

    Paid --> Shipped: MarkAsShipped [przesyłka wydana kurierowi]
    Shipped --> Delivered: MarkAsDelivered [potwierdzono dostarczenie przesyłki]

    Delivered --> [*]
    Cancelled --> [*]

    note right of Placed
        Zakaz dodawania, usuwania
        i zmiany ilości pozycji zamówienia.
    end note

    note right of Paid
        Zakaz bezpośredniego anulowania
        bez procesu zwrotu płatności.
    end note

    note right of Cancelled
        Zakaz opłacenia zamówienia.
    end note
```

### Katalog niezmienników biznesowych

| Agregat | Reguła biznesowa (niezmiennik) | Wyjątek domenowy |
|---|---|---|
| Cart (Koszyk) | Łączna liczba sztuk danego produktu w koszyku musi mieścić się w przedziale 1–99, również po ponownym dodaniu produktu. | InvalidQuantityException |
| Order (Zamówienie) | Po złożeniu zamówienia nie można dodawać, usuwać ani zmieniać ilości jego pozycji. | OrderModificationForbiddenException |
| Order (Zamówienie) | Opłaconego lub wysłanego zamówienia nie można bezpośrednio anulować bez procesu zwrotu płatności. | PaidOrderCancellationException |
| StockItem (Stan magazynowy) | Liczba rezerwowanych sztuk nie może przekraczać dostępnej puli produktów (AvailableQuantity = OnHand - Reserved). | InsufficientStockException |
| Order (Zamówienie) | Anulowanego zamówienia nie można oznaczyć jako opłacone. | CancelledOrderPaymentException |
| Order (Zamówienie) | Nie można oznaczyć zamówienia jako wysłane, jeżeli nie znajduje się w stanie Paid. | OrderShipmentForbiddenException |

### Scenariusze Given–When–Then

#### Scenariusz 1 – Poprawne opłacenie zamówienia (pozytywny)

- **Given:** Zamówienie znajduje się w stanie Placed, wszystkie produkty zostały zarezerwowane, a płatność została potwierdzona.
- **When:** Wywołano metodę MarkAsPaid().
- **Then:** Zamówienie zmienia stan na Paid.

#### Scenariusz 2 – Poprawne wysłanie zamówienia (pozytywny)

- **Given:** Zamówienie znajduje się w stanie Paid, a przesyłka została wydana kurierowi.
- **When:** Wywołano metodę MarkAsShipped().
- **Then:** Zamówienie zmienia stan na Shipped.

#### Scenariusz 3 – Próba anulowania opłaconego zamówienia (negatywny)

- **Given:** Zamówienie znajduje się w stanie Paid i nie przeprowadzono procesu zwrotu płatności.
- **When:** Wywołano metodę CancelOrder().
- **Then:** Zostaje rzucony wyjątek PaidOrderCancellationException, a stan zamówienia pozostaje Paid.

#### Scenariusz 4 – Próba wysłania nieopłaconego zamówienia (negatywny)

- **Given:** Zamówienie znajduje się w stanie Placed i nie zostało opłacone.
- **When:** Wywołano metodę MarkAsShipped().
- **Then:** Zostaje rzucony wyjątek OrderShipmentForbiddenException, a stan zamówienia pozostaje Placed.

### Wzorzec projektowy – Factory Method

W agregacie Order zastosowano projektowo wzorzec Factory Method. Metoda CreateDraft() będzie odpowiedzialna za tworzenie nowego zamówienia.

Metoda odpowiada za utworzenie zamówienia z unikalnym identyfikatorem OrderId, przypisanie go do klienta za pomocą CustomerId oraz ustawienie początkowego stanu Draft.

Prywatny konstruktor uniemożliwia bezpośrednie tworzenie zamówień z pominięciem metody wytwórczej.

Dzięki temu każde nowe zamówienie będzie miało stan Draft, zgodnie z przygotowanym diagramem stanów.

```mermaid
classDiagram
    class Order {
        +OrderId Id
        +CustomerId CustomerId
        +OrderStatus Status
        -Order()
        +CreateDraft(CustomerId customerId) Order$
    }

    class OrderId {
        +Guid Value
    }

    class CustomerId {
        +Guid Value
    }

    class OrderStatus {
        <<enumeration>>
        Draft
        Placed
        Paid
        Shipped
        Delivered
        Cancelled
    }

    Order --> OrderId
    Order --> CustomerId
    Order --> OrderStatus
```