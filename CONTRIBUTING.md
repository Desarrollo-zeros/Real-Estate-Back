# Contributing Guide

Thank you for considering contributing to the Real Estate API project!

## Development Setup

1. **Prerequisites**
   - .NET 9 SDK
   - Docker Desktop
   - Git
   - IDE (Visual Studio 2022, VS Code, or Rider)

2. **Clone and Setup**
   ```bash
   git clone <repository-url>
   cd back
   dotnet restore
   ```

3. **Start Dependencies**
   ```bash
   docker-compose up -d mongodb mongo-express
   ```

4. **Run the API**
   ```bash
   cd src/RealEstate.API
   dotnet run
   ```

## Code Standards

### Architecture Principles

1. **Follow Clean Architecture**
   - Domain layer has no dependencies
   - Application layer depends only on Domain
   - Infrastructure implements Application interfaces
   - API orchestrates everything

2. **SOLID Principles**
   - Single Responsibility
   - Open/Closed
   - Liskov Substitution
   - Interface Segregation
   - Dependency Inversion

3. **DDD-Lite**
   - Rich domain models with behavior
   - Encapsulate business rules in entities
   - Use value objects for immutable concepts

### Coding Conventions

1. **Naming**
   - PascalCase for classes, methods, properties
   - camelCase for parameters, local variables
   - Interfaces start with `I`
   - Private fields start with `_`

2. **Nullable Reference Types**
   - Always use nullable annotations
   - Avoid null returns; use `Result<T>` or `Option<T>`

3. **Async/Await**
   - All I/O operations must be async
   - Include `CancellationToken` parameters
   - Suffix async methods with `Async`

4. **Error Handling**
   - Use `Result<T>` for expected failures
   - Throw exceptions only for unexpected errors
   - Never swallow exceptions

### Code Style

The project uses `.editorconfig` for consistent formatting:

```csharp
// Good
public async Task<Result<Property>> CreatePropertyAsync(
    CreatePropertyCommand command,
    CancellationToken cancellationToken)
{
    if (command == null)
        return Result.Failure<Property>("Command cannot be null");
    
    var property = new Property(...);
    await _repository.AddAsync(property, cancellationToken);
    return Result.Success(property);
}

// Bad
public Property CreateProperty(CreatePropertyCommand command)
{
    var property = new Property(...);
    _repository.Add(property);
    return property;
}
```

## Testing Requirements

### Unit Tests

1. **Domain Tests**
   - Test all business rules
   - Test entity behavior
   - Use FluentAssertions

   ```csharp
   [Test]
   public void UpdatePrice_WithNegativePrice_ShouldThrowException()
   {
       var property = new Property(...);
       Action act = () => property.UpdatePrice(-100);
       act.Should().Throw<ArgumentException>()
          .WithMessage("*Price cannot be negative*");
   }
   ```

2. **Application Tests**
   - Test handlers with mocked dependencies
   - Test validators
   - Use NSubstitute for mocking

   ```csharp
   [Test]
   public async Task Handle_WithValidCommand_ShouldCreateProperty()
   {
       _ownerRepository.ExistsAsync(Arg.Any<string>(), Arg.Any<CancellationToken>())
           .Returns(true);
       
       var result = await _handler.Handle(command, CancellationToken.None);
       
       result.IsSuccess.Should().BeTrue();
   }
   ```

3. **Coverage**
   - Aim for >80% code coverage
   - Focus on critical business logic

### Integration Tests

1. **API Tests**
   - Test HTTP endpoints
   - Use `WebApplicationFactory`
   - Test authentication/authorization

2. **Database Tests**
   - Use test containers or in-memory database
   - Clean up after each test

## Pull Request Process

1. **Before Submitting**
   - [ ] Code compiles without warnings
   - [ ] All tests pass
   - [ ] New tests added for new features
   - [ ] Code follows style guidelines
   - [ ] Documentation updated

2. **PR Description**
   - Describe what changed and why
   - Reference related issues
   - Include screenshots for UI changes

3. **Review Process**
   - At least one approval required
   - All CI checks must pass
   - Address reviewer feedback

## Commit Messages

Follow conventional commits:

```
feat: add property image upload endpoint
fix: correct price validation in UpdatePropertyCommand
docs: update API examples in README
test: add unit tests for Property entity
refactor: extract validation logic to separate class
chore: update dependencies to latest versions
```

## Adding New Features

### Example: Adding a New Entity

1. **Domain Layer**
   ```csharp
   // src/RealEstate.Domain/Entities/NewEntity.cs
   public class NewEntity : BaseEntity<string>
   {
       // Properties and business logic
   }
   ```

2. **Application Layer**
   ```csharp
   // DTOs
   public record NewEntityDto(...);
   
   // Commands/Queries
   public record CreateNewEntityCommand(...) : IRequest<Result<string>>;
   
   // Handlers
   public class CreateNewEntityCommandHandler : IRequestHandler<...>
   
   // Validators
   public class CreateNewEntityCommandValidator : AbstractValidator<...>
   
   // Repository Interface
   public interface INewEntityRepository { ... }
   ```

3. **Infrastructure Layer**
   ```csharp
   // Repository Implementation
   public class NewEntityRepository : INewEntityRepository { ... }
   
   // DbContext Configuration
   modelBuilder.Entity<NewEntity>().ToCollection("new_entities");
   ```

4. **API Layer**
   ```csharp
   // Controller
   [ApiController]
   [Route("api/v1/[controller]")]
   public class NewEntitiesController : ControllerBase { ... }
   ```

5. **Tests**
   - Domain tests
   - Application tests
   - Integration tests

## Database Migrations

For SQL-based providers (future):

```bash
# Add migration
dotnet ef migrations add MigrationName -p src/RealEstate.Infrastructure.SqlServer

# Update database
dotnet ef database update -p src/RealEstate.Infrastructure.SqlServer
```

For MongoDB:
- No migrations needed
- Schema is flexible
- Add indexes in DbContext configuration

## Documentation

Update documentation when:
- Adding new endpoints → Update `EXAMPLES.md`
- Changing architecture → Update `ARCHITECTURE.md`
- Adding features → Update `README.md`
- API changes → Update Swagger comments

## Performance Guidelines

1. **Database Queries**
   - Use indexes for frequently queried fields
   - Avoid N+1 queries
   - Use pagination for large datasets

2. **Caching**
   - Cache read-heavy data
   - Invalidate cache on updates
   - Use distributed cache for multi-instance deployments

3. **Async Operations**
   - Never block on async code
   - Use `ConfigureAwait(false)` in libraries

## Security Guidelines

1. **Input Validation**
   - Validate all user input
   - Use FluentValidation
   - Sanitize data before storage

2. **Authentication**
   - Never store passwords in plain text
   - Use strong JWT secrets
   - Implement token refresh

3. **Authorization**
   - Check permissions at handler level
   - Use policy-based authorization
   - Log security events

4. **Secrets**
   - Never commit secrets to repository
   - Use user secrets for development
   - Use environment variables for production

## Questions?

- Open an issue for bugs
- Start a discussion for feature requests
- Contact maintainers for architectural questions

Thank you for contributing! 🎉
