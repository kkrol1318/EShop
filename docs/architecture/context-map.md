# EShop – Lab 3 – Architektura aplikacji

##  Klasyfikacja poddomen, Mapa Kontekstów i granica Anti-Corruption Layer

###  Klasyfikacja poddomen i karta Bounded Context Canvas

#### Klasyfikacja poddomen

| Kontekst | Klasyfikacja (Core / Supporting / Generic) | Główne agregaty (z Lab 2) | Uzasadnienie biznesowe | Mikroarchitektura wewnątrz modułu |
|---|---|---|---|---|
| Sprzedaż (Checkout) | Core | Cart, Order | Odpowiada za proces zakupowy, zarządzanie koszykiem oraz składanie zamówień. Sprawny i intuicyjny proces zakupowy może zwiększyć sprzedaż i ograniczyć liczbę porzuconych koszyków. | Rich Domain Model + Clean Architecture – ze względu na liczne reguły biznesowe oraz maszynę stanów agregatu Order. |
| Płatności (Payments) | Generic | Payment | Obsługa płatności i weryfikacja ich poprawności to standardowe funkcjonalności sklepów internetowych, które mogą wykorzystywać gotowe rozwiązania dostawców płatności. | Transaction Script – obsługa płatności opiera się na określonych operacjach oraz integracji z zewnętrzną bramką płatniczą. |
| Magazyn (Inventory) | Supporting | StockItem | Zapewnia dostępność produktów, ich rezerwację oraz kompletowanie zamówień. Wspiera proces sprzedaży i zapobiega sprzedaży niedostępnych produktów. | Rich Domain Model + Clean Architecture – ze względu na konieczność ochrony niezmiennika dotyczącego ilości dostępnych i rezerwowanych produktów. |
| Wysyłka (Shipping) | Supporting | Shipment | Odpowiada za przekazanie przesyłki kurierowi oraz monitorowanie jej dostarczenia. Wspiera realizację zamówień, wykorzystując usługi zewnętrznej firmy kurierskiej. | Transaction Script – operacje związane z wysyłką mają określoną kolejność i obejmują integrację z systemem firmy kurierskiej. |

#### Bounded Context Canvas – Sprzedaż (Checkout)

| Pole | Opis |
|---|---|
| Nazwa i cel kontekstu | Checkout (Sprzedaż) – zarządzanie koszykiem klienta, składanie zamówień oraz kontrolowanie ich cyklu życia. |
| Klasyfikacja strategiczna | Core Domain – główny proces biznesowy sklepu internetowego, odpowiadający za realizację zakupów. |
| Ubiquitous Language (język domenowy) | **Cart** – koszyk klienta; **Order** – zamówienie; **OrderLine** – pozycja zamówienia; **Quantity** – ilość produktu; **ShippingAddress** – adres dostawy; **CustomerId** – identyfikator klienta; **OrderStatus** – stan zamówienia. |
| Reguły biznesowe (niezmienniki z Lab 2) | Ilość danego produktu musi mieścić się w zakresie 1–99. Po złożeniu zamówienia nie można modyfikować jego pozycji. Opłaconego lub wysłanego zamówienia nie można bezpośrednio anulować bez procesu zwrotu płatności. Anulowanego zamówienia nie można opłacić. Zamówienia nie można wysłać, jeżeli nie zostało opłacone. |
| Komunikacja przychodząca | **Komendy:** CreateDraft, AddItem, PlaceOrder, CancelOrder, MarkAsPaid, MarkAsShipped, MarkAsDelivered. **Zapytania:** GetOrder, GetOrdersByCustomerId. |
| Komunikacja wychodząca | **Zdarzenia:** OrderPlaced (złożono zamówienie), OrderCancelled (anulowano zamówienie). |
| Zależności | **Inventory** – rezerwacja produktów i potwierdzanie ich dostępności. **Payments** – potwierdzanie płatności. **Shipping** – potwierdzanie wydania i dostarczenia przesyłki. Zależności pośrednie od bramki płatniczej przez Payments oraz systemu firmy kurierskiej przez Shipping. |


### Diagram Context Map

#### Mapa Kontekstów

```mermaid
flowchart LR

    Checkout["Sprzedaż (Checkout)"]
    Payments["Płatności (Payments)"]
    Inventory["Magazyn (Inventory)"]
    Shipping["Wysyłka (Shipping)"]

    PaymentGateway["Bramka płatnicza"]
    Courier["System firmy kurierskiej"]

    Checkout -->|"[U] Open Host Service + Published Language [D]"| Inventory
    Checkout -->|"[U] Open Host Service + Published Language [D]"| Payments
    Checkout -->|"[U] Open Host Service + Published Language [D]"| Shipping

    Inventory -->|"[U] Customer-Supplier [D]"| Checkout
    Payments -->|"[U] Customer-Supplier [D]"| Checkout
    Shipping -->|"[U] Customer-Supplier [D]"| Checkout

    PaymentGateway -->|"[U] Conformist [D]"| Payments
    Courier -->|"[U] Anti-Corruption Layer [D]"| Shipping

    style Checkout fill:#9CCBED,stroke:#569BD5,color:#000
    style Payments fill:#C7A2DB,stroke:#9565B0,color:#000
    style Inventory fill:#A0DFC0,stroke:#58BB85,color:#000
    style Shipping fill:#FBCD80,stroke:#E9A43F,color:#000
    style PaymentGateway fill:#DDDDDD,stroke:#888888,color:#000
    style Courier fill:#DDDDDD,stroke:#888888,color:#000
```

#### Uzasadnienie relacji

