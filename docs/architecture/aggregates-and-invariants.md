# EShop – Lab 2 – Architektura aplikacji

## Zadanie 1 – Eliminacja Primitive Obsession

### Obiekty Wartości (Value Objects)

| Nazwa | Atrybuty i typy | Reguły samowalidacji | Niemutowalność – przykładowa operacja |
|---|---|---|---|
| Quantity | Value: int | Odrzucenie wartości mniejszych od 1 oraz większych od 99. | Add(Quantity other) – zwraca nowy obiekt Quantity z sumą ilości, zachowując limit 1–99. |
| ShippingAddress | Street: string, PostalCode: string, City: string, Country: string | Odrzucenie wartości null, pustych napisów oraz napisów zawierających wyłącznie białe znaki w każdym z atrybutów. | ChangeStreet(string newStreet) – zwraca nowy obiekt ShippingAddress ze zmienioną ulicą, zachowując pozostałe dane adresowe. |
| Money | Amount: decimal, Currency: string | Odrzucenie kwoty ujemnej, waluty null, pustej lub zawierającej wyłącznie białe znaki oraz kodu waluty o długości innej niż 3 znaki po usunięciu skrajnych spacji. Kwota zaokrąglana do 2 miejsc po przecinku, kod waluty zamieniany na wielkie litery. | Add(Money other) – zwraca nowy obiekt Money z sumą kwot. Dodawanie kwot w różnych walutach jest niedozwolone. |
| CardNumber | Value: string | Odrzucenie wartości null, pustych napisów, niedozwolonych znaków oraz numerów zawierających mniej niż 13 lub więcej niż 19 cyfr po usunięciu spacji i myślników. Numer musi przejść walidację algorytmem Luhna. | Replace(string newNumber) – zwraca nowy, zwalidowany obiekt CardNumber, nie zmieniając pierwotnego numeru. |

### Silnie typowane identyfikatory (Strongly Typed IDs)

| Encja | Silnie typowany identyfikator | Typ wewnętrzny |
|---|---|---|
| Customer (Klient) | CustomerId | Guid |
| Product (Produkt) | ProductId | Guid |
| Cart (Koszyk) | CartId | Guid |
| Order (Zamówienie) | OrderId | Guid |
| Payment (Płatność) | PaymentId | Guid |
| StockItem (Stan magazynowy) | StockItemId | Guid |
| Shipment (Przesyłka) | ShipmentId | Guid |
| Invoice (Faktura) | InvoiceId | Guid |