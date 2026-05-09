# APBD Ćwiczenia 4 - Rooms and Reservations API

Projekt przedstawia prostą aplikację ASP.NET Core Web API opartą na kontrolerach.

Aplikacja służy do zarządzania salami dydaktycznymi oraz ich rezerwacjami w centrum szkoleniowym.

## Technologie

- C#
- ASP.NET Core Web API
- Kontrolery
- Swagger
- Dane przechowywane w pamięci aplikacji

## Struktura projektu

- `Models` - klasy danych
- `Data` - statyczne listy z przykładowymi danymi
- `Controllers` - kontrolery API

## Modele

### Room

Model sali zawiera:

- `Id`
- `Name`
- `BuildingCode`
- `Floor`
- `Capacity`
- `HasProjector`
- `IsActive`

### Reservation

Model rezerwacji zawiera:

- `Id`
- `RoomId`
- `OrganizerName`
- `Topic`
- `Date`
- `StartTime`
- `EndTime`
- `Status`

## Endpointy sal

- `GET /api/rooms`
- `GET /api/rooms/{id}`
- `GET /api/rooms/building/{buildingCode}`
- `GET /api/rooms?minCapacity=20&hasProjector=true&activeOnly=true`
- `POST /api/rooms`
- `PUT /api/rooms/{id}`
- `DELETE /api/rooms/{id}`

## Endpointy rezerwacji

- `GET /api/reservations`
- `GET /api/reservations/{id}`
- `GET /api/reservations?date=2026-05-10&status=confirmed&roomId=2`
- `POST /api/reservations`
- `PUT /api/reservations/{id}`
- `DELETE /api/reservations/{id}`

## Statusy HTTP

Aplikacja zwraca między innymi:

- `200 OK` - poprawne pobranie lub aktualizacja danych
- `201 Created` - poprawne utworzenie nowego zasobu
- `204 No Content` - poprawne usunięcie zasobu
- `400 Bad Request` - błędne dane wejściowe
- `404 Not Found` - zasób nie istnieje
- `409 Conflict` - konflikt, np. kolizja rezerwacji

## Uruchomienie

Projekt można uruchomić w Riderze przyciskiem Run.

Po uruchomieniu aplikacji otworzy się Swagger pod adresem:

`/swagger`

W Swaggerze można testować endpointy API.