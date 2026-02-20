# Implementation Phases

## Overview

| Phase | Description | Dependency | Related US |
|-------|-------------|-------------|-----------------|
| 1 | Base Structure | - | - |
| 2 | Domain Layer | Phase 1 | All |
| 3 | Application Layer | Phase 2 | All |
| 4 | Infrastructure Layer | Phases 2 and 3 | All |
| 5 | API Layer | Phases 3 and 4 | All |
| 6 | Docker and Database | Phase 5 | - |

---

## Phase 1: Base Structure

### Objective
Create project structure, configure dependencies and references.

### Tasks

#### 1.1 Create Projects
```bash
dotnet new classlib -n MinimalApi.Domain -o src/MinimalApi.Domain
dotnet new classlib -n MinimalApi.Application -o src/MinimalApi.Application
dotnet new classlib -n MinimalApi.Infrastructure -o src/MinimalApi.Infrastructure
dotnet new web -n MinimalApi.Api -o src/MinimalApi.Api
```

#### 1.2 Add to Solution
```bash
dotnet sln minimalApi.FastEndpoint.slnx add src/MinimalApi.Domain/MinimalApi.Domain.csproj
dotnet sln minimalApi.FastEndpoint.slnx add src/MinimalApi.Application/MinimalApi.Application.csproj
dotnet sln minimalApi.FastEndpoint.slnx add src/MinimalApi.Infrastructure/MinimalApi.Infrastructure.csproj
dotnet sln minimalApi.FastEndpoint.slnx add src/MinimalApi.Api/MinimalApi.Api.csproj
```

#### 1.3 Configure Project References
```
MinimalApi.Application --> MinimalApi.Domain
MinimalApi.Infrastructure --> MinimalApi.Domain
MinimalApi.Infrastructure --> MinimalApi.Application
MinimalApi.Api --> MinimalApi.Application
MinimalApi.Api --> MinimalApi.Infrastructure
```

```bash
dotnet add src/MinimalApi.Application reference src/MinimalApi.Domain
dotnet add src/MinimalApi.Infrastructure reference src/MinimalApi.Domain
dotnet add src/MinimalApi.Infrastructure reference src/MinimalApi.Application
dotnet add src/MinimalApi.Api reference src/MinimalApi.Application
dotnet add src/MinimalApi.Api reference src/MinimalApi.Infrastructure
```

#### 1.4 Install NuGet Packages

| Project | Package | Version |
|---------|--------|--------|
| Infrastructure | Microsoft.EntityFrameworkCore | 8.0.11 |
| Infrastructure | Npgsql.EntityFrameworkCore.PostgreSQL | 8.0.10 |
| Infrastructure | Microsoft.EntityFrameworkCore.Design | 8.0.11 |
| Api | FastEndpoints | 7.2.0 |
| Api | FastEndpoints.Swagger | 7.2.0 |

#### 1.5 Remove Default Files
- Remove `Class1.cs` from Domain, Application and Infrastructure

### Deliverable
- [ ] Solution compiling without errors
- [ ] All projects referenced correctly

---

## Phase 2: Domain Layer

### Objective
Implement domain entities, value objects, exceptions and repository interfaces.

### Tasks

#### 2.1 Base Entity Class
**File:** `src/MinimalApi.Domain/Entities/Entity.cs`

Properties:
- `Id` (Guid) - Auto-generated
- `CreatedAt` (DateTime) - Creation date
- `UpdatedAt` (DateTime?) - Update date

Features:
- Override of Equals/GetHashCode based on Id
- == and != operators

#### 2.2 Value Objects
**Files:**
- `src/MinimalApi.Domain/ValueObjects/Money.cs`
- `src/MinimalApi.Domain/ValueObjects/Quantity.cs`

**Money:**
- Validation: value cannot be negative
- Rounding to 2 decimal places
- Operators: +, * (by quantity)
- Implicit conversion to decimal

**Quantity:**
- Validation: value cannot be negative
- Methods: `HasEnoughStock(int)`, `Subtract(int)`, `Add(int)`
- Implicit conversion to int

#### 2.3 Exceptions
**Files:**
- `src/MinimalApi.Domain/Exceptions/DomainException.cs`
- `src/MinimalApi.Domain/Exceptions/InsufficientStockException.cs`
- `src/MinimalApi.Domain/Exceptions/EntityNotFoundException.cs`

