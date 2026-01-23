# Endpoints da API

## Base URL
```
http://localhost:5000
```

## Swagger UI
```
http://localhost:5000/swagger
```

---

## Produtos

### POST /api/produtos
**Descricao:** Criar novo produto
**US:** US-001

#### Request
```http
POST /api/produtos
Content-Type: application/json

{
  "nomeProduto": "Notebook Dell",
  "preco": 4500.00,
  "quantidade": 50,
  "valor": 4500.00,
  "descricao": "Notebook Dell Inspiron 15"
}
```

#### Response 201
```json
{
  "id": "3fa85f64-5717-4562-b3fc-2c963f66afa6",
  "nomeProduto": "Notebook Dell",
  "preco": 4500.00,
  "quantidade": 50,
  "valor": 4500.00,
  "descricao": "Notebook Dell Inspiron 15",
  "criadoEm": "2026-01-22T10:00:00Z",
  "atualizadoEm": null
}
```

#### Response 400 (Validacao)
```json
{
  "statusCode": 400,
  "message": "One or more errors occurred.",
  "errors": {
    "nomeProduto": ["Nome do produto e obrigatorio"],
    "preco": ["Preco deve ser maior que zero"]
  }
}
```

---

### GET /api/produtos
**Descricao:** Listar todos os produtos
**US:** US-002

#### Request
```http
GET /api/produtos
```

#### Response 200
```json
[
  {
    "id": "3fa85f64-5717-4562-b3fc-2c963f66afa6",
    "nomeProduto": "Notebook Dell",
    "preco": 4500.00,
    "quantidade": 50,
    "valor": 4500.00,
    "descricao": "Notebook Dell Inspiron 15",
    "criadoEm": "2026-01-22T10:00:00Z",
    "atualizadoEm": null
  }
]
```

---

### GET /api/produtos/{id}
**Descricao:** Obter produto por ID
**US:** US-003

#### Request
```http
GET /api/produtos/3fa85f64-5717-4562-b3fc-2c963f66afa6
```

#### Response 200
```json
{
  "id": "3fa85f64-5717-4562-b3fc-2c963f66afa6",
  "nomeProduto": "Notebook Dell",
  "preco": 4500.00,
  "quantidade": 50,
  "valor": 4500.00,
  "descricao": "Notebook Dell Inspiron 15",
  "criadoEm": "2026-01-22T10:00:00Z",
  "atualizadoEm": null
}
```

#### Response 404
```json
{
  "statusCode": 404,
  "message": "Produto com Id '...' nao encontrado(a)."
}
```

---

### PUT /api/produtos/{id}
**Descricao:** Atualizar produto
**US:** US-004

#### Request
```http
PUT /api/produtos/3fa85f64-5717-4562-b3fc-2c963f66afa6
Content-Type: application/json

{
  "nomeProduto": "Notebook Dell Atualizado",
  "preco": 4200.00,
  "quantidade": 45,
  "valor": 4200.00,
  "descricao": "Notebook Dell Inspiron 15 - Promocao"
}
```

#### Response 200
```json
{
  "id": "3fa85f64-5717-4562-b3fc-2c963f66afa6",
  "nomeProduto": "Notebook Dell Atualizado",
  "preco": 4200.00,
  "quantidade": 45,
  "valor": 4200.00,
  "descricao": "Notebook Dell Inspiron 15 - Promocao",
  "criadoEm": "2026-01-22T10:00:00Z",
  "atualizadoEm": "2026-01-22T11:00:00Z"
}
```

---

### DELETE /api/produtos/{id}
**Descricao:** Deletar produto
**US:** US-005

#### Request
```http
DELETE /api/produtos/3fa85f64-5717-4562-b3fc-2c963f66afa6
```

#### Response 204
```
No Content
```

#### Response 404
```json
{
  "statusCode": 404,
  "message": "Produto com Id '...' nao encontrado(a)."
}
```

---

## Pedidos

### POST /api/pedidos
**Descricao:** Criar novo pedido (com validacao de estoque)
**US:** US-006

#### Request
```http
POST /api/pedidos
Content-Type: application/json

{
  "dataPedido": "2026-01-22T10:00:00Z",
  "nomeCliente": "Joao Silva",
  "produtoId": "3fa85f64-5717-4562-b3fc-2c963f66afa6",
  "quantidadeProduto": 2
}
```

#### Response 201
```json
{
  "id": "7fa85f64-5717-4562-b3fc-2c963f66afa6",
  "dataPedido": "2026-01-22T10:00:00Z",
  "nomeCliente": "Joao Silva",
  "itens": [
    {
      "produtoId": "3fa85f64-5717-4562-b3fc-2c963f66afa6",
      "nomeProduto": "Notebook Dell",
      "quantidade": 2,
      "precoUnitario": 4500.00,
      "valorTotal": 9000.00
    }
  ],
  "valorTotal": 9000.00,
  "criadoEm": "2026-01-22T10:00:00Z"
}
```

#### Response 400 (Estoque Insuficiente)
```json
{
  "statusCode": 400,
  "message": "One or more errors occurred.",
  "errors": {
    "generalErrors": [
      "Estoque insuficiente para 'Notebook Dell'. Disponivel: 5, Solicitado: 10"
    ]
  }
}
```

#### Response 400 (Validacao)
```json
{
  "statusCode": 400,
  "message": "One or more errors occurred.",
  "errors": {
    "nomeCliente": ["Nome do cliente e obrigatorio"],
    "quantidadeProduto": ["Quantidade do produto deve ser maior que zero"]
  }
}
```

