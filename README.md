# MinimalApi FastEndpoints

RESTful API built with .NET 8 and FastEndpoints, following Clean Architecture and Domain-Driven Design (DDD).

---

## Technologies

| Technology | Version | Purpose |
|------------|---------|----------|
| .NET | 8.0 | Runtime and SDK |
| FastEndpoints | 7.2.0 | Minimal API endpoint framework |
| Entity Framework Core | 8.0.10 | ORM and migrations |
| PostgreSQL | 16 (Alpine) | Relational database |
| Docker Compose | - | Database container |
| FluentValidation | (via FastEndpoints) | Request validation |
| Swagger/OpenAPI | (via FastEndpoints.Swagger) | Interactive documentation |

---

## Architecture

The project follows **Clean Architecture** with 4 layers and **DDD** and **SOLID** principles:

```
src/
├── MinimalApi.Domain/           # Entities, Value Objects, Repository Interfaces
├── MinimalApi.Application/      # DTOs, Services, Service Interfaces
├── MinimalApi.Infrastructure/  # DbContext, Repositories, UnitOfWork, EF Configurations
└── MinimalApi.Api/             # Endpoints, Validators, Program.cs
```

**Dependency flow:**
```
Api --> Application --> Domain
Api --> Infrastructure --> Application --> Domain
```

### Patterns Used

- **Repository Pattern** - Data access abstraction
- **Unit of Work** - Transaction management
- **Factory Method** - Entities created via static `Create()` methods
- **Value Objects** - `Money` and `Quantity` encapsulate domain rules
- **Aggregate Root** - `Pedido` as aggregate root with `ItemPedido`

---

## Project Structure

```
minimalApi.FastEndpoints/
├── README.md
├── docker-compose.yml
├── minimalApi.FastEndpoint.slnx
├── Plan/                                    # Planning documentation
│   ├── README.md
│   ├── USER-STORIES.md
│   ├── IMPLEMENTATION-PHASES.md
│   ├── ARCHITECTURE.md
│   └── ENDPOINTS.md
└── src/
    ├── MinimalApi.Domain/
    │   ├── Entities/
    │   │   ├── Entity.cs                    # Base class (Id, CreatedAt, UpdatedAt)
    │   │   ├── Produto.cs                   # Product entity with stock management
    │   │   ├── Pedido.cs                   # Order entity (Aggregate Root)
    │   │   └── ItemPedido.cs               # Order item entity
    │   ├── ValueObjects/
    │   │   ├── Money.cs                     # Monetary value object
    │   │   └── Quantity.cs                 # Quantity value object
    │   ├── Exceptions/
    │   │   ├── DomainException.cs
    │   │   ├── InsufficientStockException.cs
    │   │   └── EntityNotFoundException.cs
    │   └── Interfaces/Repositories/
    │       ├── IRepository.cs               # Generic interface
    │       ├── IProdutoRepository.cs
    │       └── IPedidoRepository.cs
    ├── MinimalApi.Application/
    │   ├── DTOs/
    │   │   ├── Produtos/ProdutoDto.cs
    │   │   ├── Pedidos/PedidoDto.cs
    │   │   └── Common/PaginationDto.cs
    │   ├── Interfaces/
    │   │   ├── IUnitOfWork.cs
    │   │   ├── IProdutoService.cs
    │   │   └── IPedidoService.cs
    │   └── Services/
    │       ├── ProdutoService.cs            # Product CRUD
    │       └── PedidoService.cs            # CRUD + stock validation
    ├── MinimalApi.Infrastructure/
    │   ├── Data/
    │   │   ├── AppDbContext.cs
    │   │   ├── Configurations/            # EF Core mappings
    │   │   └── Migrations/                # Generated migrations
    │   ├── Repositories/
    │   │   ├── Repository.cs              # Generic implementation
    │   │   ├── ProdutoRepository.cs
    │   │   └── PedidoRepository.cs
    │   ├── UnitOfWork.cs
    │   └── DependencyInjection.cs          # Service registration
    └── MinimalApi.Api/
        ├── Program.cs                       # Application configuration
        ├── appsettings.json                 # Connection string and configs
        ├── Endpoints/
        │   ├── Produtos/                    # 5 CRUD endpoints
        │   └── Pedidos/                    # 5 CRUD endpoints + pagination
        └── Validators/
            ├── Produtos/                    # Product validators
            └── Pedidos/                     # Order validators
```

---

## Prerequisites

