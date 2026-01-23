# User Stories

## Epico 1: Cadastro de Produtos

### US-001: Criar Produto
**Como** administrador do sistema
**Quero** cadastrar um novo produto
**Para** disponibiliza-lo para venda em pedidos

#### Criterios de Aceitacao
- [ ] Nome do produto e obrigatorio (max 200 caracteres)
- [ ] Preco e obrigatorio e deve ser maior que zero
- [ ] Quantidade e obrigatoria e nao pode ser negativa
- [ ] Valor e obrigatorio e deve ser maior que zero
- [ ] Descricao e opcional (max 1000 caracteres)
- [ ] Sistema deve gerar Id unico (GUID)
- [ ] Sistema deve registrar data de criacao

#### Endpoint
```
POST /api/produtos
```

#### Request Body
```json
{
  "nomeProduto": "string",
  "preco": 0.00,
  "quantidade": 0,
  "valor": 0.00,
  "descricao": "string ou null"
}
```

#### Response (201 Created)
```json
{
  "id": "guid",
  "nomeProduto": "string",
  "preco": 0.00,
  "quantidade": 0,
  "valor": 0.00,
  "descricao": "string",
  "criadoEm": "datetime",
  "atualizadoEm": null
}
```

---

### US-002: Listar Produtos
**Como** usuario do sistema
**Quero** visualizar todos os produtos cadastrados
**Para** consultar informacoes e disponibilidade

#### Criterios de Aceitacao
- [ ] Retornar lista completa de produtos
- [ ] Incluir todas as informacoes do produto
- [ ] Ordenar por data de criacao (mais recente primeiro)

#### Endpoint
```
GET /api/produtos
```

#### Response (200 OK)
```json
[
  {
    "id": "guid",
    "nomeProduto": "string",
    "preco": 0.00,
    "quantidade": 0,
    "valor": 0.00,
    "descricao": "string",
    "criadoEm": "datetime",
    "atualizadoEm": "datetime"
  }
]
```

---

### US-003: Obter Produto por ID
**Como** usuario do sistema
**Quero** consultar um produto especifico pelo ID
**Para** ver seus detalhes completos

#### Criterios de Aceitacao
- [ ] Buscar produto pelo ID informado
- [ ] Retornar 404 se produto nao existir
- [ ] Retornar todas as informacoes do produto

#### Endpoint
```
GET /api/produtos/{id}
```

#### Response (200 OK)
```json
{
  "id": "guid",
  "nomeProduto": "string",
  "preco": 0.00,
  "quantidade": 0,
  "valor": 0.00,
  "descricao": "string",
  "criadoEm": "datetime",
  "atualizadoEm": "datetime"
}
```

#### Response (404 Not Found)
```json
{
  "statusCode": 404,
  "message": "Produto nao encontrado"
}
```

---

### US-004: Atualizar Produto
**Como** administrador do sistema
**Quero** atualizar informacoes de um produto existente
**Para** manter os dados atualizados

#### Criterios de Aceitacao
- [ ] Validar se produto existe
- [ ] Aplicar mesmas validacoes de criacao
- [ ] Atualizar campo "atualizadoEm"
- [ ] Retornar 404 se produto nao existir

#### Endpoint
```
PUT /api/produtos/{id}
```

#### Request Body
```json
{
  "nomeProduto": "string",
  "preco": 0.00,
  "quantidade": 0,
  "valor": 0.00,
  "descricao": "string ou null"
}
```

---

### US-005: Deletar Produto
**Como** administrador do sistema
**Quero** remover um produto do sistema
**Para** descontinuar produtos que nao serao mais vendidos

#### Criterios de Aceitacao
- [ ] Validar se produto existe
- [ ] Remover produto permanentemente
- [ ] Retornar 404 se produto nao existir
- [ ] Retornar 204 No Content em caso de sucesso

#### Endpoint
```
DELETE /api/produtos/{id}
```

---

## Epico 2: Cadastro de Pedidos

### US-006: Criar Pedido
**Como** usuario do sistema
**Quero** criar um novo pedido
**Para** registrar uma venda de produto

#### Criterios de Aceitacao
- [ ] Data do pedido e obrigatoria
- [ ] Nome do cliente e obrigatorio (max 200 caracteres)
- [ ] Produto e obrigatorio (deve existir no sistema)
- [ ] Quantidade do produto e obrigatoria (maior que zero)
- [ ] **VALIDAR ESTOQUE**: Verificar se existe quantidade suficiente do produto
- [ ] **ATUALIZAR ESTOQUE**: Reduzir quantidade do produto apos criar pedido
- [ ] Calcular valor total automaticamente (preco unitario x quantidade)
- [ ] Sistema deve gerar Id unico (GUID)

#### Regra de Negocio: Validacao de Estoque
```
SE produto.quantidade < quantidadeSolicitada ENTAO
    RETORNAR erro "Estoque insuficiente para '{produto}'.
                   Disponivel: {disponivel}, Solicitado: {solicitado}"
SENAO
    CRIAR pedido
    ATUALIZAR produto.quantidade = produto.quantidade - quantidadeSolicitada
FIM
```

#### Endpoint
```
POST /api/pedidos
```

#### Request Body
```json
{
  "dataPedido": "datetime",
  "nomeCliente": "string",
  "produtoId": "guid",
  "quantidadeProduto": 0
}
```

