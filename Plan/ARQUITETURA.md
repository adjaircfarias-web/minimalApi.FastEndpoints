# Arquitetura do Projeto

## Padrao Arquitetural: Clean Architecture

```
┌─────────────────────────────────────────────┐
│                  API Layer                   │
│           (MinimalApi.Api)                   │
│    Endpoints, Validators, Program.cs        │
├─────────────────────────────────────────────┤
│             Infrastructure Layer             │
│        (MinimalApi.Infrastructure)           │
│   DbContext, Repositories, Configurations   │
├─────────────────────────────────────────────┤
│             Application Layer                │
│         (MinimalApi.Application)             │
│          Services, DTOs, Mappings            │
├─────────────────────────────────────────────┤
│               Domain Layer                   │
│           (MinimalApi.Domain)                │
│  Entities, Value Objects, Interfaces         │
└─────────────────────────────────────────────┘
```

## Regra de Dependencia

As dependencias fluem apenas de fora para dentro:

```
Api --> Infrastructure --> Application --> Domain
Api --> Application
```

- **Domain**: Nao depende de ninguem (nucleo)
- **Application**: Depende apenas do Domain
- **Infrastructure**: Depende de Domain e Application
- **Api**: Depende de Application e Infrastructure

---

## Estrutura de Pastas Completa

```
minimalApi.FastEndpoints/
│
├── Plan/                                      # Documentacao
│   ├── README.md
│   ├── USER-STORIES.md
│   ├── FASES-IMPLEMENTACAO.md
│   ├── ARQUITETURA.md
│   └── ENDPOINTS.md
│
├── docker-compose.yml                         # Container PostgreSQL + API
├── minimalApi.FastEndpoint.slnx               # Solution
│
└── src/
    ├── MinimalApi.Domain/                     # CAMADA DE DOMINIO
    │   ├── Entities/
    │   │   ├── Entity.cs                      # Classe base abstrata
    │   │   ├── Produto.cs                     # Entidade Produto
    │   │   ├── Pedido.cs                      # Entidade Pedido
    │   │   └── ItemPedido.cs                  # Entidade ItemPedido
    │   ├── ValueObjects/
    │   │   ├── Dinheiro.cs                    # VO para valores monetarios
    │   │   └── Quantidade.cs                  # VO para quantidades
    │   ├── Exceptions/
    │   │   ├── DomainException.cs             # Excecao base
    │   │   ├── EstoqueInsuficienteException.cs
    │   │   └── EntidadeNaoEncontradaException.cs
    │   ├── Interfaces/
    │   │   └── Repositories/
    │   │       ├── IRepository.cs             # Interface generica
    │   │       ├── IProdutoRepository.cs
    │   │       └── IPedidoRepository.cs
    │   └── MinimalApi.Domain.csproj
    │
    ├── MinimalApi.Application/                # CAMADA DE APLICACAO
    │   ├── DTOs/
    │   │   ├── Produtos/
    │   │   │   └── ProdutoDto.cs              # Request/Response de Produto
    │   │   ├── Pedidos/
    │   │   │   └── PedidoDto.cs               # Request/Response de Pedido
    │   │   └── Common/
    │   │       └── PaginacaoDto.cs            # DTOs de paginacao
    │   ├── Interfaces/
    │   │   ├── IUnitOfWork.cs
    │   │   ├── IProdutoService.cs
    │   │   └── IPedidoService.cs
    │   ├── Services/
    │   │   ├── ProdutoService.cs
    │   │   └── PedidoService.cs
    │   └── MinimalApi.Application.csproj
    │
    ├── MinimalApi.Infrastructure/             # CAMADA DE INFRAESTRUTURA
    │   ├── Data/
    │   │   ├── AppDbContext.cs
    │   │   └── Configurations/
    │   │       ├── ProdutoConfiguration.cs
    │   │       ├── PedidoConfiguration.cs
    │   │       └── ItemPedidoConfiguration.cs
    │   ├── Repositories/
    │   │   ├── Repository.cs                  # Implementacao generica
    │   │   ├── ProdutoRepository.cs
    │   │   └── PedidoRepository.cs
    │   ├── UnitOfWork.cs
    │   ├── DependencyInjection.cs             # Extension method DI
    │   ├── Migrations/                        # Gerado pelo EF
    │   └── MinimalApi.Infrastructure.csproj
    │
    └── MinimalApi.Api/                        # CAMADA DE API
        ├── Endpoints/
        │   ├── Produtos/
        │   │   ├── CriarProdutoEndpoint.cs
        │   │   ├── ObterProdutoEndpoint.cs
        │   │   ├── ListarProdutosEndpoint.cs
        │   │   ├── AtualizarProdutoEndpoint.cs
        │   │   └── DeletarProdutoEndpoint.cs
        │   └── Pedidos/
        │       ├── CriarPedidoEndpoint.cs
        │       ├── ObterPedidoEndpoint.cs
        │       ├── ListarPedidosEndpoint.cs
        │       ├── AtualizarPedidoEndpoint.cs
        │       └── DeletarPedidoEndpoint.cs
        ├── Validators/
        │   ├── Produtos/
        │   │   ├── CriarProdutoValidator.cs
        │   │   └── AtualizarProdutoValidator.cs
        │   └── Pedidos/
        │       ├── CriarPedidoValidator.cs
        │       └── AtualizarPedidoValidator.cs
        ├── Program.cs
        ├── appsettings.json
        ├── appsettings.Development.json
        ├── Dockerfile
        └── MinimalApi.Api.csproj
```

---

## Principios SOLID Aplicados

