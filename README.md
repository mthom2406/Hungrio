![CI](https://github.com/mthom2406/Hungrio/actions/workflows/ci.yml/badge.svg)

# Hungrio

A food-delivery backend inspired by platforms like Just Eat and Uber Eats, built with **ASP.NET Core (.NET 10)**, **Entity Framework Core** and **PostgreSQL**.

Hungrio models the core of a delivery platform: restaurants, their menus, and orders that move through a real-world lifecycle, from being placed to being delivered, with the business rules enforced in the domain model.

> **Status:** in active development. Restaurants, menus and the full order lifecycle are complete and tested. Authentication, real-time updates and courier dispatch are next (see [Roadmap](#roadmap)).

---

## Features

- **Restaurants**: full CRUD with validation
- **Menus**: menu items belong to a restaurant, with prices stored as exact decimals
- **Orders**:
  - Customers send only menu item IDs and quantities; **prices are always looked up on the server**, never trusted from the client
  - Each order line **snapshots the item's name and price** at the time of ordering, so later menu changes never alter past orders
  - Totals are calculated by the order itself
- **Order lifecycle (state machine)**: invalid transitions are rejected with **409 Conflict**
- **Consistent error responses** using the standard ProblemDetails format (400 validation errors, 404, 409)
- **Unit tests** for the order rules with xUnit

---

## Order lifecycle

```mermaid
stateDiagram-v2
    [*] --> Placed
    Placed --> Accepted
    Accepted --> Preparing
    Preparing --> ReadyForPickup
    ReadyForPickup --> PickedUp
    PickedUp --> Delivered
    Placed --> Cancelled
    Accepted --> Cancelled
    Delivered --> [*]
    Cancelled --> [*]
```

Attempting any other move (for example, delivering an order that was never accepted, or cancelling once preparation has started) returns **409 Conflict** with an explanation.

---

## Tech stack

| Area | Technology |
|---|---|
| Language / framework | C#, ASP.NET Core minimal APIs (.NET 10) |
| Data access | Entity Framework Core 10, code-first migrations |
| Database | PostgreSQL 17 (Docker) |
| Testing | xUnit |
| API docs | OpenAPI |

---

## Architecture

Hungrio is a **modular monolith**: one deployable application, organised by feature rather than by technical layer. Each module owns its endpoints, service, DTOs and validation.

```
FoodDelivery.Api/
├── Program.cs              # Startup and service registration only
├── AppDbContext.cs         # EF Core database context
├── DevDataSeeder.cs        # Demo data, development environment only
├── Migrations/
├── Restaurants/            # Restaurant module
├── Menus/                  # Menu module
└── Orders/                 # Order module, including the state machine
tests/
└── FoodDelivery.Api.Tests/ # Unit tests
```

### Key design decisions

- **Modular monolith over microservices.** Placing an order touches restaurants, menus and orders. In one application that is a single database transaction; across services it would become a distributed one. Clear module boundaries mean a module (dispatch is the likely first candidate) could be extracted later if it needed to scale independently.
- **Rich domain model for orders.** `Order` exposes no public setters. State changes happen only through methods such as `Accept()` and `MarkDelivered()`, which enforce the rules, so an invalid order state cannot be created from anywhere in the codebase.
- **Server-side pricing and price snapshots.** The client never sends prices or totals.
- **Avoiding N+1 queries.** All menu items for an order are loaded in a single query.
- **Order history is protected.** A restaurant with orders cannot be deleted (the API returns 409); menu items are removed with their restaurant.
- **Demo data only in development.** Seed data is added at startup in the Development environment only, so production starts clean.

---

## Running locally

### Prerequisites

- [.NET 10 SDK](https://dotnet.microsoft.com/download)
- [Docker](https://www.docker.com/) (Docker Desktop or OrbStack)
- The EF Core CLI: `dotnet tool install --global dotnet-ef`

### 1. Start PostgreSQL

```bash
docker run --name hungrio-db \
  -e POSTGRES_USER=hungrio \
  -e POSTGRES_PASSWORD=hungrio_dev \
  -e POSTGRES_DB=hungrio \
  -p 5432:5432 \
  -v hungrio-pgdata:/var/lib/postgresql/data \
  -d postgres:17
```

These credentials match the development connection string in `appsettings.Development.json`. They are for local development only.

### 2. Create the database schema

```bash
dotnet ef database update
```

### 3. Run the API

```bash
dotnet run
```

The API starts on `http://localhost:5286`. In development, demo restaurants and menu items are seeded automatically.

### 4. Try it

`FoodDelivery.Api.http` contains ready-made requests for every endpoint, including a complete order journey from Placed to Delivered. Open it in Rider or Visual Studio and run the requests in order.

### Run the tests

```bash
dotnet test Hungrio.slnx
```

---

## API overview

### Restaurants

| Method | Endpoint | Description |
|---|---|---|
| `GET` | `/restaurants` | List restaurants |
| `GET` | `/restaurants/{id}` | Get a restaurant |
| `POST` | `/restaurants` | Create a restaurant |
| `PUT` | `/restaurants/{id}` | Update a restaurant |
| `DELETE` | `/restaurants/{id}` | Delete a restaurant (409 if it has orders) |

### Menus

| Method | Endpoint | Description |
|---|---|---|
| `GET` | `/restaurants/{restaurantId}/menu-items` | A restaurant's menu |
| `POST` | `/restaurants/{restaurantId}/menu-items` | Add a menu item |

### Orders

| Method | Endpoint | Description |
|---|---|---|
| `POST` | `/orders` | Place an order |
| `GET` | `/orders/{id}` | Get an order and its items |
| `POST` | `/orders/{id}/accept` | Restaurant accepts the order |
| `POST` | `/orders/{id}/start-preparing` | Preparation begins |
| `POST` | `/orders/{id}/ready` | Ready for pickup |
| `POST` | `/orders/{id}/picked-up` | Courier has collected it |
| `POST` | `/orders/{id}/delivered` | Delivered to the customer |
| `POST` | `/orders/{id}/cancel` | Cancel (only before preparation starts) |

**Example: placing an order**

```http
POST /orders
Content-Type: application/json

{
  "restaurantId": "11111111-1111-1111-1111-111111111111",
  "items": [
    { "menuItemId": "aaaaaaaa-aaaa-aaaa-aaaa-aaaaaaaaaaa1", "quantity": 2 }
  ]
}
```

The response includes the calculated total and the price snapshot for each line.

---

## Roadmap

- [ ] Authentication with JWTs and roles (Customer, Restaurant, Courier), so each user can only act on their own data
- [ ] Real-time order updates with SignalR
- [ ] Courier dispatch using location queries (PostGIS)
- [ ] Integration tests against a real database (Testcontainers)
- [ ] CI with GitHub Actions and deployment
- [ ] Frontend apps for customers, restaurants and couriers

---

## Author

Built by **Matty Thompson** as a portfolio project.
