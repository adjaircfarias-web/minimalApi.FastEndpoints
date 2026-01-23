# Plano de Implementacao - MinimalApi FastEndpoints

## Visao Geral

API REST em .NET 8 utilizando o framework FastEndpoints, com banco de dados PostgreSQL em container Docker, seguindo princípios DDD, SOLID e Clean Architecture.

## Indice da Documentacao

| Documento | Descricao |
|-----------|-----------|
| [USER-STORIES.md](USER-STORIES.md) | User Stories detalhadas por contexto |
| [FASES-IMPLEMENTACAO.md](FASES-IMPLEMENTACAO.md) | Fases e tarefas de implementacao |
| [ARQUITETURA.md](ARQUITETURA.md) | Arquitetura e estrutura do projeto |
| [ENDPOINTS.md](ENDPOINTS.md) | Documentacao dos endpoints da API |

## Contextos de Dominio

### 1. Cadastro de Produtos
Gerenciamento completo de produtos com controle de estoque.

### 2. Cadastro de Pedidos
Gerenciamento de pedidos com validacao de estoque e paginacao.

## Stack Tecnologica

- **.NET 8** - Framework base
- **FastEndpoints** - Framework de endpoints
- **Entity Framework Core** - ORM
- **PostgreSQL** - Banco de dados
- **Docker** - Containerizacao
- **FluentValidation** - Validacoes
- **Swagger** - Documentacao da API

## Como Executar

```bash
# Subir banco de dados
docker-compose up postgres -d

# Executar API
dotnet run --project src/MinimalApi.Api

# Acessar Swagger
http://localhost:5000/swagger
```

## Estrutura do Projeto

```
minimalApi.FastEndpoints/
├── Plan/                            # Documentacao do projeto
├── docker-compose.yml               # Configuracao Docker
├── src/
│   ├── MinimalApi.Domain/           # Entidades e regras de negocio
│   ├── MinimalApi.Application/      # Servicos e DTOs
│   ├── MinimalApi.Infrastructure/   # Persistencia e repositorios
│   └── MinimalApi.Api/              # Endpoints e configuracoes
```
