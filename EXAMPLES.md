# API Usage Examples

This document provides practical examples for using the Real Estate API.

## Authentication

### Generate a Test Token

```bash
POST http://localhost:5000/api/v1/auth/token
Content-Type: application/json

{
  "userId": "user-123",
  "username": "john.doe",
  "role": "Admin"
}
```

**Response:**
```json
{
  "token": "eyJhbGciOiJIUzI1NiIsInR5cCI6IkpXVCJ9...",
  "expiresAt": "2024-01-01T13:00:00Z"
}
```

**Available Roles:**
- `Viewer` - Read-only access
- `Editor` - Read + Create/Update
- `Admin` - Full access including delete

## Properties

### 1. Get All Properties (with Filters)

```bash
GET http://localhost:5000/api/v1/properties?minPrice=100000&maxPrice=500000&page=1&pageSize=10&sortBy=price&sortDescending=true
Authorization: Bearer <your-token>
```

**Response:**
```json
{
  "items": [
    {
      "idProperty": "prop-1",
      "name": "Luxury Villa",
      "addressProperty": "123 Ocean Drive",
      "priceProperty": 450000,
      "year": 2023,
      "idOwner": "owner-1",
      "image": "/uploads/villa-main.jpg"
    }
  ],
  "page": 1,
  "pageSize": 10,
  "totalCount": 25,
  "totalPages": 3,
  "hasPreviousPage": false,
  "hasNextPage": true
}
```

### 2. Get Property by ID

```bash
GET http://localhost:5000/api/v1/properties/prop-1
Authorization: Bearer <your-token>
```

**Response:**
```json
{
  "idProperty": "prop-1",
  "name": "Luxury Villa",
  "addressProperty": "123 Ocean Drive",
  "priceProperty": 450000,
  "codeInternal": "LUX-001",
  "year": 2023,
  "idOwner": "owner-1",
  "image": "/uploads/villa-main.jpg",
  "owner": {
    "idOwner": "owner-1",
    "name": "John Doe",
    "address": "456 Main St",
    "photo": "/uploads/john.jpg",
    "birthday": "1980-01-15T00:00:00Z"
  },
  "traces": [
    {
      "idPropertyTrace": "trace-1",
      "dateSale": "2023-06-15T00:00:00Z",
      "name": "Initial Sale",
      "value": 450000,
      "tax": 22500
    }
  ]
}
```

### 3. Create Property

```bash
POST http://localhost:5000/api/v1/properties
Authorization: Bearer <your-token>
Content-Type: application/json

{
  "name": "Modern Apartment",
  "address": "789 City Center, Downtown",
  "price": 250000,
  "codeInternal": "APT-002",
  "year": 2024,
  "idOwner": "owner-1"
}
```

**Response (201 Created):**
```json
{
  "id": "prop-2"
}
```

**Validation Errors (400 Bad Request):**
```json
{
  "type": "https://tools.ietf.org/html/rfc7231#section-6.6.1",
  "title": "Validation Error",
  "status": 400,
  "detail": "One or more validation errors occurred",
  "instance": "/api/v1/properties",
  "traceId": "00-abc123...",
  "errors": {
    "Name": ["Name is required"],
    "Price": ["Price must be non-negative"]
  }
}
```

### 4. Update Property

```bash
PUT http://localhost:5000/api/v1/properties/prop-2
Authorization: Bearer <your-token>
Content-Type: application/json

{
  "id": "prop-2",
  "name": "Modern Luxury Apartment",
  "address": "789 City Center, Downtown",
  "price": 275000,
  "year": 2024
}
```

**Response (204 No Content)**

### 5. Delete Property (Soft Delete)

```bash
DELETE http://localhost:5000/api/v1/properties/prop-2
Authorization: Bearer <your-token>
```

**Response (204 No Content)**

**Note:** Requires `Admin` role

### 6. Add Property Image

```bash
POST http://localhost:5000/api/v1/properties/prop-1/images
Authorization: Bearer <your-token>
Content-Type: application/json

{
  "file": "/uploads/property-image-2.jpg",
  "enabled": true
}
```

**Response (201 Created):**
```json
{
  "imageId": "img-2"
}
```

**Note:** Setting `enabled: true` will automatically disable other images for this property.

### 7. Remove Property Image

```bash
DELETE http://localhost:5000/api/v1/properties/prop-1/images/img-2
Authorization: Bearer <your-token>
```

**Response (204 No Content)**

## Owners

### Get Owner by ID

```bash
GET http://localhost:5000/api/v1/owners/owner-1
Authorization: Bearer <your-token>
```

**Response:**
```json
{
  "idOwner": "owner-1",
  "name": "John Doe",
  "address": "456 Main St",
  "photo": "/uploads/john.jpg",
  "birthday": "1980-01-15T00:00:00Z"
}
```

## Property Traces

### Get Property Sales History

```bash
GET http://localhost:5000/api/v1/properties/prop-1/traces
Authorization: Bearer <your-token>
```

