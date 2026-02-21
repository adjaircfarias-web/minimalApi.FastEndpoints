# API Endpoints

## Base URL
```
http://localhost:5000
```

## Swagger UI
```
http://localhost:5000/swagger
```

---

## Products

### POST /api/produtos
**Description:** Create new product
**US:** US-001

#### Request
```http
POST /api/produtos
Content-Type: application/json

{
  "productName": "Notebook Dell",
  "price": 4500.00,
  "quantity": 50,
  "amount": 4500.00,
  "description": "Notebook Dell Inspiron 15"
}
```

#### Response 201
```json
{
  "id": "3fa85f64-5717-4562-b3fc-2c963f66afa6",
  "productName": "Notebook Dell",
  "price": 4500.00,
  "quantity": 50,
  "amount": 4500.00,
  "description": "Notebook Dell Inspiron 15",
  "createdAt": "2026-01-22T10:00:00Z",
  "updatedAt": null
}
```

#### Response 400 (Validation)
```json
{
  "statusCode": 400,
  "message": "One or more errors occurred.",
  "errors": {
    "productName": ["Product name is required"],
    "price": ["Price must be greater than zero"]
  }
}
```

---

### GET /api/produtos
**Description:** List all products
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
    "productName": "Notebook Dell",
    "price": 4500.00,
    "quantity": 50,
    "amount": 4500.00,
    "description": "Notebook Dell Inspiron 15",
    "createdAt": "2026-01-22T10:00:00Z",
    "updatedAt": null
  }
]
```

---

### GET /api/produtos/{id}
**Description:** Get product by ID
**US:** US-003

#### Request
```http
GET /api/produtos/3fa85f64-5717-4562-b3fc-2c963f66afa6
```

#### Response 200
```json
{
  "id": "3fa85f64-5717-4562-b3fc-2c963f66afa6",
  "productName": "Notebook Dell",
  "price": 4500.00,
  "quantity": 50,
  "amount": 4500.00,
  "description": "Notebook Dell Inspiron 15",
  "createdAt": "2026-01-22T10:00:00Z",
  "updatedAt": null
}
```

#### Response 404
```json
{
  "statusCode": 404,
  "message": "Product with Id '...' not found."
}
```

---

### PUT /api/produtos/{id}
**Description:** Update product
**US:** US-004

#### Request
```http
PUT /api/produtos/3fa85f64-5717-4562-b3fc-2c963f66afa6
Content-Type: application/json

{
  "productName": "Notebook Dell Updated",
  "price": 4200.00,
  "quantity": 45,
  "amount": 4200.00,
  "description": "Notebook Dell Inspiron 15 - Promotion"
}
```

#### Response 200
```json
{
  "id": "3fa85f64-5717-4562-b3fc-2c963f66afa6",
  "productName": "Notebook Dell Updated",
  "price": 4200.00,
  "quantity": 45,
  "amount": 4200.00,
  "description": "Notebook Dell Inspiron 15 - Promotion",
  "createdAt": "2026-01-22T10:00:00Z",
  "updatedAt": "2026-01-22T11:00:00Z"
}
```

---

### DELETE /api/produtos/{id}
**Description:** Delete product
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
  "message": "Product with Id '...' not found."
}
```

---

## Orders

### POST /api/pedidos
**Description:** Create new order (with stock validation)
**US:** US-006

#### Request
```http
POST /api/pedidos
Content-Type: application/json

{
  "orderDate": "2026-01-22T10:00:00Z",
  "customerName": "John Doe",
  "productId": "3fa85f64-5717-4562-b3fc-2c963f66afa6",
  "productQuantity": 2
}
```

#### Response 201
```json
{
  "id": "7fa85f64-5717-4562-b3fc-2c963f66afa6",
  "orderDate": "2026-01-22T10:00:00Z",
  "customerName": "John Doe",
  "items": [
    {
      "productId": "3fa85f64-5717-4562-b3fc-2c963f66afa6",
      "productName": "Notebook Dell",
      "quantity": 2,
      "unitPrice": 4500.00,
      "totalAmount": 9000.00
    }
  ],
  "totalAmount": 9000.00,
  "createdAt": "2026-01-22T10:00:00Z"
}
```

#### Response 400 (Insufficient Stock)
```json
{
  "statusCode": 400,
  "message": "One or more errors occurred.",
  "errors": {
    "generalErrors": [
      "Insufficient stock for 'Notebook Dell'. Available: 5, Requested: 10"
    ]
  }
}
```

#### Response 400 (Validation)
```json
{
  "statusCode": 400,
  "message": "One or more errors occurred.",
  "errors": {
    "customerName": ["Customer name is required"],
    "productQuantity": ["Product quantity must be greater than zero"]
  }
}
```

