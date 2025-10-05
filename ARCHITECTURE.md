# Architecture Documentation

## Overview

This Real Estate API implements a **Clean Architecture** combined with **Hexagonal (Ports & Adapters)** pattern and **CQRS** using MediatR. The architecture ensures:

- **Separation of Concerns**: Each layer has a distinct responsibility
- **Testability**: Business logic isolated from infrastructure
- **Maintainability**: Changes in one layer don't affect others
- **Flexibility**: Easy to swap implementations (e.g., database providers)

## Layers

### 1. Domain Layer (`RealEstate.Domain`)

**Purpose**: Core business logic and rules

**Contains**:
- **Entities**: `Property`, `Owner`, `PropertyImage`, `PropertyTrace`
- **Value Objects**: Immutable objects representing domain concepts
- **Domain Events**: `PropertyCreatedEvent`, `PropertyPriceChangedEvent`
- **Business Rules**: Validation logic (e.g., price cannot be negative)

**Dependencies**: None (pure domain logic)

**Key Principles**:
- Rich domain models with behavior
- Encapsulation of business rules
- No infrastructure dependencies

```csharp
// Example: Property entity with business rules
public class Property : BaseEntity<string>
{
    public void UpdatePrice(decimal newPrice)
    {
        if (newPrice < 0)
            throw new ArgumentException("Price cannot be negative");
        
        Price = newPrice;
        MarkAsUpdated();
    }
}
```

### 2. Application Layer (`RealEstate.Application`)

**Purpose**: Application logic and use cases

**Contains**:
- **CQRS Handlers**: Commands (write) and Queries (read)
- **DTOs**: Data Transfer Objects for API responses
- **Validators**: FluentValidation rules
- **Ports (Interfaces)**: Abstractions for infrastructure
  - Inbound: `IGetPropertiesQuery`, `ICreatePropertyCommand`
  - Outbound: `IPropertyRepository`, `IFileStoragePort`
- **Behaviors**: Cross-cutting concerns (validation pipeline)

**Dependencies**: Domain layer only

**Key Principles**:
- Use cases orchestrate domain logic
- No direct infrastructure dependencies
- Dependency Inversion Principle (depends on abstractions)

```csharp
// Example: CQRS Command Handler
public class CreatePropertyCommandHandler : IRequestHandler<CreatePropertyCommand, Result<string>>
{
    private readonly IPropertyWriteRepository _repository;
    private readonly IUnitOfWork _unitOfWork;
    
    public async Task<Result<string>> Handle(CreatePropertyCommand request, CancellationToken ct)
    {
        var property = new Property(...);
        await _repository.AddAsync(property, ct);
        await _unitOfWork.SaveChangesAsync(ct);
        return Result.Success(property.Id);
    }
}
```

### 3. Infrastructure Layer

#### 3a. Infrastructure.Mongo (`RealEstate.Infrastructure.Mongo`)

**Purpose**: MongoDB-specific implementations

**Contains**:
- **DbContext**: EF Core MongoDB context
- **Repositories**: Concrete implementations of repository interfaces
- **Entity Configurations**: MongoDB mappings

**Dependencies**: Application, Domain

**Key Principles**:
- Implements Application layer ports
- Can be swapped for SQL Server, PostgreSQL, etc.
- No business logic

```csharp
// Example: Repository implementation
public class PropertyReadRepository : IPropertyReadRepository
{
    private readonly RealEstateDbContext _context;
    
    public async Task<Property?> GetByIdAsync(string id, CancellationToken ct)
    {
        return await _context.Properties
            .FirstOrDefaultAsync(p => p.Id == id && !p.IsDeleted, ct);
    }
}
```

#### 3b. Infrastructure.Shared (`RealEstate.Infrastructure.Shared`)

**Purpose**: Cross-cutting infrastructure concerns

**Contains**:
- **Services**: `DateTimeProvider`, `CurrentUserProvider`, `FileStorageService`
- **Audit Logging**: `AuditLogService`

**Dependencies**: Application

### 4. API Layer (`RealEstate.API`)

**Purpose**: HTTP API and presentation

**Contains**:
- **Controllers**: REST endpoints
- **Middleware**: Exception handling, security headers
- **Configuration**: Startup, DI registration
- **Swagger**: API documentation

**Dependencies**: Application, Infrastructure layers

**Key Principles**:
- Thin controllers (delegate to MediatR)
- Middleware for cross-cutting concerns
- API versioning support

```csharp
// Example: Thin controller
[HttpPost]
public async Task<IActionResult> CreateProperty([FromBody] CreatePropertyCommand command, CancellationToken ct)
{
    var result = await _mediator.Send(command, ct);
    return result.IsSuccess 
        ? CreatedAtAction(nameof(GetPropertyById), new { id = result.Value }, new { id = result.Value })
        : BadRequest(new { message = result.Error });
}
```

## Design Patterns

### CQRS (Command Query Responsibility Segregation)

**Commands** (Write operations):
- `CreatePropertyCommand`
- `UpdatePropertyCommand`
- `DeletePropertyCommand`

**Queries** (Read operations):
- `GetPropertiesQuery`
- `GetPropertyByIdQuery`