**Response:**
```json
[
  {
    "idPropertyTrace": "trace-1",
    "dateSale": "2023-06-15T00:00:00Z",
    "name": "Initial Sale",
    "value": 450000,
    "tax": 22500
  },
  {
    "idPropertyTrace": "trace-2",
    "dateSale": "2022-01-10T00:00:00Z",
    "name": "Previous Sale",
    "value": 400000,
    "tax": 20000
  }
]
```

## Advanced Filtering Examples

### Filter by Name (Partial Match)

```bash
GET http://localhost:5000/api/v1/properties?name=villa
Authorization: Bearer <your-token>
```

### Filter by Address (Partial Match)

```bash
GET http://localhost:5000/api/v1/properties?address=ocean
Authorization: Bearer <your-token>
```

### Filter by Price Range

```bash
GET http://localhost:5000/api/v1/properties?minPrice=200000&maxPrice=600000
Authorization: Bearer <your-token>
```

### Combined Filters with Sorting

```bash
GET http://localhost:5000/api/v1/properties?name=apartment&minPrice=100000&sortBy=price&sortDescending=false&page=1&pageSize=20
Authorization: Bearer <your-token>
```

**Available Sort Fields:**
- `name` (default)
- `price`
- `year`
- `address`

## Error Responses

### 401 Unauthorized

```json
{
  "type": "https://tools.ietf.org/html/rfc7231#section-6.6.1",
  "title": "Unauthorized",
  "status": 401,
  "detail": "You are not authorized to perform this action"
}
```

### 403 Forbidden

```json
{
  "type": "https://tools.ietf.org/html/rfc7231#section-6.6.1",
  "title": "Forbidden",
  "status": 403,
  "detail": "You do not have permission to perform this action"
}
```

### 404 Not Found

```json
{
  "message": "Property not found"
}
```

### 429 Too Many Requests (Rate Limit)

```json
{
  "message": "Rate limit exceeded. Please try again later."
}
```

## Health Checks

### Basic Health Check

```bash
GET http://localhost:5000/health
```

**Response:**
```json
{
  "status": "Healthy"
}
```

### Readiness Check (with Dependencies)

```bash
GET http://localhost:5000/health/ready
```

**Response:**
```json
{
  "status": "Healthy",
  "checks": {
    "mongodb": "Healthy"
  }
}
```

## Using cURL

### Create Property with cURL

```bash
curl -X POST http://localhost:5000/api/v1/properties \
  -H "Authorization: Bearer <your-token>" \
  -H "Content-Type: application/json" \
  -d '{
    "name": "Beach House",
    "address": "321 Seaside Ave",
    "price": 850000,
    "codeInternal": "BEACH-001",
    "year": 2023,
    "idOwner": "owner-1"
  }'
```

### Get Properties with Filters (cURL)

```bash
curl -X GET "http://localhost:5000/api/v1/properties?minPrice=100000&maxPrice=500000&page=1&pageSize=10" \
  -H "Authorization: Bearer <your-token>"
```

## Using PowerShell

### Generate Token (PowerShell)

```powershell
$body = @{
    userId = "user-123"
    username = "john.doe"
    role = "Admin"
} | ConvertTo-Json

$response = Invoke-RestMethod -Uri "http://localhost:5000/api/v1/auth/token" `
    -Method Post `
    -Body $body `
    -ContentType "application/json"

$token = $response.token
Write-Host "Token: $token"
```

### Create Property (PowerShell)

```powershell
$headers = @{
    Authorization = "Bearer $token"
}

$body = @{
    name = "Penthouse Suite"
    address = "100 Skyline Tower"
    price = 1200000
    codeInternal = "PENT-001"
    year = 2024
    idOwner = "owner-1"
} | ConvertTo-Json

$response = Invoke-RestMethod -Uri "http://localhost:5000/api/v1/properties" `
    -Method Post `
    -Headers $headers `
    -Body $body `
    -ContentType "application/json"

Write-Host "Created Property ID: $($response.id)"
```

## Swagger UI

Access interactive API documentation at:
```
http://localhost:5000
```

1. Click **Authorize** button
2. Enter: `Bearer <your-token>`
3. Click **Authorize**
4. Try out endpoints interactively

## Postman Collection

Import this collection structure into Postman:

```json
{
  "info": {
    "name": "Real Estate API",
    "schema": "https://schema.getpostman.com/json/collection/v2.1.0/collection.json"
  },
  "auth": {
    "type": "bearer",
    "bearer": [
      {
        "key": "token",
        "value": "{{jwt_token}}",
        "type": "string"
      }
    ]
  },
  "variable": [
    {
      "key": "base_url",
      "value": "http://localhost:5000/api/v1"
    },
    {
      "key": "jwt_token",
      "value": ""
    }
  ]
}
```

---

**Tip:** Use the `/api/v1/auth/token` endpoint to generate test tokens with different roles for testing authorization.
