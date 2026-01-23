# Fases de Implementacao

## Visao Geral

| Fase | Descricao | Dependencia | US Relacionadas |
|------|-----------|-------------|-----------------|
| 1 | Estrutura Base | - | - |
| 2 | Camada Domain | Fase 1 | Todas |
| 3 | Camada Application | Fase 2 | Todas |
| 4 | Camada Infrastructure | Fases 2 e 3 | Todas |
| 5 | Camada API | Fases 3 e 4 | Todas |
| 6 | Docker e Banco | Fase 5 | - |

---

## Fase 1: Estrutura Base

### Objetivo
Criar a estrutura de projetos, configurar dependencias e referencias.

### Tarefas

#### 1.1 Criar Projetos
```bash
dotnet new classlib -n MinimalApi.Domain -o src/MinimalApi.Domain
dotnet new classlib -n MinimalApi.Application -o src/MinimalApi.Application
dotnet new classlib -n MinimalApi.Infrastructure -o src/MinimalApi.Infrastructure
dotnet new web -n MinimalApi.Api -o src/MinimalApi.Api
```

#### 1.2 Adicionar a Solucao
```bash
dotnet sln minimalApi.FastEndpoint.slnx add src/MinimalApi.Domain/MinimalApi.Domain.csproj
dotnet sln minimalApi.FastEndpoint.slnx add src/MinimalApi.Application/MinimalApi.Application.csproj
dotnet sln minimalApi.FastEndpoint.slnx add src/MinimalApi.Infrastructure/MinimalApi.Infrastructure.csproj
dotnet sln minimalApi.FastEndpoint.slnx add src/MinimalApi.Api/MinimalApi.Api.csproj
```

#### 1.3 Configurar Referencias entre Projetos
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

#### 1.4 Instalar Pacotes NuGet

| Projeto | Pacote | Versao |
|---------|--------|--------|
| Infrastructure | Microsoft.EntityFrameworkCore | 8.0.11 |
| Infrastructure | Npgsql.EntityFrameworkCore.PostgreSQL | 8.0.10 |
| Infrastructure | Microsoft.EntityFrameworkCore.Design | 8.0.11 |
| Api | FastEndpoints | 7.2.0 |
| Api | FastEndpoints.Swagger | 7.2.0 |

#### 1.5 Remover Arquivos Padrao
- Remover `Class1.cs` de Domain, Application e Infrastructure

### Entregavel
- [ ] Solucao compilando sem erros
- [ ] Todos os projetos referenciados corretamente

---

## Fase 2: Camada Domain

### Objetivo
Implementar entidades, value objects, exceptions e interfaces do dominio.

### Tarefas

#### 2.1 Classe Base Entity
**Arquivo:** `src/MinimalApi.Domain/Entities/Entity.cs`

Propriedades:
- `Id` (Guid) - Gerado automaticamente
- `CriadoEm` (DateTime) - Data de criacao
- `AtualizadoEm` (DateTime?) - Data de atualizacao

Funcionalidades:
- Override de Equals/GetHashCode baseado no Id
- Operadores == e !=

#### 2.2 Value Objects
**Arquivos:**
- `src/MinimalApi.Domain/ValueObjects/Dinheiro.cs`
- `src/MinimalApi.Domain/ValueObjects/Quantidade.cs`

**Dinheiro:**
- Validacao: valor nao pode ser negativo
- Arredondamento para 2 casas decimais
- Operadores: +, * (por quantidade)
- Conversao implicita para decimal

**Quantidade:**
- Validacao: valor nao pode ser negativo
- Metodos: `TemEstoqueSuficiente(int)`, `Subtrair(int)`, `Adicionar(int)`
- Conversao implicita para int

#### 2.3 Exceptions
**Arquivos:**
- `src/MinimalApi.Domain/Exceptions/DomainException.cs`
- `src/MinimalApi.Domain/Exceptions/EstoqueInsuficienteException.cs`
- `src/MinimalApi.Domain/Exceptions/EntidadeNaoEncontradaException.cs`

#### 2.4 Entidade Produto
**Arquivo:** `src/MinimalApi.Domain/Entities/Produto.cs`

| Propriedade | Tipo | Obrigatorio |
|-------------|------|-------------|
| NomeProduto | string | Sim |
| Preco | Dinheiro | Sim |
| Quantidade | Quantidade | Sim |
| Valor | Dinheiro | Sim |
| Descricao | string? | Nao |

Metodos:
- `static Criar(...)` - Factory method
- `Atualizar(...)` - Atualiza campos
- `ReduzirEstoque(int)` - Reduz quantidade (valida estoque)
- `AumentarEstoque(int)` - Aumenta quantidade