#### Response (201 Created)
```json
{
  "id": "guid",
  "dataPedido": "datetime",
  "nomeCliente": "string",
  "itens": [
    {
      "produtoId": "guid",
      "nomeProduto": "string",
      "quantidade": 0,
      "precoUnitario": 0.00,
      "valorTotal": 0.00
    }
  ],
  "valorTotal": 0.00,
  "criadoEm": "datetime"
}
```

#### Response (400 Bad Request - Estoque Insuficiente)
```json
{
  "statusCode": 400,
  "message": "Estoque insuficiente para 'Produto X'. Disponivel: 5, Solicitado: 10"
}
```

---

### US-007: Listar Pedidos com Paginacao
**Como** usuario do sistema
**Quero** visualizar os pedidos realizados de forma paginada
**Para** navegar pelos pedidos sem sobrecarregar o sistema

#### Criterios de Aceitacao
- [ ] Suportar parametros de paginacao (pagina, tamanhoPagina)
- [ ] Valores padrao: pagina=1, tamanhoPagina=10
- [ ] Retornar metadados de paginacao

#### Campos de Retorno Obrigatorios
| Campo | Descricao |
|-------|-----------|
| idPedido | Identificador unico do pedido |
| dataPedido | Data em que o pedido foi realizado |
| nomeCliente | Nome do cliente que fez o pedido |
| produtos | Lista de produtos do pedido |
| quantidadeTotal | Soma das quantidades de todos os itens |
| valorTotalPedido | Valor total do pedido |
| valorUnitario | Preco unitario de cada produto |

#### Endpoint
```
GET /api/pedidos?pagina=1&tamanhoPagina=10
```

#### Response (200 OK)
```json
{
  "dados": [
    {
      "idPedido": "guid",
      "dataPedido": "datetime",
      "nomeCliente": "string",
      "produtos": [
        {
          "nomeProduto": "string",
          "quantidade": 0,
          "valorUnitario": 0.00
        }
      ],
      "quantidadeTotal": 0,
      "valorTotalPedido": 0.00
    }
  ],
  "paginaAtual": 1,
  "tamanhoPagina": 10,
  "totalRegistros": 100,
  "totalPaginas": 10
}
```

---

### US-008: Obter Pedido por ID
**Como** usuario do sistema
**Quero** consultar um pedido especifico pelo ID
**Para** ver todos os detalhes do pedido

#### Criterios de Aceitacao
- [ ] Buscar pedido pelo ID informado
- [ ] Incluir todos os itens do pedido
- [ ] Retornar 404 se pedido nao existir

#### Endpoint
```
GET /api/pedidos/{id}
```

---

### US-009: Atualizar Pedido
**Como** administrador do sistema
**Quero** atualizar informacoes de um pedido existente
**Para** corrigir dados do pedido

#### Criterios de Aceitacao
- [ ] Validar se pedido existe
- [ ] Permitir atualizar data e nome do cliente
- [ ] Atualizar campo "atualizadoEm"
- [ ] Retornar 404 se pedido nao existir

#### Endpoint
```
PUT /api/pedidos/{id}
```

#### Request Body
```json
{
  "dataPedido": "datetime",
  "nomeCliente": "string",
  "itens": [
    {
      "produtoId": "guid",
      "quantidade": 0
    }
  ]
}
```

---

### US-010: Deletar Pedido
**Como** administrador do sistema
**Quero** remover um pedido do sistema
**Para** cancelar pedidos incorretos

#### Criterios de Aceitacao
- [ ] Validar se pedido existe
- [ ] **RESTAURAR ESTOQUE**: Devolver quantidade dos produtos ao estoque
- [ ] Remover pedido permanentemente
- [ ] Retornar 404 se pedido nao existir
- [ ] Retornar 204 No Content em caso de sucesso

#### Regra de Negocio: Restauracao de Estoque
```
PARA CADA item EM pedido.itens FACA
    produto = BUSCAR produto POR item.produtoId
    produto.quantidade = produto.quantidade + item.quantidade
    SALVAR produto
FIM
DELETAR pedido
```

#### Endpoint
```
DELETE /api/pedidos/{id}
```

---

## Matriz de Rastreabilidade

| US | Endpoint | Entidade | Service | Validacao |
|----|----------|----------|---------|-----------|
| US-001 | POST /api/produtos | Produto | ProdutoService | CriarProdutoValidator |
| US-002 | GET /api/produtos | Produto | ProdutoService | - |
| US-003 | GET /api/produtos/{id} | Produto | ProdutoService | - |
| US-004 | PUT /api/produtos/{id} | Produto | ProdutoService | AtualizarProdutoValidator |
| US-005 | DELETE /api/produtos/{id} | Produto | ProdutoService | - |
| US-006 | POST /api/pedidos | Pedido, ItemPedido | PedidoService | CriarPedidoValidator |
| US-007 | GET /api/pedidos | Pedido | PedidoService | - |
| US-008 | GET /api/pedidos/{id} | Pedido | PedidoService | - |
| US-009 | PUT /api/pedidos/{id} | Pedido | PedidoService | AtualizarPedidoValidator |
| US-010 | DELETE /api/pedidos/{id} | Pedido | PedidoService | - |