#### 2.4 Product Entity
**File:** `src/MinimalApi.Domain/Entities/Produto.cs`

| Property | Type | Required |
|-------------|------|-------------|
| ProductName | string | Yes |
| Price | Money | Yes |
| Stock | Quantity | Yes |
| Amount | Money | Yes |
| Description | string? | No |

Methods:
- `static Create(...)` - Factory method
- `Update(...)` - Update fields
- `ReduceStock(int)` - Reduce quantity (validates stock)
- `IncreaseStock(int)` - Increase quantity

#### 2.5 Order Entity
**File:** `src/MinimalApi.Domain/Entities/Pedido.cs`

| Property | Type | Required |
|-------------|------|-------------|
| OrderDate | DateTime | Yes |
| CustomerName | string | Yes |
| Items | IReadOnlyCollection<ItemPedido> | - |
| TotalAmount | Money | Calculated |

Methods:
- `static Create(...)` - Factory method
- `AddItem(Product, int)` - Add item to order
- `RemoveItem(Guid)` - Remove item by productId
- `Update(...)` - Update basic data

#### 2.6 Order Item Entity
**File:** `src/MinimalApi.Domain/Entities/ItemPedido.cs`

| Property | Type |
|-------------|------|
| PedidoId | Guid |
| ProdutoId | Guid |
| Quantity | int |
| UnitPrice | Money |
| TotalAmount | Money (calculated) |

#### 2.7 Repository Interfaces
**Files:**
- `src/MinimalApi.Domain/Interfaces/Repositories/IRepository.cs`
- `src/MinimalApi.Domain/Interfaces/Repositories/IProdutoRepository.cs`
- `src/MinimalApi.Domain/Interfaces/Repositories/IPedidoRepository.cs`

**IRepository<T>** (generic):
- `GetByIdAsync(Guid)`
- `GetAllAsync()`
- `SearchAsync(Expression<Func<T, bool>>)`
- `AddAsync(T)`
- `Update(T)`
- `Remove(T)`
- `ExistsAsync(Guid)`

**IProdutoRepository** (specific):
- `GetByNameAsync(string)`
- `GetProductsWithStockAsync()`

**IPedidoRepository** (specific):
- `GetWithItemsAsync(Guid)`
- `GetPaginatedAsync(int page, int pageSize)`
- `GetByCustomerAsync(string)`

### Deliverable
- [ ] All entities with factory methods
- [ ] Value Objects with validations
- [ ] Repository interfaces defined
- [ ] Domain project compiling

---

## Phase 3: Application Layer

### Objective
Implement DTOs, service interfaces and application logic.

### Tasks

#### 3.1 Product DTOs
**File:** `src/MinimalApi.Application/DTOs/Produtos/ProdutoDto.cs`

- `ProdutoRequest` - Data for creation
- `AtualizarProdutoRequest` - Data for update
- `ProdutoResponse` - Complete return

#### 3.2 Order DTOs
**File:** `src/MinimalApi.Application/DTOs/Pedidos/PedidoDto.cs`

- `PedidoRequest` - Data for creation (ProductId + Quantity)
- `AtualizarPedidoRequest` - Data for update
- `ItemPedidoRequest` - Individual item
- `PedidoResponse` - Return with items
- `ItemPedidoResponse` - Item in return
- `PedidoListagemResponse` - For paginated listing
- `ProdutoPedidoResponse` - Product in listing

#### 3.3 Common DTOs
**File:** `src/MinimalApi.Application/DTOs/Common/PaginationDto.cs`

- `PaginationRequest` - Page and PageSize (with defaults)
- `PaginationResponse<T>` - Data, pagination metadata

#### 3.4 IUnitOfWork Interface
**File:** `src/MinimalApi.Application/Interfaces/IUnitOfWork.cs`

- `CommitAsync(CancellationToken)` - Save changes

#### 3.5 Service Interfaces
**Files:**
- `src/MinimalApi.Application/Interfaces/IProdutoService.cs`
- `src/MinimalApi.Application/Interfaces/IPedidoService.cs`

#### 3.6 ProdutoService Implementation
**File:** `src/MinimalApi.Application/Services/ProdutoService.cs`

Operations:
- Create product via factory method
- Get by Id
- List all
- Update (validate existence)
- Delete (validate existence)