**Benefits**:
- Optimized read/write models
- Scalability (can scale reads/writes independently)
- Clear separation of intent

### Repository Pattern

**Interfaces** (Application layer):
```csharp
public interface IPropertyReadRepository
{
    Task<Property?> GetByIdAsync(string id, CancellationToken ct);
    Task<PagedResult<Property>> GetPropertiesAsync(...);
}

public interface IPropertyWriteRepository
{
    Task<Property> AddAsync(Property property, CancellationToken ct);
    Task UpdateAsync(Property property, CancellationToken ct);
}
```

**Benefits**:
- Abstraction over data access
- Easy to mock for testing
- Swap implementations without changing business logic

### Unit of Work

```csharp
public interface IUnitOfWork
{
    Task<int> SaveChangesAsync(CancellationToken ct);
    Task BeginTransactionAsync(CancellationToken ct);
    Task CommitTransactionAsync(CancellationToken ct);
}
```

**Benefits**:
- Transaction management
- Ensures consistency across multiple operations

### Mediator Pattern (MediatR)

**Request → Handler → Response**

```csharp
// Request
public record GetPropertyByIdQuery(string Id) : IRequest<PropertyDetailDto?>;

// Handler
public class GetPropertyByIdQueryHandler : IRequestHandler<GetPropertyByIdQuery, PropertyDetailDto?>
{
    public async Task<PropertyDetailDto?> Handle(GetPropertyByIdQuery request, CancellationToken ct)
    {
        // Implementation
    }
}

// Usage in controller
var result = await _mediator.Send(new GetPropertyByIdQuery(id), ct);
```

**Benefits**:
- Decoupled request/response
- Single Responsibility Principle
- Easy to add cross-cutting concerns (pipelines)

## Dependency Flow

```
API → Application → Domain
  ↓
Infrastructure → Application
```

**Key Rule**: Dependencies point inward. Domain has no dependencies.

## Database Agnostic Design

The architecture supports swapping databases:

### Current: MongoDB

```csharp
builder.Services.AddMongoInfrastructure(configuration);
```

### Future: SQL Server

1. Create `RealEstate.Infrastructure.SqlServer` project
2. Implement same repository interfaces
3. Register:

```csharp
var provider = configuration["DatabaseProvider"];
if (provider == "SqlServer")
    builder.Services.AddSqlServerInfrastructure(configuration);
else
    builder.Services.AddMongoInfrastructure(configuration);
```

**No changes needed in Domain or Application layers!**

## Security Architecture

### Authentication: JWT Bearer

```
Client → API (with JWT token)
  ↓
JWT Middleware validates token
  ↓
Claims extracted (UserId, Roles)
  ↓
CurrentUserProvider provides user context
  ↓
Authorization policies check roles
  ↓
Handler executes with user context
```

### Authorization Policies

- **Read**: Viewer, Editor, Admin
- **Write**: Editor, Admin
- **Admin**: Admin only

### Audit Logging

All write operations logged:
```json
{
  "timestamp": "2024-01-01T12:00:00Z",
  "action": "CREATE",
  "entityType": "Property",
  "entityId": "prop-123",
  "userId": "user-456",
  "changes": { ... }
}
```

## Testing Strategy

### Unit Tests

- **Domain Tests**: Entity behavior, business rules
- **Application Tests**: Handler logic, validators

```csharp
[Test]
public void UpdatePrice_WithNegativePrice_ShouldThrowException()
{
    var property = new Property(...);
    Action act = () => property.UpdatePrice(-100);
    act.Should().Throw<ArgumentException>();
}
```

### Integration Tests

- **API Tests**: End-to-end HTTP requests
- Uses `WebApplicationFactory`
- Test database (MongoDB in-memory or container)

```csharp
[Test]
public async Task GetProperties_WithAuth_ShouldReturnOk()
{
    var response = await _client.GetAsync("/api/v1/properties");
    response.StatusCode.Should().Be(HttpStatusCode.OK);
}
```

## Performance Optimizations

1. **Indexes**: MongoDB indexes on frequently queried fields
2. **Pagination**: Server-side pagination for large datasets
3. **Async/Await**: Non-blocking I/O throughout
4. **Caching**: Optional `IMemoryCache` for read queries
5. **Projection**: DTOs prevent over-fetching

## Scalability Considerations

- **Horizontal Scaling**: Stateless API (can run multiple instances)
- **Database Scaling**: MongoDB supports sharding
- **CQRS**: Read/write models can scale independently
- **Rate Limiting**: Prevents abuse and ensures fair usage

## Monitoring & Observability

- **Health Checks**: `/health`, `/health/ready`
- **Structured Logging**: Serilog with JSON output
- **Audit Logs**: Track all write operations
- **Correlation IDs**: Track requests across services (future)

## Future Enhancements

1. **Event Sourcing**: Store domain events for audit trail
2. **Message Queue**: Async processing with RabbitMQ/Azure Service Bus
3. **Caching Layer**: Redis for distributed caching
4. **API Gateway**: Centralized routing, auth, rate limiting
5. **Microservices**: Split into Property, Owner, Trace services

---

This architecture provides a solid foundation for a production-grade application that's maintainable, testable, and scalable.
