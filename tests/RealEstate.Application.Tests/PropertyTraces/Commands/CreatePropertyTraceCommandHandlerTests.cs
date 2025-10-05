using FluentAssertions;
using NSubstitute;
using NUnit.Framework;
using RealEstate.Application.Common.Interfaces.Persistence;
using RealEstate.Application.Common.Interfaces.Services;
using RealEstate.Application.PropertyTraces.Commands.CreatePropertyTrace;
using RealEstate.Domain.Entities;

namespace RealEstate.Application.Tests.PropertyTraces.Commands;

[TestFixture]
public class CreatePropertyTraceCommandHandlerTests
{
    private IPropertyTraceWriteRepository _propertyTraceRepository = null!;
    private IPropertyReadRepository _propertyRepository = null!;
    private IUnitOfWork _unitOfWork = null!;
    private CreatePropertyTraceCommandHandler _handler = null!;

    [SetUp]
    public void SetUp()
    {
        _propertyTraceRepository = Substitute.For<IPropertyTraceWriteRepository>();
        _propertyRepository = Substitute.For<IPropertyReadRepository>();
        _unitOfWork = Substitute.For<IUnitOfWork>();
        
        _handler = new CreatePropertyTraceCommandHandler(
            _propertyTraceRepository,
            _propertyRepository,
            _unitOfWork);
    }

    [Test]
    public async Task Handle_WithValidCommand_ShouldCreatePropertyTrace()
    {
        // Arrange
        var property = new Property("property-1", "Test Property", "Address", 100000m, "CODE-1", 2020, "owner-1");
        
        var command = new CreatePropertyTraceCommand(
            "property-1",
            new DateTime(2024, 6, 15),
            "Sale to John Doe",
            250000m,
            5000m);

        _propertyRepository.GetByIdAsync("property-1", Arg.Any<CancellationToken>())
            .Returns(property);

        _propertyTraceRepository.AddAsync(Arg.Any<PropertyTrace>(), Arg.Any<CancellationToken>())
            .Returns(args => args.Arg<PropertyTrace>());

        // Act
        var result = await _handler.Handle(command, CancellationToken.None);

        // Assert
        result.IsSuccess.Should().BeTrue();
        result.Value.Should().NotBeNullOrEmpty();

        await _propertyTraceRepository.Received(1)
            .AddAsync(Arg.Is<PropertyTrace>(pt =>
                pt.Name == "Sale to John Doe" &&
                pt.Value == 250000m &&
                pt.Tax == 5000m), Arg.Any<CancellationToken>());
        await _unitOfWork.Received(1)
            .SaveChangesAsync(Arg.Any<CancellationToken>());
    }

    [Test]
    public async Task Handle_WithNonExistentProperty_ShouldReturnFailure()
    {
        // Arrange
        var command = new CreatePropertyTraceCommand(
            "property-999",
            new DateTime(2024, 6, 15),
            "Sale",
            250000m,
            5000m);

        _propertyRepository.GetByIdAsync("property-999", Arg.Any<CancellationToken>())
            .Returns((Property?)null);

        // Act
        var result = await _handler.Handle(command, CancellationToken.None);

        // Assert
        result.IsFailure.Should().BeTrue();
        result.Error.Should().Be("Property not found");

        await _propertyTraceRepository.DidNotReceive()
            .AddAsync(Arg.Any<PropertyTrace>(), Arg.Any<CancellationToken>());
    }

    [Test]
    public async Task Handle_ShouldAssociateTraceWithProperty()
    {
        // Arrange
        var propertyId = "property-123";
        var property = new Property(propertyId, "Test Property", "Address", 100000m, "CODE-1", 2020, "owner-1");
        
        var command = new CreatePropertyTraceCommand(
            propertyId,
            new DateTime(2024, 6, 15),
            "Sale",
            250000m,
            5000m);

        _propertyRepository.GetByIdAsync(propertyId, Arg.Any<CancellationToken>())
            .Returns(property);

        _propertyTraceRepository.AddAsync(Arg.Any<PropertyTrace>(), Arg.Any<CancellationToken>())
            .Returns(args => args.Arg<PropertyTrace>());

        // Act
        var result = await _handler.Handle(command, CancellationToken.None);

        // Assert
        result.IsSuccess.Should().BeTrue();
        await _propertyTraceRepository.Received(1)
            .AddAsync(Arg.Is<PropertyTrace>(pt => pt.IdProperty == propertyId), Arg.Any<CancellationToken>());
    }
}
