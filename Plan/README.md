# Implementation Plan - MinimalApi FastEndpoints

## Overview

REST API in .NET 8 using the FastEndpoints framework, with PostgreSQL database in Docker container, following DDD, SOLID and Clean Architecture principles.

## Documentation Index

| Document | Description |
|-----------|-----------|
| [USER-STORIES.md](USER-STORIES.md) | Detailed user stories by context |
| [IMPLEMENTATION-PHASES.md](IMPLEMENTATION-PHASES.md) | Implementation phases and tasks |
| [ARCHITECTURE.md](ARCHITECTURE.md) | Architecture and project structure |
| [ENDPOINTS.md](ENDPOINTS.md) | API endpoints documentation |

## Domain Contexts

### 1. Product Management
Complete product management with stock control.

### 2. Order Management
Order management with stock validation and pagination.

## Technology Stack

- **.NET 8** - Base framework
- **FastEndpoints** - Endpoint framework
- **Entity Framework Core** - ORM
- **PostgreSQL** - Database
- **Docker** - Containerization
- **FluentValidation** - Validations
- **Swagger** - API documentation

## How to Run

```bash
# Start database
docker-compose up postgres -d

# Run API
dotnet run --project src/MinimalApi.Api

# Access Swagger
http://localhost:5000/swagger
```

## Project Structure

```
minimalApi.FastEndpoints/
├── Plan/                            # Project documentation
├── docker-compose.yml               # Docker configuration
├── src/
│   ├── MinimalApi.Domain/           # Entities and business rules
│   ├── MinimalApi.Application/       # Services and DTOs
│   ├── MinimalApi.Infrastructure/   # Persistence and repositories
│   └── MinimalApi.Api/               # Endpoints and configurations
```