- [.NET 8 SDK](https://dotnet.microsoft.com/download/dotnet/8.0)
- [Docker Desktop](https://www.docker.com/products/docker-desktop/)

---

## How to Run

### 1. Start PostgreSQL database

```bash
docker compose up -d
```

This creates a PostgreSQL 16 container with:
- **Host:** localhost
- **Port:** 5432
- **Database:** MinimalApiDb
- **User:** postgres
- **Password:** postgres123

### 2. Run the application

```bash
dotnet run --project src/MinimalApi.Api
```

Migrations are automatically applied on startup.

### 3. Access Swagger

Open in browser:

```
http://localhost:5048/swagger
```

### 4. Stop services

```bash
docker compose down
```

---

## API Endpoints

Base URL: `http://localhost:5048`

### Products

| Method | Route | Description |
|--------|-------|-------------|
| POST | `/api/produtos` | Create new product |
| GET | `/api/produtos` | List all products |
| GET | `/api/produtos/{id}` | Get product by ID |
| PUT | `/api/produtos/{id}` | Update product |
| DELETE | `/api/produtos/{id}` | Delete product |

### Orders

| Method | Route | Description |
|--------|-------|-------------|
| POST | `/api/pedidos` | Create order (validates stock) |
| GET | `/api/pedidos` | List orders with pagination |
| GET | `/api/pedidos/{id}` | Get order by ID |
| PUT | `/api/pedidos/{id}` | Update order |
| DELETE | `/api/pedidos/{id}` | Delete order (restores stock) |

---

## Usage Examples

### Create a product

```bash
curl -X POST http://localhost:5048/api/produtos \
  -H "Content-Type: application/json" \
  -d '{
    "productName": "Notebook Dell",
    "price": 4500.00,
    "quantity": 10,
    "amount": 4500.00,
    "description": "Notebook Dell Inspiron 15"
  }'
```

**Response (201 Created):**
```json
{
  "id": "3fa85f64-5717-4562-b3fc-2c963f66afa6",
  "productName": "Notebook Dell",
  "price": 4500.00,
  "quantity": 10,
  "amount": 4500.00,
  "description": "Notebook Dell Inspiron 15",
  "createdAt": "2026-01-23T10:00:00Z",
  "updatedAt": null
}
```

### Create an order

```bash
curl -X POST http://localhost:5048/api/pedidos \
  -H "Content-Type: application/json" \
  -d '{
    "orderDate": "2026-01-23",
    "customerName": "John Doe",
    "productId": "3fa85f64-5717-4562-b3fc-2c963f66afa6",
    "productQuantity": 3
  }'
```

**Response (201 Created):**
```json
{
  "id": "7c9e6679-7425-40de-944b-e07fc1f90ae7",
  "orderDate": "2026-01-23T00:00:00",
  "customerName": "John Doe",
  "items": [
    {
      "productId": "3fa85f64-5717-4562-b3fc-2c963f66afa6",
      "productName": "Notebook Dell",
      "quantity": 3,
      "unitPrice": 4500.00,
      "totalAmount": 13500.00
    }
  ],
  "totalAmount": 13500.00,
  "createdAt": "2026-01-23T10:05:00Z"
}
```

### Order with insufficient stock

```bash
curl -X POST http://localhost:5048/api/pedidos \
  -H "Content-Type: application/json" \
  -d '{
    "orderDate": "2026-01-23",
    "customerName": "Jane Doe",
    "productId": "3fa85f64-5717-4562-b3fc-2c963f66afa6",
    "productQuantity": 50
  }'
```

**Response (400 Bad Request):**
```json
{
  "statusCode": 400,
  "message": "Insufficient stock for 'Notebook Dell'. Available: 7, Requested: 50"
}
```

### List orders with pagination

```bash
curl "http://localhost:5048/api/pedidos?Page=1&PageSize=10"
```

**Response (200 OK):**
```json
{
  "data": [
    {
      "orderId": "7c9e6679-7425-40de-944b-e07fc1f90ae7",
      "orderDate": "2026-01-23T00:00:00",
      "customerName": "John Doe",
      "products": [
        {
          "productName": "Notebook Dell",
          "quantity": 3,
          "unitPrice": 4500.00
        }
      ],
      "totalQuantity": 3,
      "totalOrderAmount": 13500.00
    }
  ],
  "currentPage": 1,
  "pageSize": 10,
  "totalRecords": 1,
  "totalPages": 1
}
```

---

## Business Rules

### Product
- `ProductName`, `Price`, `Quantity` and `Amount` are required fields
- `Description` is optional
- Quantity cannot be negative
- Price and Amount must be greater than zero

### Order
- `OrderDate`, `CustomerName`, `ProductId` and `ProductQuantity` are required
- When **creating** order: validates sufficient stock and reduces product quantity
- When **deleting** order: restores stock of associated products

---

## Configuration

### Connection String (appsettings.json)

```json
{
  "ConnectionStrings": {
    "DefaultConnection": "Host=localhost;Port=5432;Database=MinimalApiDb;Username=postgres;Password=postgres123"
  }
}
```

### Docker Compose

The `docker-compose.yml` configures a PostgreSQL 16 Alpine container with persistent volume for data.

### Application Port

The API runs on port **5048** (configured in `Properties/launchSettings.json`).

---

## Migrations

Migrations are automatically applied when starting the application. To generate new migrations manually:

```bash
dotnet ef migrations add MigrationName \
  --project src/MinimalApi.Infrastructure \
  --startup-project src/MinimalApi.Api \
  --output-dir Data/Migrations
```

---

## Troubleshooting

### Build error (file locking)
If build fails with MSB3027/MSB3021 error, terminate running API processes:
```bash
taskkill /F /IM "MinimalApi.Api.exe"
dotnet clean minimalApi.FastEndpoint.slnx
dotnet build minimalApi.FastEndpoint.slnx
```

### PostgreSQL connection error
Check if container is running:
```bash
docker compose ps
```

### Clean build artifacts
```bash
rm -rf src/MinimalApi.Api/bin src/MinimalApi.Api/obj
rm -rf src/MinimalApi.Domain/bin src/MinimalApi.Domain/obj
rm -rf src/MinimalApi.Application/bin src/MinimalApi.Application/obj
rm -rf src/MinimalApi.Infrastructure/bin src/MinimalApi.Infrastructure/obj
dotnet build minimalApi.FastEndpoint.slnx
```
