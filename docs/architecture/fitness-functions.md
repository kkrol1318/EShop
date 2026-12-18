# EShop – Lab 4 – Architektura aplikacji

## Zadanie 1 – Projekt architektonicznych funkcji przystosowania (Fitness Functions) i reguł dla AGENTS.md

### Strażnicy czystości warstw i modelu domenowego wewnątrz mikroserwisu

Reguły dotyczą mikroserwisów EShop.Checkout, EShop.Payments, EShop.Inventory oraz EShop.Shipping, zgodnie z Mapą Kontekstów z Lab 3.

| ID | Nazwa strażnika | Zakres (Warstwa / Przestrzeń nazw) | Reguła weryfikowalna (Predykat techniczny) | Jaki błąd AI / programisty zatrzymuje? | Narzędzie weryfikacji |
|---|---|---|---|---|---|
| FF-01 | Czystość technologiczna warstwy Domain | EShop.Checkout.Domain, EShop.Payments.Domain, EShop.Inventory.Domain, EShop.Shipping.Domain | Żaden projekt ani typ w wymienionych warstwach Domain nie może posiadać zależności od warstw Application, Infrastructure i Presentation ani od przestrzeni nazw Microsoft.EntityFrameworkCore, Microsoft.AspNetCore, System.Net.Http oraz Confluent.Kafka. | Dodanie atrybutów EF Core do agregatu Order lub bezpośredniego wywołania HTTP w modelu Payment. | NetArchTest.Rules + xUnit, kontrola referencji w plikach .csproj |
| FF-02 | Enkapsulacja niezmienników w agregatach i Value Objects | EShop.Checkout.Domain, EShop.Payments.Domain, EShop.Inventory.Domain, EShop.Shipping.Domain | Żadna encja, agregat ani Value Object w warstwie Domain nie może posiadać właściwości z publicznym mutowalnym setterem (public set). Wyjątek stanowi init w niemutowalnych rekordach. Reguła chroni agregaty Cart, Order, Payment, StockItem i Shipment oraz Value Objects Quantity, ShippingAddress, Money i CardNumber. | Bezpośrednia zmiana ilości produktu z pominięciem limitu 1–99, modyfikacja pozycji po złożeniu zamówienia, anulowanie opłaconego lub wysłanego zamówienia bez procesu zwrotu płatności, opłacenie anulowanego zamówienia, wysłanie nieopłaconego zamówienia lub rezerwacja większej liczby produktów niż dostępna. | System.Reflection + xUnit |
| FF-03 | Izolacja warstwy Application i hermetyzacja CQRS | EShop.Checkout.Application, EShop.Payments.Application, EShop.Inventory.Application, EShop.Shipping.Application | Żaden projekt ani typ w wymienionych warstwach Application nie może zależeć od warstw Infrastructure i Presentation. Wszystkie klasy o nazwach kończących się na CommandHandler lub QueryHandler muszą być internal sealed. | Bezpośrednie uzależnienie OrderService od SqlOrderRepository zamiast korzystania z interfejsu IOrderRepository oraz udostępnienie wewnętrznych klas obsługujących komendy i zapytania. | NetArchTest.Rules + xUnit, System.Reflection |
| FF-04 | Szczelność granicy Anti-Corruption Layer | EShop.Shipping.Infrastructure.Acl, EShop.Shipping.Application, EShop.Shipping.Domain | Wszystkie typy w EShop.Shipping.Infrastructure.Acl, w tym CourierModelTranslator, CourierApiAdapter oraz planowane obce modele CourierRequestDto i CourierResponseDto, muszą być internal. Żaden typ z EShop.Shipping.Domain ani EShop.Shipping.Application, w tym port ICourierPort, nie może zależeć od tych klas. | Przeniesienie obcych pól street_address, zip_code, tracking_number lub kodu INVALID_ADDRESS z systemu kurierskiego bezpośrednio do modelu domenowego Shipping albo sygnatury portu ICourierPort. | NetArchTest.Rules + xUnit, System.Reflection |

### Strażnicy autonomii między mikroserwisami oraz funkcje dynamiczne

#### Strażnik statyczny – izolacja mikroserwisów

