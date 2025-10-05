using FluentAssertions;
using NSubstitute;
using NUnit.Framework;
using RealEstate.Application.Common.Interfaces.Persistence;
using RealEstate.Application.Common.Interfaces.Services;
using RealEstate.Application.Properties.Commands.DeleteProperty;
using RealEstate.Domain.Entities;

namespace RealEstate.Application.Tests.Properties.Commands;

[TestFixture]
public class DeletePropertyCommandHandlerTests
{
    private IPropertyReadRepository _propertyReadRepository = null!;
    private IPropertyWriteRepository _propertyWriteRepository = null!;
    private IUnitOfWork _unitOfWork = null!;
    private IAuditLogService _auditLogService = null!;
    private ICurrentUserProvider _currentUserProvider = null!;
    private DeletePropertyCommandHandler _handler = null!;

    [SetUp]
    public void SetUp()
    {
        _propertyReadRepository = Substitute.For<IPropertyReadRepository>();
        _propertyWriteRepository = Substitute.For<IPropertyWriteRepository>();
        _unitOfWork = Substitute.For<IUnitOfWork>();
        _auditLogService = Substitute.For<IAuditLogService>();
        _currentUserProvider = Substitute.For<ICurrentUserProvider>();

        _handler = new DeletePropertyCommandHandler(
            _propertyReadRepository,
            _propertyWriteRepository,
            _unitOfWork,
            _auditLogService,
            _currentUserProvider);
    }

    [Test]
    public async Task Handle_WithExistingProperty_ShouldDeleteProperty()
    {
        // Arrange
        var propertyId = "prop-1";
        var property = new Property(propertyId, "Name", "Address", 100000m, "CODE", 2020, "owner-1");
        var command = new DeletePropertyCommand(propertyId);

        _propertyReadRepository.GetByIdAsync(propertyId, Arg.Any<CancellationToken>())
            .Returns(property);
        _currentUserProvider.UserId.Returns("user-123");

        // Act
        var result = await _handler.Handle(command, CancellationToken.None);

        // Assert
        result.IsSuccess.Should().BeTrue();

        await _propertyWriteRepository.Received(1)
            .UpdateAsync(Arg.Any<Property>(), Arg.Any<CancellationToken>());
        await _unitOfWork.Received(1)
            .SaveChangesAsync(Arg.Any<CancellationToken>());
        await _auditLogService.Received(1)
            .LogAsync("DELETE", "Property", propertyId, "user-123", Arg.Any<object?>(), Arg.Any<CancellationToken>());
    }

    [Test]
    public async Task Handle_WithNonExistentProperty_ShouldReturnFailure()
    {
        // Arrange
        var command = new DeletePropertyCommand("prop-999");

        _propertyReadRepository.GetByIdAsync("prop-999", Arg.Any<CancellationToken>())
            .Returns((Property?)null);

        // Act
        var result = await _handler.Handle(command, CancellationToken.None);

        // Assert
        result.IsFailure.Should().BeTrue();
        result.Error.Should().Be("Property not found");

        await _propertyWriteRepository.DidNotReceive()
            .UpdateAsync(Arg.Any<Property>(), Arg.Any<CancellationToken>());
    }
}