#### 2.5 Entidade Pedido
**Arquivo:** `src/MinimalApi.Domain/Entities/Pedido.cs`

| Propriedade | Tipo | Obrigatorio |
|-------------|------|-------------|
| DataPedido | DateTime | Sim |
| NomeCliente | string | Sim |
| Itens | IReadOnlyCollection<ItemPedido> | - |
| ValorTotal | Dinheiro | Calculado |

Metodos:
- `static Criar(...)` - Factory method
- `AdicionarItem(Produto, int)` - Adiciona item ao pedido
- `RemoverItem(Guid)` - Remove item pelo produtoId
- `Atualizar(...)` - Atualiza dados basicos

#### 2.6 Entidade ItemPedido
**Arquivo:** `src/MinimalApi.Domain/Entities/ItemPedido.cs`

| Propriedade | Tipo |
|-------------|------|
| PedidoId | Guid |
| ProdutoId | Guid |
| Quantidade | int |
| PrecoUnitario | Dinheiro |
| ValorTotal | Dinheiro (calculado) |

#### 2.7 Interfaces de Repositorio
**Arquivos:**
- `src/MinimalApi.Domain/Interfaces/Repositories/IRepository.cs`
- `src/MinimalApi.Domain/Interfaces/Repositories/IProdutoRepository.cs`
- `src/MinimalApi.Domain/Interfaces/Repositories/IPedidoRepository.cs`

**IRepository<T>** (generico):
- `ObterPorIdAsync(Guid)`
- `ObterTodosAsync()`
- `BuscarAsync(Expression<Func<T, bool>>)`
- `AdicionarAsync(T)`
- `Atualizar(T)`
- `Remover(T)`
- `ExisteAsync(Guid)`

**IProdutoRepository** (especifico):
- `ObterPorNomeAsync(string)`
- `ObterProdutosComEstoqueAsync()`

**IPedidoRepository** (especifico):
- `ObterComItensAsync(Guid)`
- `ObterPaginadoAsync(int pagina, int tamanhoPagina)`
- `ObterPorClienteAsync(string)`

### Entregavel
- [ ] Todas as entidades com factory methods
- [ ] Value Objects com validacoes
- [ ] Interfaces de repositorio definidas
- [ ] Projeto Domain compilando

---

## Fase 3: Camada Application

### Objetivo
Implementar DTOs, interfaces de servico e logica de aplicacao.

### Tarefas

#### 3.1 DTOs de Produto
**Arquivo:** `src/MinimalApi.Application/DTOs/Produtos/ProdutoDto.cs`

- `ProdutoRequest` - Dados para criacao
- `AtualizarProdutoRequest` - Dados para atualizacao
- `ProdutoResponse` - Retorno completo

#### 3.2 DTOs de Pedido
**Arquivo:** `src/MinimalApi.Application/DTOs/Pedidos/PedidoDto.cs`

- `PedidoRequest` - Dados para criacao (ProdutoId + Quantidade)
- `AtualizarPedidoRequest` - Dados para atualizacao
- `ItemPedidoRequest` - Item individual
- `PedidoResponse` - Retorno com itens
- `ItemPedidoResponse` - Item no retorno
- `PedidoListagemResponse` - Para listagem paginada
- `ProdutoPedidoResponse` - Produto dentro da listagem

#### 3.3 DTOs Comuns
**Arquivo:** `src/MinimalApi.Application/DTOs/Common/PaginacaoDto.cs`

- `PaginacaoRequest` - Pagina e TamanhoPagina (com defaults)
- `PaginacaoResponse<T>` - Dados, metadados de paginacao

#### 3.4 Interface IUnitOfWork
**Arquivo:** `src/MinimalApi.Application/Interfaces/IUnitOfWork.cs`

- `CommitAsync(CancellationToken)` - Salvar mudancas

#### 3.5 Interfaces de Servico
**Arquivos:**
- `src/MinimalApi.Application/Interfaces/IProdutoService.cs`
- `src/MinimalApi.Application/Interfaces/IPedidoService.cs`

#### 3.6 Implementacao ProdutoService
**Arquivo:** `src/MinimalApi.Application/Services/ProdutoService.cs`

Operacoes:
- Criar produto via factory method
- Obter por Id
- Listar todos
- Atualizar (validar existencia)
- Deletar (validar existencia)

#### 3.7 Implementacao PedidoService
**Arquivo:** `src/MinimalApi.Application/Services/PedidoService.cs`

Operacoes:
- Criar pedido com validacao de estoque
- Obter por Id (com itens)
- Listar paginado com campos especificos
- Atualizar dados basicos
- Deletar com restauracao de estoque