| Relacja | Wzorzec | Kto dyktuje model | Uzasadnienie wyboru | Główne ryzyko |
|---|---|---|---|---|
| Checkout [U] → Inventory [D] | Open Host Service + Published Language | Checkout | Inventory korzysta z kontraktów dotyczących złożenia i anulowania zamówienia, aby zarządzać rezerwacją produktów. | Zmiana kontraktu zdarzeń może wymagać dostosowania Inventory. |
| Checkout [U] → Payments [D] | Open Host Service + Published Language | Checkout | Payments korzysta z informacji o zamówieniu i jego wartości w celu realizacji płatności. | Zmiana kontraktu zamówienia może wpłynąć na obsługę płatności. |
| Checkout [U] → Shipping [D] | Open Host Service + Published Language | Checkout | Shipping korzysta z informacji o stanie zamówienia i adresie dostawy. Zamówienie może zostać wysłane dopiero po opłaceniu. | Zmiana kontraktu zamówienia może zakłócić proces wysyłki. |
| Inventory [U] → Checkout [D] | Customer-Supplier | Inventory, uwzględniając potrzeby Checkout | Inventory odpowiada za dostępność i rezerwację produktów, a Checkout potrzebuje potwierdzenia możliwości realizacji zamówienia. | Brak aktualnej informacji o dostępności może prowadzić do sprzedaży niedostępnych produktów. |
| Payments [U] → Checkout [D] | Customer-Supplier | Payments, uwzględniając potrzeby Checkout | Checkout potrzebuje potwierdzenia płatności, aby zmienić stan zamówienia na Paid. | Opóźnione potwierdzenie płatności może opóźnić realizację zamówienia. |
| Shipping [U] → Checkout [D] | Customer-Supplier | Shipping, uwzględniając potrzeby Checkout | Shipping przekazuje informacje o wysłaniu i dostarczeniu przesyłki, umożliwiając zmianę stanu zamówienia na Shipped lub Delivered. | Opóźnione informacje mogą powodować nieaktualny stan zamówienia. |
| Bramka płatnicza [U] → Payments [D] | Conformist | Bramka płatnicza | Payments jest poddomeną Generic i dostosowuje kontrakt integracji do gotowego rozwiązania dostawcy płatności. | Uzależnienie integracji od zmian API dostawcy płatności. |
| System firmy kurierskiej [U] → Shipping [D] | Anti-Corruption Layer | Shipping w zakresie własnego modelu, system kurierski w zakresie zewnętrznego API | Shipping tłumaczy obce pola, statusy przesyłek i kody błędów na własny model domenowy. | Koszt utrzymania warstwy tłumaczącej i ryzyko błędów mapowania. |


### Specyfikacja Anti-Corruption Layer

Wybrana relacja: System firmy kurierskiej [U] → Shipping [D].

Celem ACL jest ochrona modelu domenowego kontekstu Shipping przed
obcymi formatami danych, statusami przesyłek i kodami błędów
zewnętrznego systemu firmy kurierskiej.

#### Diagram przepływu ACL

```mermaid
flowchart TD

    A["Port domenowy: ICourierPort"]
    B["Translator: CourierModelTranslator"]
    C["Adapter komunikacyjny: CourierApiAdapter"]
    D["System firmy kurierskiej"]

    A -->|"Dane przesyłki"| B
    B -->|"Dane w formacie kuriera"| C
    C -->|"Żądanie nadania przesyłki"| D
    D -->|"Odpowiedź systemu"| C
    C -->|"Odpowiedź zewnętrzna"| B

    B --> E{"Czy nadanie powiodło się?"}
    E -->|"Tak"| F["Numer przesyłki"]
    E -->|"Nie: INVALID_ADDRESS"| G["InvalidShippingAddressException"]

    F --> A
    G --> A

    style A fill:#FBCD80,stroke:#E9A43F,color:#000
    style B fill:#FBCD80,stroke:#E9A43F,color:#000
    style C fill:#FBCD80,stroke:#E9A43F,color:#000
    style D fill:#DDDDDD,stroke:#888888,color:#000
    style F fill:#A0DFC0,stroke:#58BB85,color:#000
    style G fill:#F5A3A3,stroke:#CC5555,color:#000
```


#### Port domenowy – ICourierPort

Port domenowy umożliwia nadanie przesyłki za pomocą danych
wyrażonych w naszym języku domenowym, bez zależności
od typów zewnętrznego systemu firmy kurierskiej.

```csharp
public interface ICourierPort
{
    Task<string> CreateShipmentAsync(
        ShipmentId shipmentId,
        ShippingAddress shippingAddress,
        CancellationToken ct);
}
```

Metoda CreateShipmentAsync przyjmuje identyfikator przesyłki
oraz adres dostawy i zwraca numer przesyłki.
W przypadku odrzucenia adresu przez system kurierski
zgłaszany jest wyjątek InvalidShippingAddressException.


#### Tabela mapowania

Nazwy pól i kodów błędów systemu kurierskiego są przykładowe,
ponieważ nie wybrano konkretnego dostawcy usług kurierskich.

| Obce pole lub kod błędu | Odpowiednik w naszym modelu | Sposób mapowania |
|---|---|---|
| street_address, zip_code, city, country | ShippingAddress (Value Object) | Mapowanie atrybutów Street, PostalCode, City i Country na odpowiednie pola adresowe systemu kurierskiego. |
| tracking_number | TrackingNumber (string) | Odczyt numeru przesyłki zwróconego przez system kurierski. |
| INVALID_ADDRESS | InvalidShippingAddressException | Translator zamienia obcy kod błędu na wyjątek z naszego modelu. |