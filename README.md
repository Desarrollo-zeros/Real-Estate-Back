# Real Estate API

A production-grade real estate management API built with .NET 9, implementing Clean Architecture, Hexagonal (Ports & Adapters) pattern, CQRS with MediatR, and DDD-lite principles.

## 🏗️ Architecture

This solution follows a multi-layered architecture designed for maintainability, testability, and scalability:

```
┌─────────────────────────────────────────────────────────┐
│                      API Layer                          │
│  (Controllers, Middleware, Auth, Swagger)               │
└─────────────────────────────────────────────────────────┘
                          ↓
┌─────────────────────────────────────────────────────────┐
│                  Application Layer                      │
│  (CQRS Handlers, DTOs, Validators, Ports/Interfaces)    │
└─────────────────────────────────────────────────────────┘
                          ↓
┌─────────────────────────────────────────────────────────┐
│                   Domain Layer                          │
│  (Entities, Value Objects, Domain Events, Business Rules)│
└─────────────────────────────────────────────────────────┘
                          ↑
┌─────────────────────────────────────────────────────────┐
│              Infrastructure Layer                       │
│  (MongoDB/EF Core, File Storage, Services, Providers)   │
└─────────────────────────────────────────────────────────┘
```

### Key Architectural Patterns

- **Clean Architecture**: Clear separation of concerns with dependency inversion
- **Hexagonal Architecture (Ports & Adapters)**: Business logic isolated from external concerns
- **CQRS**: Separate read and write operations for optimal performance
- **Repository Pattern**: Abstraction over data access
- **Unit of Work**: Transaction management
- **Mediator Pattern**: Decoupled request/response handling

## 🚀 Features

### Core Functionality
- ✅ Property management (CRUD operations)
- ✅ Owner management
- ✅ Property images with single-enabled constraint
- ✅ Property sales traces/history
- ✅ Advanced filtering, pagination, and sorting
- ✅ Server-side validation with FluentValidation

### Security
- ✅ JWT Bearer authentication
- ✅ Role-based authorization (Admin, Editor, Viewer)
- ✅ Rate limiting (fixed-window)
- ✅ CORS configuration
- ✅ Security headers (CSP, X-Frame-Options, etc.)
- ✅ HTTPS redirection & HSTS
- ✅ Centralized exception handling
- ✅ Audit logging for write operations

### Quality & Performance
- ✅ MongoDB indexes for optimized queries
- ✅ Async/await throughout
- ✅ Cancellation token support
- ✅ Health checks (/health, /health/ready)
- ✅ Structured logging with Serilog
- ✅ AutoMapper for DTO mapping
- ✅ Comprehensive unit & integration tests

### Developer Experience
- ✅ Swagger/OpenAPI with JWT support
- ✅ Docker Compose for local development
- ✅ EditorConfig & code analyzers
- ✅ Nullable reference types
- ✅ Database-agnostic design (swap MongoDB for SQL easily)

## 📋 Prerequisites

