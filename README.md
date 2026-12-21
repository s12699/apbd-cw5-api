# Training Center API

ASP.NET Core Web API (controllers) for managing training rooms and their reservations.
APBD Tutorial 5. Data is stored in memory only and is reset on every application start.

## Requirements

- .NET 10 SDK

## Running

```bash
dotnet run --project TrainingCenter.Api
```

The API listens on `http://localhost:5130` (see `Properties/launchSettings.json`).

## Endpoints

### Rooms

| Method | Endpoint | Description |
|---|---|---|
| GET | `/api/rooms` | All rooms, optional filters: `minCapacity`, `hasProjector`, `activeOnly` |
| GET | `/api/rooms/{id}` | Single room |
| GET | `/api/rooms/building/{buildingCode}` | Rooms in a building |
| POST | `/api/rooms` | Create a room |
| PUT | `/api/rooms/{id}` | Full update of a room |
| DELETE | `/api/rooms/{id}` | Delete a room |

### Reservations

| Method | Endpoint | Description |
|---|---|---|
| GET | `/api/reservations` | All reservations, optional filters: `date`, `status`, `roomId` |
| GET | `/api/reservations/{id}` | Single reservation |
| POST | `/api/reservations` | Create a reservation |
| PUT | `/api/reservations/{id}` | Full update of a reservation |
| DELETE | `/api/reservations/{id}` | Delete a reservation |

Reservation status values: `planned`, `confirmed`, `cancelled`.

## Validation and business rules

- `Name`, `BuildingCode`, `OrganizerName` and `Topic` must not be empty.
- `Capacity` must be greater than zero.
- `EndTime` must be later than `StartTime`.
- A reservation cannot be made for a room that does not exist (404) or is inactive (409).
- Reservations for the same room on the same day cannot overlap (409).
  Cancelled reservations do not block the time slot.
- A room that has any reservations cannot be deleted (409).

## Status codes

| Code | When |
|---|---|
| 200 OK | Successful read or update |
| 201 Created | Resource created (with `Location` header) |
| 204 No Content | Resource deleted |
| 400 Bad Request | Invalid input data |
| 404 Not Found | Resource does not exist |
| 409 Conflict | Business rule violated |

## Postman tests

Import `postman/TrainingCenter.postman_collection.json`, set the `baseUrl` collection variable
to the API address, restart the API and run the whole collection (Rooms first, then Reservations).

## Project structure

```
TrainingCenter.Api/
├── Controllers/   RoomsController, ReservationsController
├── Data/          InMemoryData (seed data in static lists)
├── Models/        Room, Reservation, ReservationStatus
└── Program.cs
postman/           Postman collection
```
