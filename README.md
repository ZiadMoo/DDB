# Distributed Ticket Booking System

ASP.NET Core Web API backend for a distributed ticket booking system using .NET 9, Entity Framework Core 9, Npgsql, and CockroachDB.

## Requirements

- .NET 9 SDK
- CockroachDB 23.1 or a compatible PostgreSQL-wire-protocol database

## Project structure

- `DDB/Controllers` - REST API controllers
- `DDB/DTOs` - API request and response models
- `DDB/Entities` - EF Core entities
- `DDB/Persistence` - `AppDbContext` and Fluent API configurations
- `DDB/Repositories` - Database access abstractions and implementations
- `DDB/Services` - Application workflows and transaction orchestration

## Configuration

Set the `ConnectionStrings:DefaultConnection` value in local configuration. The committed `DDB/appsettings.json` intentionally contains an empty connection string and no credentials.

For local development, use user secrets, environment variables, or an untracked configuration file rather than committing credentials. For example, with an environment variable:

```powershell
$env:ConnectionStrings__DefaultConnection = "Host=localhost;Port=26257;Database=ddb;Username=your-user;Password=your-password;Ssl Mode=Require"
```

The CockroachDB cluster and database schema must be available before using database-backed endpoints. This project does not automatically run migrations at startup.

## Run the application

From the repository root:

```powershell
dotnet restore .\DDB.sln
dotnet build .\DDB.sln
dotnet run --project .\DDB\DDB.csproj
```

The development HTTP profile is configured in `DDB/Properties/launchSettings.json`. The sample request file is `DDB/DDB.http`.

## API endpoints

### Users

- `POST /api/users`
- `GET /api/users/{id}`

Example request:

```json
{
  "name": "Alice Smith",
  "email": "alice@example.com"
}
```

### Events

- `POST /api/events`
- `GET /api/events`
- `GET /api/events/{id}`

Example request:

```json
{
  "name": "Distributed Systems Conference",
  "location": "Main Hall",
  "eventDate": "2026-06-15T18:00:00Z",
  "totalQuantity": 500
}
```

Event creation creates the event and its ticket inventory atomically.

### Reservations

- `POST /api/reservations`
- `GET /api/reservations/{id}`
- `POST /api/reservations/{id}/confirm`
- `POST /api/reservations/{id}/cancel`

Example request:

```json
{
  "userId": "11111111-1111-1111-1111-111111111111",
  "eventId": "22222222-2222-2222-2222-222222222222",
  "quantity": 2,
  "idempotencyKey": "33333333-3333-3333-3333-333333333333"
}
```

Reservation creation, confirmation, and cancellation use serializable database transactions. Serialization failures are retried with a bounded retry policy, and idempotency is enforced by the database constraint and service workflow.

## GitHub setup

This workspace is ready to initialize as a Git repository:

```powershell
git init
git add .
git commit -m "Initial ticket booking backend"
git branch -M main
git remote add origin https://github.com/<account>/<repository>.git
git push -u origin main
```

Replace the repository URL with the team repository URL before pushing. Review `git status` and `git diff --cached` before committing to ensure no local credentials or generated files are included.
