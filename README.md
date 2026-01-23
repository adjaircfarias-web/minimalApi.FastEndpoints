# MinimalApi FastEndpoints

API RESTful construida com .NET 8 e FastEndpoints, seguindo Clean Architecture e Domain-Driven Design (DDD).

---

## Tecnologias

| Tecnologia | Versao | Finalidade |
|------------|--------|------------|
| .NET | 8.0 | Runtime e SDK |
| FastEndpoints | 7.2.0 | Framework de endpoints minimal API |
| Entity Framework Core | 8.0.10 | ORM e migrations |
| PostgreSQL | 16 (Alpine) | Banco de dados relacional |
| Docker Compose | - | Container do banco de dados |
| FluentValidation | (via FastEndpoints) | Validacao de requests |
| Swagger/OpenAPI | (via FastEndpoints.Swagger) | Documentacao interativa |

---

## Arquitetura

O projeto segue **Clean Architecture** com 4 camadas e principios **DDD** e **SOLID**:

```
src/
├── MinimalApi.Domain/           # Entidades, Value Objects, Interfaces de Repositorio
├── MinimalApi.Application/      # DTOs, Services, Interfaces de Servico
├── MinimalApi.Infrastructure/   # DbContext, Repositories, UnitOfWork, EF Configurations
└── MinimalApi.Api/              # Endpoints, Validators, Program.cs
```

**Fluxo de dependencias:**
```
Api --> Application --> Domain
Api --> Infrastructure --> Application --> Domain
```

### Patterns utilizados

- **Repository Pattern** - Abstracao de acesso a dados
- **Unit of Work** - Gerenciamento transacional
- **Factory Method** - Entidades criadas via metodos estaticos `Criar()`
- **Value Objects** - `Dinheiro` e `Quantidade` encapsulam regras de dominio
- **Aggregate Root** - `Pedido` como raiz de agregado com `ItemPedido`

---

## Estrutura do Projeto

```
minimalApi.FastEndpoints/
├── README.md
├── docker-compose.yml
├── minimalApi.FastEndpoint.slnx
├── Plan/                                    # Documentacao do planejamento
│   ├── README.md
│   ├── USER-STORIES.md
│   ├── FASES-IMPLEMENTACAO.md
│   ├── ARQUITETURA.md
│   └── ENDPOINTS.md
└── src/
    ├── MinimalApi.Domain/
    │   ├── Entities/
    │   │   ├── Entity.cs                    # Classe base (Id, CriadoEm, AtualizadoEm)
    │   │   ├── Produto.cs                   # Entidade Produto com gestao de estoque
    │   │   ├── Pedido.cs                    # Entidade Pedido (Aggregate Root)
    │   │   └── ItemPedido.cs                # Entidade Item do Pedido
    │   ├── ValueObjects/
    │   │   ├── Dinheiro.cs                  # Value Object monetario
    │   │   └── Quantidade.cs                # Value Object de quantidade
    │   ├── Exceptions/
    │   │   ├── DomainException.cs
    │   │   ├── EstoqueInsuficienteException.cs
    │   │   └── EntidadeNaoEncontradaException.cs
    │   └── Interfaces/Repositories/
    │       ├── IRepository.cs               # Interface generica
    │       ├── IProdutoRepository.cs
    │       └── IPedidoRepository.cs
    ├── MinimalApi.Application/
    │   ├── DTOs/
    │   │   ├── Produtos/ProdutoDto.cs
    │   │   ├── Pedidos/PedidoDto.cs
    │   │   └── Common/PaginacaoDto.cs
    │   ├── Interfaces/
    │   │   ├── IUnitOfWork.cs
    │   │   ├── IProdutoService.cs
    │   │   └── IPedidoService.cs
    │   └── Services/
    │       ├── ProdutoService.cs            # CRUD de produtos
    │       └── PedidoService.cs             # CRUD + validacao de estoque
    ├── MinimalApi.Infrastructure/
    │   ├── Data/
    │   │   ├── AppDbContext.cs
    │   │   ├── Configurations/              # Mapeamentos EF Core
    │   │   └── Migrations/                  # Migrations geradas
    │   ├── Repositories/
    │   │   ├── Repository.cs                # Implementacao generica
    │   │   ├── ProdutoRepository.cs
    │   │   └── PedidoRepository.cs
    │   ├── UnitOfWork.cs
    │   └── DependencyInjection.cs           # Registro de servicos
    └── MinimalApi.Api/
        ├── Program.cs                       # Configuracao da aplicacao
        ├── appsettings.json                 # Connection string e configs
        ├── Endpoints/
        │   ├── Produtos/                    # 5 endpoints CRUD
        │   └── Pedidos/                     # 5 endpoints CRUD + paginacao
        └── Validators/
            ├── Produtos/                    # Validadores de produto
            └── Pedidos/                     # Validadores de pedido
```