#### 3.7 PedidoService Implementation
**File:** `src/MinimalApi.Application/Services/PedidoService.cs`

Operations:
- Create order with stock validation
- Get by Id (with items)
- List paginated with specific fields
- Update basic data
- Delete with stock restoration

### Deliverable
- [ ] DTOs defined for all operations
- [ ] Services implemented with business logic
- [ ] Stock validation in PedidoService
- [ ] Pagination implemented
- [ ] Application project compiling

---

## Phase 4: Infrastructure Layer

### Objective
Implement persistence with Entity Framework Core and PostgreSQL.

### Tasks

#### 4.1 AppDbContext
**File:** `src/MinimalApi.Infrastructure/Data/AppDbContext.cs`

DbSets:
- `Produtos`
- `Pedidos`
- `ItensPedido`

Configuration:
- Apply configurations via `ApplyConfigurationsFromAssembly`

#### 4.2 EF Core Configurations

**ProdutoConfiguration:**
- `src/MinimalApi.Infrastructure/Data/Configurations/ProdutoConfiguration.cs`
- Map ProductName with max 200 chars, required
- Map Price via owned type or value converter
- Map Quantity via value converter
- Map Amount via owned type or value converter
- Map Description with max 1000 chars, optional

**PedidoConfiguration:**
- `src/MinimalApi.Infrastructure/Data/Configurations/PedidoConfiguration.cs`
- Map OrderDate required
- Map CustomerName with max 200 chars, required
- Configure 1:N relationship with ItemPedido

**ItemPedidoConfiguration:**
- `src/MinimalApi.Infrastructure/Data/Configurations/ItemPedidoConfiguration.cs`
- FK to Order
- FK to Product
- Map UnitPrice via value converter

#### 4.3 Generic Repository
**File:** `src/MinimalApi.Infrastructure/Repositories/Repository.cs`

Base implementation for:
- Generic CRUD
- Queries with Expression<Func<T, bool>>

#### 4.4 ProdutoRepository
**File:** `src/MinimalApi.Infrastructure/Repositories/ProdutoRepository.cs`

- Inherits from Repository<Produto>
- Implements specific methods

#### 4.5 PedidoRepository
**File:** `src/MinimalApi.Infrastructure/Repositories/PedidoRepository.cs`

- Inherits from Repository<Pedido>
- `GetWithItemsAsync` - Include of Items and Product
- `GetPaginatedAsync` - Skip/Take with total count

#### 4.6 UnitOfWork
**File:** `src/MinimalApi.Infrastructure/UnitOfWork.cs`

- Implements IUnitOfWork
- Encapsulates SaveChangesAsync from DbContext

#### 4.7 DependencyInjection
**File:** `src/MinimalApi.Infrastructure/DependencyInjection.cs`

Extension method to register:
- DbContext with Npgsql
- Repositories (Scoped)
- UnitOfWork (Scoped)
- Services (Scoped)

### Deliverable
- [ ] DbContext configured with mappings
- [ ] Repositories implemented
- [ ] Pagination working in PedidoRepository
- [ ] DI configured
- [ ] Infrastructure project compiling

---

## Phase 5: API Layer (FastEndpoints)

### Objective
Implement endpoints, validators and Swagger configuration.

### Tasks

#### 5.1 Program.cs
**File:** `src/MinimalApi.Api/Program.cs`

Configurations:
- AddFastEndpoints()
- SwaggerDocument (title, version, description)
- AddInfrastructure (extension method)
- UseFastEndpoints (route prefix, serializer)
- UseSwaggerGen (development only)

#### 5.2 Appsettings
**Files:**
- `src/MinimalApi.Api/appsettings.json`
- `src/MinimalApi.Api/appsettings.Development.json`

Connection string for local and Docker PostgreSQL.

#### 5.3 Product Validators

**CriarProdutoValidator:**
- ProductName: NotEmpty, MaxLength(200)
- Price: GreaterThan(0)
- Quantity: GreaterThanOrEqualTo(0)
- Amount: GreaterThan(0)
- Description: MaxLength(1000) when provided

**AtualizarProdutoValidator:**
- Id: NotEmpty
- Same rules as creation

#### 5.4 Order Validators