| ID | Nazwa strażnika | Zakres (Warstwa / Przestrzeń nazw) | Reguła weryfikowalna (Predykat techniczny) | Jaki błąd AI / programisty zatrzymuje? | Narzędzie weryfikacji |
|---|---|---|---|---|---|
| FF-05 | Izolacja pomiędzy mikroserwisami w kodzie i bazie danych | `EShop.Checkout.*`, `EShop.Payments.*`, `EShop.Inventory.*`, `EShop.Shipping.*` | Żaden projekt w src/Services nie może posiadać bezpośrednich referencji projektowych ani zależności od przestrzeni nazw należących do innego mikroserwisu. Mikroserwisy nie mogą współdzielić tabel, tworzyć kluczy obcych ani wykonywać złączeń JOIN pomiędzy bazami lub schematami różnych mikroserwisów. Liczba takich zależności musi wynosić 0. | Dodanie referencji z EShop.Checkout.Application do EShop.Shipping.Domain lub bezpośrednie połączenie tabel zamówień i przesyłek za pomocą JOIN. | NetArchTest.Rules + xUnit, kontrola plików .csproj, skrypty kontrolne SQL (sys.foreign_keys, sys.tables, sys.schemas), kontrola wykonywanych zapytań SQL |

#### Dynamiczne i kontraktowe funkcje przystosowania

Wybrana komunikacja: Checkout jako konsument kontraktu HTTP udostępnianego przez Shipping.

| ID | Chroniona granica i typ funkcji | Warunek weryfikowalny i próg akceptacji (SLO) | Kiedy się uruchamia i co robi przy naruszeniu? |
|---|---|---|---|
| FF-06 | Zgodność kontraktowa HTTP z OpenAPI 3.1 (Atomowa + Dynamiczna + Wyzwalana) | 100% żądań i odpowiedzi wszystkich endpointów z prefiksem /api/v1/shipments musi być zgodnych z kontraktem docs/contracts/openapi-shipping.yaml, w tym z kodami HTTP, wymaganymi polami JSON, ograniczeniami Value Objects oraz strukturą błędów ProblemDetails. | Testy integracyjne i kontraktowe w potoku CI (WebApplicationFactory / Testcontainers). Naruszenie reguły blokuje publikację obrazu Docker mikroserwisu Shipping. |
| FF-07 | Wydajność, niezawodność i idempotentność na granicy sieci (Holistyczna + Dynamiczna + Ciągła) | Dla operacji POST /api/v1/shipments czas odpowiedzi p95 < 400 ms, odsetek błędów HTTP 5xx < 0,5% w oknie 5-minutowym oraz 0 zduplikowanych przesyłek przy ponowieniu żądania z tym samym nagłówkiem Idempotency-Key. | Ciągłe monitorowanie za pomocą OpenTelemetry / Prometheus oraz testy obciążeniowe i integracyjne. Przekroczenie progów wydajności lub niezawodności generuje alert SLO, a wykrycie duplikatu powoduje niepowodzenie testu. |

#### Diagram rozmieszczenia architektonicznych funkcji przystosowania