---

## Pre-requisitos

- [.NET 8 SDK](https://dotnet.microsoft.com/download/dotnet/8.0)
- [Docker Desktop](https://www.docker.com/products/docker-desktop/)

---

## Como Executar

### 1. Subir o banco de dados PostgreSQL

```bash
docker compose up -d
```

Isso cria um container PostgreSQL 16 com:
- **Host:** localhost
- **Porta:** 5432
- **Database:** MinimalApiDb
- **Usuario:** postgres
- **Senha:** postgres123

### 2. Executar a aplicacao

```bash
dotnet run --project src/MinimalApi.Api
```

As migrations sao aplicadas automaticamente na inicializacao.

### 3. Acessar o Swagger

Abra no navegador:

```
http://localhost:5048/swagger
```

### 4. Parar os servicos

```bash
docker compose down
```

---

## Endpoints da API

Base URL: `http://localhost:5048`

### Produtos

| Metodo | Rota | Descricao |
|--------|------|-----------|
| POST | `/api/produtos` | Criar novo produto |
| GET | `/api/produtos` | Listar todos os produtos |
| GET | `/api/produtos/{id}` | Obter produto por ID |
| PUT | `/api/produtos/{id}` | Atualizar produto |
| DELETE | `/api/produtos/{id}` | Deletar produto |

### Pedidos

| Metodo | Rota | Descricao |
|--------|------|-----------|
| POST | `/api/pedidos` | Criar pedido (valida estoque) |
| GET | `/api/pedidos` | Listar pedidos com paginacao |
| GET | `/api/pedidos/{id}` | Obter pedido por ID |
| PUT | `/api/pedidos/{id}` | Atualizar pedido |
| DELETE | `/api/pedidos/{id}` | Deletar pedido (restaura estoque) |

---

## Exemplos de Uso

### Criar um produto

```bash
curl -X POST http://localhost:5048/api/produtos \
  -H "Content-Type: application/json" \
  -d '{
    "nomeProduto": "Notebook Dell",
    "preco": 4500.00,
    "quantidade": 10,
    "valor": 4500.00,
    "descricao": "Notebook Dell Inspiron 15"
  }'
```

**Resposta (201 Created):**
```json
{
  "id": "3fa85f64-5717-4562-b3fc-2c963f66afa6",
  "nomeProduto": "Notebook Dell",
  "preco": 4500.00,
  "quantidade": 10,
  "valor": 4500.00,
  "descricao": "Notebook Dell Inspiron 15",
  "criadoEm": "2026-01-23T10:00:00Z",
  "atualizadoEm": null
}
```

### Criar um pedido

```bash
curl -X POST http://localhost:5048/api/pedidos \
  -H "Content-Type: application/json" \
  -d '{
    "dataPedido": "2026-01-23",
    "nomeCliente": "Joao Silva",
    "produtoId": "3fa85f64-5717-4562-b3fc-2c963f66afa6",
    "quantidadeProduto": 3
  }'
```

**Resposta (201 Created):**
```json
{
  "id": "7c9e6679-7425-40de-944b-e07fc1f90ae7",
  "dataPedido": "2026-01-23T00:00:00",
  "nomeCliente": "Joao Silva",
  "itens": [
    {
      "produtoId": "3fa85f64-5717-4562-b3fc-2c963f66afa6",
      "nomeProduto": "Notebook Dell",
      "quantidade": 3,
      "precoUnitario": 4500.00,
      "valorTotal": 13500.00
    }
  ],
  "valorTotal": 13500.00,
  "criadoEm": "2026-01-23T10:05:00Z"
}
```

### Pedido com estoque insuficiente

```bash
curl -X POST http://localhost:5048/api/pedidos \
  -H "Content-Type: application/json" \
  -d '{
    "dataPedido": "2026-01-23",
    "nomeCliente": "Maria Santos",
    "produtoId": "3fa85f64-5717-4562-b3fc-2c963f66afa6",
    "quantidadeProduto": 50
  }'
```

**Resposta (400 Bad Request):**
```json
{
  "statusCode": 400,
  "message": "Estoque insuficiente para 'Notebook Dell'. Disponivel: 7, Solicitado: 50"
}
```

### Listar pedidos com paginacao

```bash
curl "http://localhost:5048/api/pedidos?Pagina=1&TamanhoPagina=10"
```

**Resposta (200 OK):**
```json
{
  "dados": [
    {
      "idPedido": "7c9e6679-7425-40de-944b-e07fc1f90ae7",
      "dataPedido": "2026-01-23T00:00:00",
      "nomeCliente": "Joao Silva",
      "produtos": [
        {
          "nomeProduto": "Notebook Dell",
          "quantidade": 3,
          "valorUnitario": 4500.00
        }
      ],
      "quantidadeTotal": 3,
      "valorTotalPedido": 13500.00
    }
  ],
  "paginaAtual": 1,
  "tamanhoPagina": 10,
  "totalRegistros": 1,
  "totalPaginas": 1
}
```

---

## Regras de Negocio

### Produto
- `NomeProduto`, `Preco`, `Quantidade` e `Valor` sao campos obrigatorios
- `Descricao` e opcional
- Quantidade nao pode ser negativa
- Preco e Valor devem ser maiores que zero

### Pedido
- `DataPedido`, `NomeCliente`, `ProdutoId` e `QuantidadeProduto` sao obrigatorios
- Ao **criar** pedido: valida se existe estoque suficiente e reduz a quantidade do produto
- Ao **deletar** pedido: restaura o estoque dos produtos associados

---

## Configuracao

### Connection String (appsettings.json)

```json
{
  "ConnectionStrings": {
    "DefaultConnection": "Host=localhost;Port=5432;Database=MinimalApiDb;Username=postgres;Password=postgres123"
  }
}
```

### Docker Compose

O `docker-compose.yml` configura um container PostgreSQL 16 Alpine com volume persistente para os dados.

### Porta da Aplicacao

A API roda na porta **5048** (configurada em `Properties/launchSettings.json`).

---

## Migrations

As migrations sao aplicadas automaticamente ao iniciar a aplicacao. Para gerar novas migrations manualmente:

```bash
dotnet ef migrations add NomeDaMigration \
  --project src/MinimalApi.Infrastructure \
  --startup-project src/MinimalApi.Api \
  --output-dir Data/Migrations
```

---

## Troubleshooting

### Erro de build (file locking)
Se o build falhar com erro MSB3027/MSB3021, encerre processos da API em execucao:
```bash
taskkill /F /IM "MinimalApi.Api.exe"
dotnet clean minimalApi.FastEndpoint.slnx
dotnet build minimalApi.FastEndpoint.slnx
```

### Erro de conexao com PostgreSQL
Verifique se o container esta rodando:
```bash
docker compose ps
```

### Limpar artefatos de build
```bash
rm -rf src/MinimalApi.Api/bin src/MinimalApi.Api/obj
rm -rf src/MinimalApi.Domain/bin src/MinimalApi.Domain/obj
rm -rf src/MinimalApi.Application/bin src/MinimalApi.Application/obj
rm -rf src/MinimalApi.Infrastructure/bin src/MinimalApi.Infrastructure/obj
dotnet build minimalApi.FastEndpoint.slnx
```