- [.NET 9 SDK](https://dotnet.microsoft.com/download/dotnet/9.0)
- [Docker Desktop](https://www.docker.com/products/docker-desktop)
- [MongoDB](https://www.mongodb.com/try/download/community) (or use Docker)

## 🏃 Getting Started

### Option 1: Docker (Fastest) 🐳

Run everything with a single command:

```bash
docker-compose up -d --build
```

This starts:
- **MongoDB** on `localhost:27017`
- **Mongo Express** on `http://localhost:8082` (admin/admin123)
- **API** on `http://localhost:5000` and `https://localhost:5001`

📖 **See [DOCKER.md](DOCKER.md) for detailed Docker documentation**

---

### Option 2: Local Development

#### 1. Clone the Repository

```bash
git clone <repository-url>
cd back
```

#### 2. Start MongoDB with Docker

```bash
docker-compose up -d mongodb mongo-express
```

This starts:
- **MongoDB** on `localhost:27017`
- **Mongo Express** (web UI) on `http://localhost:8082`
  - Username: `admin`
  - Password: `admin123`

#### 3. Run the API

##### Option A: Using PowerShell Script (Recommended)

```powershell
.\scripts\dev.ps1
```

#### Option B: Manual

```bash
cd src/RealEstate.API
dotnet run
```

The API will be available at:
- **HTTP**: `http://localhost:5000`
- **HTTPS**: `https://localhost:5001`
- **Swagger UI**: `http://localhost:5000` (root)

### 4. Run with Docker (Full Stack)

```bash
docker-compose up --build
```

## 🧪 Running Tests

### All Tests

```bash
dotnet test
```

### Specific Test Project

```bash
dotnet test tests/RealEstate.Domain.Tests
dotnet test tests/RealEstate.Application.Tests
dotnet test tests/RealEstate.API.Tests
```

### With Coverage

```bash
dotnet test /p:CollectCoverage=true /p:CoverletOutputFormat=opencover
```

## 📚 API Documentation

### Authentication

The API uses JWT Bearer tokens. To authenticate:

1. Obtain a JWT token (you'll need to implement a login endpoint or use a test token)
2. Add the token to requests:
   ```
   Authorization: Bearer <your-token>
   ```

### Roles & Permissions

| Role   | Permissions                          |
|--------|--------------------------------------|
| Viewer | Read properties, owners, traces      |
| Editor | Viewer + Create/Update properties    |
| Admin  | Editor + Delete properties           |

### Key Endpoints

#### Properties

```http
GET    /api/v1/properties?name=&address=&minPrice=&maxPrice=&page=1&pageSize=10
GET    /api/v1/properties/{id}
POST   /api/v1/properties
PUT    /api/v1/properties/{id}
DELETE /api/v1/properties/{id}
POST   /api/v1/properties/{id}/images
DELETE /api/v1/properties/{id}/images/{imageId}
```

#### Owners

```http
GET    /api/v1/owners/{id}
```

#### Property Traces

```http
GET    /api/v1/properties/{id}/traces
```

### Example Requests

#### Create Property

```json
POST /api/v1/properties
Content-Type: application/json
Authorization: Bearer <token>

{
  "name": "Luxury Beach Villa",
  "address": "123 Ocean Drive, Miami",
  "price": 1500000,
  "codeInternal": "BEACH-001",
  "year": 2023,
  "idOwner": "owner-id-here"
}
```

#### Get Properties with Filters

```http
GET /api/v1/properties?minPrice=100000&maxPrice=500000&sortBy=price&sortDescending=true&page=1&pageSize=20
```

## 🔧 Configuration

### appsettings.json

Key configuration sections:

```json
{
  "ConnectionStrings": {
    "MongoDb": "mongodb://localhost:27017"
  },
  "JwtSettings": {
    "SecretKey": "your-secret-key-min-32-chars",
    "Issuer": "RealEstateAPI",
    "Audience": "RealEstateClient",
    "ExpirationMinutes": 60
  },
  "Cors": {
    "AllowedOrigins": ["http://localhost:3000"]
  },
  "IpRateLimiting": {
    "GeneralRules": [
      { "Endpoint": "*", "Period": "1m", "Limit": 60 }
    ]
  }
}
```

### Environment Variables

For production, use environment variables or user secrets:

```bash
dotnet user-secrets set "JwtSettings:SecretKey" "your-production-secret-key"
dotnet user-secrets set "ConnectionStrings:MongoDb" "mongodb://user:pass@host:27017"
```

## 🔄 Switching Database Providers

The architecture supports swapping MongoDB for other databases:

### Current: MongoDB (Default)

```csharp
// In Program.cs
builder.Services.AddMongoInfrastructure(builder.Configuration);
```

### Future: SQL Server / PostgreSQL / MySQL

1. Create new infrastructure project (e.g., `RealEstate.Infrastructure.SqlServer`)
2. Implement the same repository interfaces using EF Core
3. Register in `Program.cs`:

```csharp
var provider = builder.Configuration["DatabaseProvider"];
if (provider == "SqlServer")
    builder.Services.AddSqlServerInfrastructure(builder.Configuration);
else if (provider == "Mongo")
    builder.Services.AddMongoInfrastructure(builder.Configuration);
```

No changes needed in Domain or Application layers!

## 📁 Project Structure

```
back/
├── src/
│   ├── RealEstate.Domain/              # Entities, Value Objects, Domain Events
│   ├── RealEstate.Application/         # CQRS, DTOs, Validators, Ports
│   ├── RealEstate.Infrastructure.Mongo/# MongoDB implementation
│   ├── RealEstate.Infrastructure.Shared/# Cross-cutting concerns
│   └── RealEstate.API/                 # Controllers, Middleware, Startup
├── tests/
│   ├── RealEstate.Domain.Tests/        # Domain unit tests
│   ├── RealEstate.Application.Tests/   # Application unit tests
│   └── RealEstate.API.Tests/           # Integration tests
├── scripts/
│   ├── dev.ps1                         # Development startup script
│   └── seed-data.ps1                   # Sample data seeding
├── docker-compose.yml                  # Docker orchestration
├── Dockerfile                          # API container definition
└── README.md
```

## 🛡️ Security Best Practices

- ✅ Secrets stored in environment variables/user secrets
- ✅ No sensitive data in repository
- ✅ HTTPS enforced in production
- ✅ Security headers middleware
- ✅ Rate limiting to prevent abuse
- ✅ Input validation on all endpoints
- ✅ Exception details hidden in production
- ✅ Audit logging for accountability

## 📊 Health Checks

- **Liveness**: `GET /health` - Basic health check
- **Readiness**: `GET /health/ready` - Checks MongoDB connection

## 📝 Logging

Logs are written to:
- **Console**: All environments
- **File**: `logs/realestate-{Date}.txt` (rolling daily)

Log levels configurable in `appsettings.json`.

## 🤝 Contributing

1. Follow the existing architecture patterns
2. Write tests for new features
3. Ensure code passes analyzers (treat warnings as errors)
4. Update documentation for API changes

## 📄 License
This project is part of the Real Estate Management System.


## 🆘 Support

For issues or questions:
- Create an issue in the repository
- Contact: support@realestate.com

---

**Built with ❤️ using .NET 9, Clean Architecture, and best practices**
