# Zoo Management API

[Русский](README.md) · **English**

## About

A .NET 8 coursework REST API for managing animals and enclosures, recording transfers between enclosures, scheduling feedings, and viewing zoo statistics. The project follows Clean Architecture and Domain-Driven Design.

## Requirements

- .NET 8.0 SDK
- A modern web browser

## Quick Start

1. Clone the repository:

   ```bash
   git clone https://github.com/Kleshny77/dotnet-zoo-management-api.git
   cd dotnet-zoo-management-api
   ```

2. Restore the dependencies:

   ```bash
   dotnet restore
   ```

3. Run the project:

   ```bash
   cd ZooManagement.WebAPI
   dotnet run
   ```

4. Open [Swagger UI](http://localhost:5109/swagger/index.html).

## Project Structure

The project follows Clean Architecture and has four main layers.

- `ZooManagement.Domain`, the core
  - Entities
  - Value objects
  - Repository interfaces
  - Domain events
  - Exceptions
- `ZooManagement.Application`, the application layer
  - Services
  - DTOs
  - Service interfaces
- `ZooManagement.Infrastructure`, the infrastructure layer
  - Repository implementations
  - In-memory storage
  - Event dispatcher
- `ZooManagement.WebAPI`, the presentation layer
  - REST API controllers
  - Swagger configuration
  - Application entry point

## API Endpoints

### Animals

- `POST /api/animals` adds an animal.
- `DELETE /api/animals/{id}` deletes an animal.
- `GET /api/animals` lists animals.
- `GET /api/animals/{id}` retrieves an animal.
- `POST /api/animals/{id}/transfer` transfers an animal between enclosures.

### Enclosures

- `POST /api/enclosures` adds an enclosure.
- `DELETE /api/enclosures/{id}` deletes an enclosure.
- `GET /api/enclosures` lists enclosures.
- `GET /api/enclosures/{id}` retrieves an enclosure.

### Feeding Schedules

- `POST /api/feedingschedules` creates a schedule.
- `GET /api/feedingschedules` lists schedules.
- `GET /api/feedingschedules/{id}` retrieves a schedule by ID.
- `GET /api/feedingschedules/animal/{animalId}` retrieves an animal's schedules.
- `PUT /api/feedingschedules/{id}` updates a schedule.
- `POST /api/feedingschedules/{id}/complete` marks a scheduled feeding complete.
- `DELETE /api/feedingschedules/{id}` deletes a schedule.

### Statistics

- `GET /api/statistics` retrieves zoo statistics.

## Architecture

### Clean Architecture

- Layers have separate responsibilities.
- Dependencies point inward.
- Business logic is isolated.
- Layers depend on interfaces.

### Domain-Driven Design

- Rich domain model
- Value objects encapsulate business rules.
- Domain events record changes.
- Repositories handle data access.

## Data Storage

The current implementation uses an in-memory `ConcurrentDictionary<Guid, T>`. This makes the API quick to test without external dependencies. A database-backed implementation can replace the in-memory store later.

## Testing

You can test all endpoints in [Swagger UI](http://localhost:5109/swagger/index.html).

## Additional Details

- Domain entities encapsulate business rules.
- Value objects validate data.
- Domain exceptions handle errors.
- Operations can run asynchronously.
- The data store is thread-safe.