#### Response 404 (Product not found)
```json
{
  "statusCode": 404,
  "message": "One or more errors occurred.",
  "errors": {
    "generalErrors": [
      "Product with Id '...' not found."
    ]
  }
}
```

---

### GET /api/pedidos
**Description:** List orders with pagination
**US:** US-007

#### Request
```http
GET /api/pedidos?page=1&pageSize=10
```

#### Query String Parameters
| Parameter | Type | Default | Description |
|-----------|------|---------|-----------|
| page | int | 1 | Page number |
| pageSize | int | 10 | Items per page |

#### Response 200
```json
{
  "data": [
    {
      "orderId": "7fa85f64-5717-4562-b3fc-2c963f66afa6",
      "orderDate": "2026-01-22T10:00:00Z",
      "customerName": "John Doe",
      "products": [
        {
          "productName": "Notebook Dell",
          "quantity": 2,
          "unitPrice": 4500.00
        }
      ],
      "totalQuantity": 2,
      "totalOrderAmount": 9000.00
    }
  ],
  "currentPage": 1,
  "pageSize": 10,
  "totalRecords": 25,
  "totalPages": 3
}
```

---

### GET /api/pedidos/{id}
**Description:** Get order by ID
**US:** US-008

#### Request
```http
GET /api/pedidos/7fa85f64-5717-4562-b3fc-2c963f66afa6
```

#### Response 200
```json
{
  "id": "7fa85f64-5717-4562-b3fc-2c963f66afa6",
  "orderDate": "2026-01-22T10:00:00Z",
  "customerName": "John Doe",
  "items": [
    {
      "productId": "3fa85f64-5717-4562-b3fc-2c963f66afa6",
      "productName": "Notebook Dell",
      "quantity": 2,
      "unitPrice": 4500.00,
      "totalAmount": 9000.00
    }
  ],
  "totalAmount": 9000.00,
  "createdAt": "2026-01-22T10:00:00Z"
}
```

#### Response 404
```json
{
  "statusCode": 404,
  "message": "Order with Id '...' not found."
}
```

---

### PUT /api/pedidos/{id}
**Description:** Update order
**US:** US-009

#### Request
```http
PUT /api/pedidos/7fa85f64-5717-4562-b3fc-2c963f66afa6
Content-Type: application/json

{
  "orderDate": "2026-01-22T12:00:00Z",
  "customerName": "John Doe Santos",
  "items": [
    {
      "productId": "3fa85f64-5717-4562-b3fc-2c963f66afa6",
      "quantity": 3
    }
  ]
}
```

#### Response 200
```json
{
  "id": "7fa85f64-5717-4562-b3fc-2c963f66afa6",
  "orderDate": "2026-01-22T12:00:00Z",
  "customerName": "John Doe Santos",
  "items": [...],
  "totalAmount": 13500.00,
  "createdAt": "2026-01-22T10:00:00Z"
}
```

---

### DELETE /api/pedidos/{id}
**Description:** Delete order (restores stock)
**US:** US-010

#### Request
```http
DELETE /api/pedidos/7fa85f64-5717-4562-b3fc-2c963f66afa6
```

#### Response 204
```
No Content
```

**Side effect:** Product quantity restored in stock.

---

## HTTP Status Codes

| Code | Meaning | When Used |
|--------|-------------|--------------|
| 200 | OK | GET, PUT success |
| 201 | Created | POST success |
| 204 | No Content | DELETE success |
| 400 | Bad Request | Validation failed, insufficient stock |
| 404 | Not Found | Entity not found |
| 500 | Internal Server Error | Unexpected server error |

---

## Test Scenarios in Swagger

### Scenario 1: Basic Complete Flow
1. `POST /api/produtos` - Create product with quantity=10
2. `GET /api/produtos` - Verify product created
3. `POST /api/pedidos` - Create order with quantity=3
4. `GET /api/produtos/{id}` - Verify quantity=7
5. `GET /api/pedidos` - Verify order in listing

### Scenario 2: Stock Validation
1. `POST /api/produtos` - Create product with quantity=5
2. `POST /api/pedidos` - Try to create order with quantity=10
3. Verify 400 response with insufficient stock message

### Scenario 3: Stock Restoration
1. `POST /api/produtos` - Create product with quantity=10
2. `POST /api/pedidos` - Create order with quantity=3
3. `GET /api/produtos/{id}` - Verify quantity=7
4. `DELETE /api/pedidos/{id}` - Delete order
5. `GET /api/produtos/{id}` - Verify quantity=10 (restored)

### Scenario 4: Pagination
1. Create 25 products
2. Create 25 orders
3. `GET /api/pedidos?page=1&pageSize=10` - Verify 10 items, totalPages=3
4. `GET /api/pedidos?page=3&pageSize=10` - Verify 5 items