### Entregavel
- [ ] DTOs definidos para todas as operacoes
- [ ] Services implementados com logica de negocio
- [ ] Validacao de estoque no PedidoService
- [ ] Paginacao implementada
- [ ] Projeto Application compilando

---

## Fase 4: Camada Infrastructure

### Objetivo
Implementar persistencia com Entity Framework Core e PostgreSQL.

### Tarefas

#### 4.1 AppDbContext
**Arquivo:** `src/MinimalApi.Infrastructure/Data/AppDbContext.cs`

DbSets:
- `Produtos`
- `Pedidos`
- `ItensPedido`

Configuracao:
- Aplicar configuracoes via `ApplyConfigurationsFromAssembly`

#### 4.2 Configuracoes EF Core

**ProdutoConfiguration:**
- `src/MinimalApi.Infrastructure/Data/Configurations/ProdutoConfiguration.cs`
- Mapear NomeProduto com max 200 chars, required
- Mapear Preco via owned type ou value converter
- Mapear Quantidade via value converter
- Mapear Valor via owned type ou value converter
- Mapear Descricao com max 1000 chars, optional

**PedidoConfiguration:**
- `src/MinimalApi.Infrastructure/Data/Configurations/PedidoConfiguration.cs`
- Mapear DataPedido required
- Mapear NomeCliente com max 200 chars, required
- Configurar relacionamento 1:N com ItemPedido

**ItemPedidoConfiguration:**
- `src/MinimalApi.Infrastructure/Data/Configurations/ItemPedidoConfiguration.cs`
- FK para Pedido
- FK para Produto
- Mapear PrecoUnitario via value converter

#### 4.3 Repository Generico
**Arquivo:** `src/MinimalApi.Infrastructure/Repositories/Repository.cs`

Implementacao base para:
- CRUD generico
- Queries com Expression<Func<T, bool>>

#### 4.4 ProdutoRepository
**Arquivo:** `src/MinimalApi.Infrastructure/Repositories/ProdutoRepository.cs`

- Herda de Repository<Produto>
- Implementa metodos especificos

#### 4.5 PedidoRepository
**Arquivo:** `src/MinimalApi.Infrastructure/Repositories/PedidoRepository.cs`

- Herda de Repository<Pedido>
- `ObterComItensAsync` - Include de Itens e Produto
- `ObterPaginadoAsync` - Skip/Take com contagem total

#### 4.6 UnitOfWork
**Arquivo:** `src/MinimalApi.Infrastructure/UnitOfWork.cs`

- Implementa IUnitOfWork
- Encapsula SaveChangesAsync do DbContext

#### 4.7 DependencyInjection
**Arquivo:** `src/MinimalApi.Infrastructure/DependencyInjection.cs`

Extension method para registrar:
- DbContext com Npgsql
- Repositories (Scoped)
- UnitOfWork (Scoped)
- Services (Scoped)

### Entregavel
- [ ] DbContext configurado com mapeamentos
- [ ] Repositories implementados
- [ ] Paginacao funcionando no PedidoRepository
- [ ] DI configurada
- [ ] Projeto Infrastructure compilando

---

## Fase 5: Camada API (FastEndpoints)

### Objetivo
Implementar endpoints, validators e configuracao do Swagger.

### Tarefas

#### 5.1 Program.cs
**Arquivo:** `src/MinimalApi.Api/Program.cs`

Configuracoes:
- AddFastEndpoints()
- SwaggerDocument (titulo, versao, descricao)
- AddInfrastructure (extension method)
- UseFastEndpoints (route prefix, serializer)
- UseSwaggerGen (development only)

#### 5.2 Appsettings
**Arquivos:**
- `src/MinimalApi.Api/appsettings.json`
- `src/MinimalApi.Api/appsettings.Development.json`

Connection string para PostgreSQL local e Docker.

#### 5.3 Validators de Produto

**CriarProdutoValidator:**
- NomeProduto: NotEmpty, MaxLength(200)
- Preco: GreaterThan(0)
- Quantidade: GreaterThanOrEqualTo(0)
- Valor: GreaterThan(0)
- Descricao: MaxLength(1000) quando informada

**AtualizarProdutoValidator:**
- Id: NotEmpty
- Mesmas regras de criacao

#### 5.4 Validators de Pedido

**CriarPedidoValidator:**
- DataPedido: NotEmpty
- NomeCliente: NotEmpty, MaxLength(200)
- ProdutoId: NotEmpty
- QuantidadeProduto: GreaterThan(0)

