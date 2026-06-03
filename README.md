# Order Service MVP

Backend service built with .NET, EF Core, and PostgreSQL for an internship assignment.

## Features

- Create order (multiple items)
- Get order by ID
- Get orders by user (pagination)
- Update order status

## Key concepts implemented

- Idempotent order creation (prevents duplicates via Idempotency-Key)
- Transaction-safe order creation
- In-memory caching for GET /orders/{id}
- Pagination for user orders
- Status validation (Created → Shipped → Delivered / Cancelled)
- Global exception handling middleware
- Database indexes for performance

## Architecture

- API layer (Controllers)
- Application layer (Business logic)
- Domain layer (Entities + rules)
- Infrastructure layer (EF Core + repositories)

## Tech stack

- .NET 9
- ASP.NET Core Web API
- Entity Framework Core
- PostgreSQL
- MemoryCache

## Running

1. Set connection string in appsettings.json
2. Run migrations:
   dotnet ef database update
3. Start API:
   dotnet run --project OrderService.Api
