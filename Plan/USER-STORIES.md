# User Stories

## Epic 1: Product Management

### US-001: Create Product
**As** system administrator
**I want** to register a new product
**To** make it available for sale in orders

#### Acceptance Criteria
- [ ] Product name is required (max 200 characters)
- [ ] Price is required and must be greater than zero
- [ ] Quantity is required and cannot be negative
- [ ] Amount is required and must be greater than zero
- [ ] Description is optional (max 1000 characters)
- [ ] System must generate unique ID (GUID)
- [ ] System must record creation date

#### Endpoint
```
POST /api/produtos
```

#### Request Body
```json
{
  "productName": "string",
  "price": 0.00,
  "quantity": 0,
  "amount": 0.00,
  "description": "string or null"
}
```

#### Response (201 Created)
```json
{
  "id": "guid",
  "productName": "string",
  "price": 0.00,
  "quantity": 0,
  "amount": 0.00,
  "description": "string",
  "createdAt": "datetime",
  "updatedAt": null
}
```

---

### US-002: List Products
**As** system user
**I want** to view all registered products
**To** check information and availability

#### Acceptance Criteria
- [ ] Return complete list of products
- [ ] Include all product information
- [ ] Order by creation date (most recent first)

#### Endpoint
```
GET /api/produtos
```

#### Response (200 OK)
```json
[
  {
    "id": "guid",
    "productName": "string",
    "price": 0.00,
    "quantity": 0,
    "amount": 0.00,
    "description": "string",
    "createdAt": "datetime",
    "updatedAt": "datetime"
  }
]
```

---

### US-003: Get Product by ID
**As** system user
**I want** to query a specific product by ID
**To** view its complete details

#### Acceptance Criteria
- [ ] Search product by provided ID
- [ ] Return 404 if product doesn't exist
- [ ] Return all product information

#### Endpoint
```
GET /api/produtos/{id}
```

#### Response (200 OK)
```json
{
  "id": "guid",
  "productName": "string",
  "price": 0.00,
  "quantity": 0,
  "amount": 0.00,
  "description": "string",
  "createdAt": "datetime",
  "updatedAt": "datetime"
}
```

#### Response (404 Not Found)
```json
{
  "statusCode": 404,
  "message": "Product not found"
}
```

---

### US-004: Update Product
**As** system administrator
**I want** to update information of an existing product
**To** keep the data updated

#### Acceptance Criteria
- [ ] Validate if product exists
- [ ] Apply same validations as creation
- [ ] Update "updatedAt" field
- [ ] Return 404 if product doesn't exist

#### Endpoint
```
PUT /api/produtos/{id}
```

#### Request Body
```json
{
  "productName": "string",
  "price": 0.00,
  "quantity": 0,
  "amount": 0.00,
  "description": "string or null"
}
```

---

### US-005: Delete Product
**As** system administrator
**I want** to remove a product from the system
**To** discontinue products that will no longer be sold

#### Acceptance Criteria
- [ ] Validate if product exists
- [ ] Permanently remove product
- [ ] Return 404 if product doesn't exist
- [ ] Return 204 No Content on success

#### Endpoint
```
DELETE /api/produtos/{id}
```

---

## Epic 2: Order Management

### US-006: Create Order
**As** system user
**I want** to create a new order
**To** register a product sale

#### Acceptance Criteria
- [ ] Order date is required
- [ ] Customer name is required (max 200 characters)
- [ ] Product is required (must exist in system)
- [ ] Product quantity is required (greater than zero)
- [ ] **VALIDATE STOCK**: Check if sufficient quantity of product exists
- [ ] **UPDATE STOCK**: Reduce product quantity after creating order
- [ ] Calculate total amount automatically (unit price x quantity)
- [ ] System must generate unique ID (GUID)

#### Business Rule: Stock Validation
```
IF product.quantity < requestedQuantity THEN
    RETURN error "Insufficient stock for '{product}'.
                   Available: {available}, Requested: {requested}"
ELSE
    CREATE order
    UPDATE product.quantity = product.quantity - requestedQuantity
END
```

#### Endpoint
```
POST /api/pedidos
```

#### Request Body
```json
{
  "orderDate": "datetime",
  "customerName": "string",
  "productId": "guid",
  "productQuantity": 0
}
```

