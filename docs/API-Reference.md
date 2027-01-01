# Demo API Endpoint Reference

Base URL during local development:
http://localhost:5041

## Categories

| Method | Endpoint | Purpose |
|---|---|---|
| GET | /api/categories | List categories |
| GET | /api/categories/{id} | Retrieve category |
| POST | /api/categories | Create category |
| PUT | /api/categories/{id} | Update category |
| DELETE | /api/categories/{id} | Delete category |

Example category request:
{
  "name": "Electronics"
}

## Products

| Method | Endpoint | Purpose |
|---|---|---|
| GET | /api/products | List products |
| GET | /api/products/{id} | Retrieve product |
| POST | /api/products | Create product |
| PUT | /api/products/{id} | Update product |
| DELETE | /api/products/{id} | Delete product |

Example product request:
{
  "name": "Laptop",
  "price": 150000,
  "categoryId": 1
}

## Query parameters

The products list endpoint supports:
- page
- pageSize
- search
- categoryId
- sortBy
- order

Example:
GET /api/products?page=1&pageSize=5&sortBy=name&order=asc

## Authentication
The Students endpoint is protected with [Authorize].
The API key header is configured as X-API-Key.

## Documentation
Swagger UI:
http://localhost:5041/swagger

## Health
Health endpoint:
http://localhost:5041/health