**AtualizarPedidoValidator:**
- Id: NotEmpty
- DataPedido: NotEmpty
- NomeCliente: NotEmpty, MaxLength(200)

#### 5.5 Endpoints de Produto (US-001 a US-005)

| Endpoint | Classe | Verbo | Rota |
|----------|--------|-------|------|
| CriarProdutoEndpoint | Endpoint<ProdutoRequest, ProdutoResponse> | POST | /api/produtos |
| ObterProdutoEndpoint | Endpoint<ObterProdutoReq, ProdutoResponse> | GET | /api/produtos/{id} |
| ListarProdutosEndpoint | EndpointWithoutRequest<IEnumerable<ProdutoResponse>> | GET | /api/produtos |
| AtualizarProdutoEndpoint | Endpoint<AtualizarReq, ProdutoResponse> | PUT | /api/produtos/{id} |
| DeletarProdutoEndpoint | Endpoint<DeletarReq> | DELETE | /api/produtos/{id} |

#### 5.6 Endpoints de Pedido (US-006 a US-010)

| Endpoint | Classe | Verbo | Rota |
|----------|--------|-------|------|
| CriarPedidoEndpoint | Endpoint<PedidoRequest, PedidoResponse> | POST | /api/pedidos |
| ObterPedidoEndpoint | Endpoint<ObterPedidoReq, PedidoResponse> | GET | /api/pedidos/{id} |
| ListarPedidosEndpoint | Endpoint<PaginacaoReq, PaginacaoResponse<...>> | GET | /api/pedidos |
| AtualizarPedidoEndpoint | Endpoint<AtualizarReq, PedidoResponse> | PUT | /api/pedidos/{id} |
| DeletarPedidoEndpoint | Endpoint<DeletarReq> | DELETE | /api/pedidos/{id} |

Tratamento de erros nos endpoints de Pedido:
- `EstoqueInsuficienteException` -> 400 Bad Request
- `EntidadeNaoEncontradaException` -> 404 Not Found

### Entregavel
- [ ] Todos os endpoints funcionando
- [ ] Swagger acessivel em /swagger
- [ ] Validacoes retornando erros claros
- [ ] Tratamento de excecoes de dominio nos endpoints

---

## Fase 6: Docker e Banco de Dados

### Objetivo
Containerizar o banco PostgreSQL e configurar a aplicacao.

### Tarefas

#### 6.1 docker-compose.yml
**Arquivo:** `docker-compose.yml` (raiz do projeto)

Servicos:
- **postgres**: PostgreSQL 16 Alpine
  - Porta: 5432
  - Database: MinimalApiDb
  - Volume persistente
  - Healthcheck
- **api**: Aplicacao .NET 8
  - Porta: 5000 -> 8080
  - Dependencia do postgres
  - Connection string via environment

#### 6.2 Dockerfile
**Arquivo:** `src/MinimalApi.Api/Dockerfile`

Multi-stage build:
1. `base` - aspnet:8.0 runtime
2. `build` - sdk:8.0 para compilar
3. `publish` - publicar release
4. `final` - imagem final minima

#### 6.3 Migrations
```bash
# Instalar ferramenta EF (se necessario)
dotnet tool install --global dotnet-ef

# Criar migration inicial
dotnet ef migrations add InitialCreate -p src/MinimalApi.Infrastructure -s src/MinimalApi.Api

# Aplicar migration
dotnet ef database update -p src/MinimalApi.Infrastructure -s src/MinimalApi.Api
```

### Entregavel
- [ ] PostgreSQL rodando em container
- [ ] Migration criada e aplicada
- [ ] API conectando ao banco
- [ ] docker-compose up funcional

---

## Checklist Final de Verificacao

### Funcional
- [ ] CRUD completo de Produtos via Swagger
- [ ] CRUD completo de Pedidos via Swagger
- [ ] Validacao de estoque ao criar pedido
- [ ] Restauracao de estoque ao deletar pedido
- [ ] Paginacao na listagem de pedidos
- [ ] Retorno correto dos campos na listagem paginada

### Tecnico
- [ ] Clean Architecture respeitada (dependencias unidirecionais)
- [ ] SOLID aplicado (SRP nos endpoints, DIP com interfaces)
- [ ] DDD aplicado (entidades ricas, value objects, factory methods)
- [ ] Validacoes com FluentValidation
- [ ] Unit of Work para transacoes
- [ ] PostgreSQL em container Docker

### Qualidade
- [ ] Projeto compila sem warnings
- [ ] Swagger documentando todos os endpoints
- [ ] Erros tratados com mensagens claras
- [ ] Connection strings configuradas corretamente