#### Response (201 Created)
```json
{
  "id": "guid",
  "orderDate": "datetime",
  "customerName": "string",
  "items": [
    {
      "productId": "guid",
      "productName": "string",
      "quantity": 0,
      "unitPrice": 0.00,
      "totalAmount": 0.00
    }
  ],
  "totalAmount": 0.00,
  "createdAt": "datetime"
}
```

#### Response (400 Bad Request - Insufficient Stock)
```json
{
  "statusCode": 400,
  "message": "Insufficient stock for 'Product X'. Available: 5, Requested: 10"
}
```

---

### US-007: List Orders with Pagination
**As** system user
**I want** to view orders in a paginated way
**To** navigate through orders without overloading the system

#### Acceptance Criteria
- [ ] Support pagination parameters (page, pageSize)
- [ ] Default values: page=1, pageSize=10
- [ ] Return pagination metadata

#### Required Return Fields
| Field | Description |
|-------|-----------|
| orderId | Unique order identifier |
| orderDate | Date when order was placed |
| customerName | Name of customer who placed the order |
| products | List of products in the order |
| totalQuantity | Sum of quantities of all items |
| totalOrderAmount | Total order amount |
| unitPrice | Unit price of each product |

#### Endpoint
```
GET /api/pedidos?page=1&pageSize=10
```

#### Response (200 OK)
```json
{
  "data": [
    {
      "orderId": "guid",
      "orderDate": "datetime",
      "customerName": "string",
      "products": [
        {
          "productName": "string",
          "quantity": 0,
          "unitPrice": 0.00
        }
      ],
      "totalQuantity": 0,
      "totalOrderAmount": 0.00
    }
  ],
  "currentPage": 1,
  "pageSize": 10,
  "totalRecords": 100,
  "totalPages": 10
}
```

---

### US-008: Get Order by ID
**As** system user
**I want** to query a specific order by ID
**To** view all order details

#### Acceptance Criteria
- [ ] Search order by provided ID
- [ ] Include all order items
- [ ] Return 404 if order doesn't exist

#### Endpoint
```
GET /api/pedidos/{id}
```

---

### US-009: Update Order
**As** system administrator
**I want** to update information of an existing order
**To** correct order data

#### Acceptance Criteria
- [ ] Validate if order exists
- [ ] Allow updating date and customer name
- [ ] Update "updatedAt" field
- [ ] Return 404 if order doesn't exist

#### Endpoint
```
PUT /api/pedidos/{id}
```

#### Request Body
```json
{
  "orderDate": "datetime",
  "customerName": "string",
  "items": [
    {
      "productId": "guid",
      "quantity": 0
    }
  ]
}
```

---

### US-010: Delete Order
**As** system administrator
**I want** to remove an order from the system
**To** cancel incorrect orders

#### Acceptance Criteria
- [ ] Validate if order exists
- [ ] **RESTORE STOCK**: Return product quantities to stock
- [ ] Permanently remove order
- [ ] Return 404 if order doesn't exist
- [ ] Return 204 No Content on success

#### Business Rule: Stock Restoration
```
FOR EACH item IN order.items DO
    product = SEARCH product BY item.productId
    product.quantity = product.quantity + item.quantity
    SAVE product
END
DELETE order
```

#### Endpoint
```
DELETE /api/pedidos/{id}
```

---

## Traceability Matrix

| US | Endpoint | Entity | Service | Validation |
|----|----------|--------|---------|-----------|
| US-001 | POST /api/produtos | Product | ProdutoService | CriarProdutoValidator |
| US-002 | GET /api/produtos | Product | ProdutoService | - |
| US-003 | GET /api/produtos/{id} | Product | ProdutoService | - |
| US-004 | PUT /api/produtos/{id} | Product | ProdutoService | AtualizarProdutoValidator |
| US-005 | DELETE /api/produtos/{id} | Product | ProdutoService | - |
| US-006 | POST /api/pedidos | Order, OrderItem | PedidoService | CriarPedidoValidator |
| US-007 | GET /api/pedidos | Order | PedidoService | - |
| US-008 | GET /api/pedidos/{id} | Order | PedidoService | - |
| US-009 | PUT /api/pedidos/{id} | Order | PedidoService | AtualizarPedidoValidator |
| US-010 | DELETE /api/pedidos/{id} | Order | PedidoService | - |