**CriarPedidoValidator:**
- OrderDate: NotEmpty
- CustomerName: NotEmpty, MaxLength(200)
- ProductId: NotEmpty
- ProductQuantity: GreaterThan(0)

**AtualizarPedidoValidator:**
- Id: NotEmpty
- OrderDate: NotEmpty
- CustomerName: NotEmpty, MaxLength(200)

#### 5.5 Product Endpoints (US-001 to US-005)

| Endpoint | Class | Verb | Route |
|----------|--------|-------|------|
| CriarProdutoEndpoint | Endpoint<ProdutoRequest, ProdutoResponse> | POST | /api/produtos |
| ObterProdutoEndpoint | Endpoint<ObterProdutoReq, ProdutoResponse> | GET | /api/produtos/{id} |
| ListarProdutosEndpoint | EndpointWithoutRequest<IEnumerable<ProdutoResponse>> | GET | /api/produtos |
| AtualizarProdutoEndpoint | Endpoint<AtualizarReq, ProdutoResponse> | PUT | /api/produtos/{id} |
| DeletarProdutoEndpoint | Endpoint<DeletarReq> | DELETE | /api/produtos/{id} |

#### 5.6 Order Endpoints (US-006 to US-010)

| Endpoint | Class | Verb | Route |
|----------|--------|-------|------|
| CriarPedidoEndpoint | Endpoint<PedidoRequest, PedidoResponse> | POST | /api/pedidos |
| ObterPedidoEndpoint | Endpoint<ObterPedidoReq, PedidoResponse> | GET | /api/pedidos/{id} |
| ListarPedidosEndpoint | Endpoint<PaginationReq, PaginationResponse<...>> | GET | /api/pedidos |
| AtualizarPedidoEndpoint | Endpoint<AtualizarReq, PedidoResponse> | PUT | /api/pedidos/{id} |
| DeletarPedidoEndpoint | Endpoint<DeletarReq> | DELETE | /api/pedidos/{id} |

Error handling in Order endpoints:
- `InsufficientStockException` -> 400 Bad Request
- `EntityNotFoundException` -> 404 Not Found

### Deliverable
- [ ] All endpoints working
- [ ] Swagger accessible at /swagger
- [ ] Validations returning clear errors
- [ ] Domain exception handling in endpoints

---

## Phase 6: Docker and Database

### Objective
Containerize PostgreSQL database and configure application.

### Tasks

#### 6.1 docker-compose.yml
**File:** `docker-compose.yml` (project root)

Services:
- **postgres**: PostgreSQL 16 Alpine
  - Port: 5432
  - Database: MinimalApiDb
  - Persistent volume
  - Healthcheck
- **api**: .NET 8 Application
  - Port: 5000 -> 8080
  - Dependency on postgres
  - Connection string via environment

#### 6.2 Dockerfile
**File:** `src/MinimalApi.Api/Dockerfile`

Multi-stage build:
1. `base` - aspnet:8.0 runtime
2. `build` - sdk:8.0 to compile
3. `publish` - publish release
4. `final` - minimal final image

#### 6.3 Migrations
```bash
# Install EF tool (if necessary)
dotnet tool install --global dotnet-ef

# Create initial migration
dotnet ef migrations add InitialCreate -p src/MinimalApi.Infrastructure -s src/MinimalApi.Api

# Apply migration
dotnet ef database update -p src/MinimalApi.Infrastructure -s src/MinimalApi.Api
```

### Deliverable
- [ ] PostgreSQL running in container
- [ ] Migration created and applied
- [ ] API connecting to database
- [ ] docker-compose up working

---

## Final Verification Checklist

### Functional
- [ ] Complete Product CRUD via Swagger
- [ ] Complete Order CRUD via Swagger
- [ ] Stock validation when creating order
- [ ] Stock restoration when deleting order
- [ ] Pagination in order listing
- [ ] Correct field return in paginated listing

### Technical
- [ ] Clean Architecture respected (unidirectional dependencies)
- [ ] SOLID applied (SRP in endpoints, DIP with interfaces)
- [ ] DDD applied (rich entities, value objects, factory methods)
- [ ] Validations with FluentValidation
- [ ] Unit of Work for transactions
- [ ] PostgreSQL in Docker container

### Quality
- [ ] Project compiling without warnings
- [ ] Swagger documenting all endpoints
- [ ] Errors handled with clear messages
- [ ] Connection strings configured correctly