#### Response 404 (Produto nao encontrado)
```json
{
  "statusCode": 404,
  "message": "One or more errors occurred.",
  "errors": {
    "generalErrors": [
      "Produto com Id '...' nao encontrado(a)."
    ]
  }
}
```

---

### GET /api/pedidos
**Descricao:** Listar pedidos com paginacao
**US:** US-007

#### Request
```http
GET /api/pedidos?pagina=1&tamanhoPagina=10
```

#### Parametros Query String
| Parametro | Tipo | Default | Descricao |
|-----------|------|---------|-----------|
| pagina | int | 1 | Numero da pagina |
| tamanhoPagina | int | 10 | Itens por pagina |

#### Response 200
```json
{
  "dados": [
    {
      "idPedido": "7fa85f64-5717-4562-b3fc-2c963f66afa6",
      "dataPedido": "2026-01-22T10:00:00Z",
      "nomeCliente": "Joao Silva",
      "produtos": [
        {
          "nomeProduto": "Notebook Dell",
          "quantidade": 2,
          "valorUnitario": 4500.00
        }
      ],
      "quantidadeTotal": 2,
      "valorTotalPedido": 9000.00
    }
  ],
  "paginaAtual": 1,
  "tamanhoPagina": 10,
  "totalRegistros": 25,
  "totalPaginas": 3
}
```

---

### GET /api/pedidos/{id}
**Descricao:** Obter pedido por ID
**US:** US-008

#### Request
```http
GET /api/pedidos/7fa85f64-5717-4562-b3fc-2c963f66afa6
```

#### Response 200
```json
{
  "id": "7fa85f64-5717-4562-b3fc-2c963f66afa6",
  "dataPedido": "2026-01-22T10:00:00Z",
  "nomeCliente": "Joao Silva",
  "itens": [
    {
      "produtoId": "3fa85f64-5717-4562-b3fc-2c963f66afa6",
      "nomeProduto": "Notebook Dell",
      "quantidade": 2,
      "precoUnitario": 4500.00,
      "valorTotal": 9000.00
    }
  ],
  "valorTotal": 9000.00,
  "criadoEm": "2026-01-22T10:00:00Z"
}
```

#### Response 404
```json
{
  "statusCode": 404,
  "message": "Pedido com Id '...' nao encontrado(a)."
}
```

---

### PUT /api/pedidos/{id}
**Descricao:** Atualizar pedido
**US:** US-009

#### Request
```http
PUT /api/pedidos/7fa85f64-5717-4562-b3fc-2c963f66afa6
Content-Type: application/json

{
  "dataPedido": "2026-01-22T12:00:00Z",
  "nomeCliente": "Joao Silva Santos",
  "itens": [
    {
      "produtoId": "3fa85f64-5717-4562-b3fc-2c963f66afa6",
      "quantidade": 3
    }
  ]
}
```

#### Response 200
```json
{
  "id": "7fa85f64-5717-4562-b3fc-2c963f66afa6",
  "dataPedido": "2026-01-22T12:00:00Z",
  "nomeCliente": "Joao Silva Santos",
  "itens": [...],
  "valorTotal": 13500.00,
  "criadoEm": "2026-01-22T10:00:00Z"
}
```

---

### DELETE /api/pedidos/{id}
**Descricao:** Deletar pedido (restaura estoque)
**US:** US-010

#### Request
```http
DELETE /api/pedidos/7fa85f64-5717-4562-b3fc-2c963f66afa6
```

#### Response 204
```
No Content
```

**Efeito colateral:** Quantidade do produto restaurada no estoque.

---

## Codigos de Status HTTP

| Codigo | Significado | Quando Usado |
|--------|-------------|--------------|
| 200 | OK | GET, PUT com sucesso |
| 201 | Created | POST com sucesso |
| 204 | No Content | DELETE com sucesso |
| 400 | Bad Request | Validacao falhou, estoque insuficiente |
| 404 | Not Found | Entidade nao encontrada |
| 500 | Internal Server Error | Erro inesperado do servidor |

---

## Cenarios de Teste no Swagger

### Cenario 1: Fluxo Completo Basico
1. `POST /api/produtos` - Criar produto com quantidade=10
2. `GET /api/produtos` - Verificar produto criado
3. `POST /api/pedidos` - Criar pedido com quantidade=3
4. `GET /api/produtos/{id}` - Verificar quantidade=7
5. `GET /api/pedidos` - Verificar pedido na listagem

### Cenario 2: Validacao de Estoque
1. `POST /api/produtos` - Criar produto com quantidade=5
2. `POST /api/pedidos` - Tentar criar pedido com quantidade=10
3. Verificar resposta 400 com mensagem de estoque insuficiente

### Cenario 3: Restauracao de Estoque
1. `POST /api/produtos` - Criar produto com quantidade=10
2. `POST /api/pedidos` - Criar pedido com quantidade=3
3. `GET /api/produtos/{id}` - Verificar quantidade=7
4. `DELETE /api/pedidos/{id}` - Deletar pedido
5. `GET /api/produtos/{id}` - Verificar quantidade=10 (restaurada)

### Cenario 4: Paginacao
1. Criar 25 produtos
2. Criar 25 pedidos
3. `GET /api/pedidos?pagina=1&tamanhoPagina=10` - Verificar 10 itens, totalPaginas=3
4. `GET /api/pedidos?pagina=3&tamanhoPagina=10` - Verificar 5 itens