```mermaid
flowchart TB

    subgraph Checkout["Mikroserwis Checkout (EShop.Checkout.*)"]

        subgraph CInfrastructure["Infrastructure"]
            CRepository["SqlOrderRepository i CheckoutDbContext"]
            CHttp["Planowany adapter HTTP do Shipping"]
        end

        CPresentation["Presentation<br/>OrdersController"]
        CApplication["Application<br/>OrderService, IOrderRepository<br/>FF-03: izolacja warstwy i hermetyzacja CQRS"]
        CDomain["Domain<br/>Cart, Order, Quantity, ShippingAddress<br/>FF-01: brak zależności technologicznych<br/>FF-02: brak publicznych mutowalnych setterów"]

        CPresentation --> CApplication
        CApplication --> CDomain
        CRepository --> CApplication
        CRepository --> CDomain
        CHttp --> CApplication

    end

    Forbidden["ZABRONIONE – FF-05<br/>Bezpośrednie referencje w kodzie<br/>Wspólne tabele, FOREIGN KEY i JOIN"]

    Allowed["DOZWOLONE – FF-05<br/>Komunikacja HTTP / OpenAPI"]

    subgraph Shipping["Mikroserwis Shipping (EShop.Shipping.*)"]

        Contract["Kontrakt sieciowy OpenAPI 3.1<br/>openapi-shipping.yaml<br/>FF-06: 100% zgodności z kontraktem<br/>FF-07: p95 poniżej 400 ms, 5xx poniżej 0,5%, 0 duplikatów"]

        SPresentation["Presentation"]
        SApplication["Application<br/>ICourierPort<br/>FF-03: izolacja warstwy i hermetyzacja CQRS"]
        SDomain["Domain<br/>Shipment, ShipmentId, ShippingAddress<br/>FF-01: brak zależności technologicznych<br/>FF-02: enkapsulacja modelu"]

        subgraph SInfrastructure["Planowana Infrastructure"]
            SData["Persystencja danych Shipping"]
            SACL["Anti-Corruption Layer<br/>CourierModelTranslator, CourierApiAdapter<br/>FF-04: obce modele i adapter internal"]
        end

        Contract --> SPresentation
        SPresentation --> SApplication
        SApplication --> SDomain
        SACL --> SApplication
        SData --> SDomain

    end

    Courier["System firmy kurierskiej"]

    CRepository -.-> Forbidden
    Forbidden -.-> SData

    CHttp --> Allowed
    Allowed --> Contract

    SACL <-->|"Zewnętrzne API"| Courier

    style Checkout fill:#9CCBED,stroke:#569BD5,color:#000
    style Shipping fill:#FBCD80,stroke:#E9A43F,color:#000

    style CInfrastructure fill:#FFF2B3,stroke:#C4A94D,color:#000
    style SInfrastructure fill:#FFF2B3,stroke:#C4A94D,color:#000

    style CPresentation fill:#EEEEEE,stroke:#888888,color:#000
    style SPresentation fill:#EEEEEE,stroke:#888888,color:#000

    style CApplication fill:#D6E8FF,stroke:#569BD5,color:#000
    style SApplication fill:#D6E8FF,stroke:#569BD5,color:#000

    style CDomain fill:#D5F5D5,stroke:#58BB85,color:#000
    style SDomain fill:#D5F5D5,stroke:#58BB85,color:#000

    style Forbidden fill:#F5A3A3,stroke:#CC5555,color:#000
    style Allowed fill:#A0DFC0,stroke:#58BB85,color:#000
    style Contract fill:#A0DFC0,stroke:#58BB85,color:#000

    style Courier fill:#DDDDDD,stroke:#888888,color:#000
```

### Utworzenie kontraktów

Kontrakt OpenAPI 3.1 dla mikroserwisu Shipping znajduje się w pliku `docs/contracts/openapi-shipping.yaml`.

#### Polityka wersjonowania i kompatybilności kontraktu OpenAPI (EShop.Shipping.Presentation)

1. **Strategia wersjonowania:** Stosujemy wersjonowanie głównej wersji w ścieżce URI (`/api/v1/shipments/...`).

2. **Zasada niezmienności wersji v1:** W ramach `/api/v1/` dozwolone są wyłącznie zmiany kompatybilne wstecznie, takie jak dodanie opcjonalnego pola w żądaniu z wartością domyślną, dodanie nowego pola w odpowiedzi lub dodanie nowego podzasobu.

3. **Zakaz Breaking Changes in-place:** Zmiana nazwy istniejącego pola JSON, zmiana typu danych, usunięcie pola z odpowiedzi lub dodanie wymaganego pola w żądaniu są zabronione w `/api/v1/` i wymagają wystawienia równoległego kontraktu `/api/v2/` zgodnie ze wzorcem Expand–Contract.

4. **Reguły Tolerant Reader dla klienta (EShop.Checkout):**
   - Planowany klient HTTP w EShop.Checkout.Infrastructure nie może rzucać wyjątków przy pojawieniu się nowych, nieznanych pól w odpowiedzi JSON z EShop.Shipping.Presentation.
   - Klient definiuje własne, wewnętrzne rekordy DTO obejmujące wyłącznie pola niezbędne dla domeny Checkout.
   - Wartości słownikowe statusu przesyłki są mapowane z bezpieczną gałęzią domyślną na wypadek rozszerzenia wyliczenia ShipmentStatus przez Shipping. Nieznany status nie może powodować oznaczenia zamówienia jako wysłane lub dostarczone.