### S - Single Responsibility Principle
| Componente | Responsabilidade Unica |
|------------|----------------------|
| Cada Endpoint | Tratar uma unica operacao HTTP |
| Cada Validator | Validar um unico tipo de request |
| Cada Service | Orquestrar logica de um dominio |
| Cada Repository | Persistencia de uma entidade |
| Entity | Regras de negocio da entidade |
| Value Object | Validacao e imutabilidade de um valor |

### O - Open/Closed Principle
- Entidades fechadas para modificacao externa (setters privados)
- Extensiveis via novos metodos e factory methods
- Repository generico extensivel via heranca

### L - Liskov Substitution Principle
- Qualquer implementacao de IRepository<T> substitui outra
- Services dependem de interfaces, nao de implementacoes

### I - Interface Segregation Principle
- `IRepository<T>` - operacoes genericas
- `IProdutoRepository` - operacoes especificas de produto
- `IPedidoRepository` - operacoes especificas de pedido
- Clients nao dependem de metodos que nao usam

### D - Dependency Inversion Principle
- Camadas superiores dependem de abstracoes (interfaces)
- Injecao de dependencia via DI container do .NET
- Domain nao conhece infraestrutura

---

## DDD - Domain-Driven Design

### Entidades (Entities)
Objetos com identidade unica (Id) e ciclo de vida:
- `Produto` - Identidade propria, controle de estoque
- `Pedido` - Identidade propria, agregador de itens
- `ItemPedido` - Parte do agregado Pedido

### Value Objects
Objetos imutaveis definidos por seus atributos:
- `Dinheiro` - Encapsula valor monetario com validacoes
- `Quantidade` - Encapsula quantidade com regras de estoque

### Aggregates
- **Produto** - Aggregate root (gerencia proprio estoque)
- **Pedido** - Aggregate root (gerencia seus itens)
  - ItemPedido pertence ao agregado Pedido

### Repository Pattern
- Abstracoes no Domain (interfaces)
- Implementacoes no Infrastructure
- Uma interface por Aggregate Root

### Factory Methods
Entidades criadas via metodos estaticos `Criar(...)`:
- Garante que entidade nasce em estado valido
- Encapsula logica de construcao

---

## Fluxo de Dados

### Criar Pedido (fluxo completo)

```
[Cliente HTTP]
      │
      ▼
[CriarPedidoEndpoint]
      │ Recebe PedidoRequest
      │ Validator valida campos
      ▼
[PedidoService.CriarAsync()]
      │ 1. Busca Produto no repositorio
      │ 2. Valida estoque (regra de dominio)
      │ 3. Cria Pedido via factory method
      │ 4. Adiciona ItemPedido ao Pedido
      │ 5. Reduz estoque do Produto
      ▼
[IPedidoRepository + IProdutoRepository]
      │ Persiste Pedido
      │ Atualiza Produto
      ▼
[IUnitOfWork.CommitAsync()]
      │ SaveChanges no DbContext
      ▼
[AppDbContext -> PostgreSQL]
      │ INSERT pedido + itens
      │ UPDATE produto.quantidade
      ▼
[Response 201 Created]
```

### Listar Pedidos Paginado (fluxo)

```
[Cliente HTTP]
      │ GET /api/pedidos?pagina=1&tamanhoPagina=10
      ▼
[ListarPedidosEndpoint]
      │ Bind de PaginacaoRequest
      ▼
[PedidoService.ListarPaginadoAsync()]
      │
      ▼
[IPedidoRepository.ObterPaginadoAsync()]
      │ Include(Itens).ThenInclude(Produto)
      │ Skip/Take
      │ Count total
      ▼
[PaginacaoResponse<PedidoListagemResponse>]
      │ Mapeia para DTO de listagem
      ▼
[Response 200 OK com metadados de paginacao]
```

---

## Modelo de Dados (PostgreSQL)

### Tabela: Produtos
| Coluna | Tipo | Constraints |
|--------|------|-------------|
| Id | uuid | PK |
| NomeProduto | varchar(200) | NOT NULL |
| Preco | decimal(18,2) | NOT NULL |
| Quantidade | int | NOT NULL, >= 0 |
| Valor | decimal(18,2) | NOT NULL |
| Descricao | varchar(1000) | NULL |
| CriadoEm | timestamp | NOT NULL |
| AtualizadoEm | timestamp | NULL |

### Tabela: Pedidos
| Coluna | Tipo | Constraints |
|--------|------|-------------|
| Id | uuid | PK |
| DataPedido | timestamp | NOT NULL |
| NomeCliente | varchar(200) | NOT NULL |
| CriadoEm | timestamp | NOT NULL |
| AtualizadoEm | timestamp | NULL |

### Tabela: ItensPedido
| Coluna | Tipo | Constraints |
|--------|------|-------------|
| Id | uuid | PK |
| PedidoId | uuid | FK -> Pedidos, NOT NULL |
| ProdutoId | uuid | FK -> Produtos, NOT NULL |
| Quantidade | int | NOT NULL, > 0 |
| PrecoUnitario | decimal(18,2) | NOT NULL |
| CriadoEm | timestamp | NOT NULL |
| AtualizadoEm | timestamp | NULL |

### Relacionamentos
```
Produtos (1) ──── (N) ItensPedido (N) ──── (1) Pedidos
```

---

## Configuracao Docker

### Servicos

| Servico | Imagem | Porta | Funcao |
|---------|--------|-------|--------|
| postgres | postgres:16-alpine | 5432 | Banco de dados |
| api | build local | 5000 | API .NET 8 |

### Variaveis de Ambiente

**PostgreSQL:**
- POSTGRES_USER=postgres
- POSTGRES_PASSWORD=postgres123
- POSTGRES_DB=MinimalApiDb

**API:**
- ASPNETCORE_ENVIRONMENT=Development
- ConnectionStrings__DefaultConnection=Host=postgres;Port=5432;...
