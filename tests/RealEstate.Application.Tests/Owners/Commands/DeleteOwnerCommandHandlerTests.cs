using FluentAssertions;
using MediatR;
using NSubstitute;
using NUnit.Framework;
using RealEstate.Application.Common.Interfaces.Persistence;
using RealEstate.Application.Owners.Commands;
using RealEstate.Domain.Entities;

namespace RealEstate.Application.Tests.Owners.Commands;

[TestFixture]
public class DeleteOwnerCommandHandlerTests
{
    private IOwnerReadRepository _readRepository = null!;
    private IOwnerWriteRepository _writeRepository = null!;
    private IPropertyReadRepository _propertyRepository = null!;
    private IUnitOfWork _unitOfWork = null!;
    private DeleteOwnerCommandHandler _handler = null!;

    [SetUp]
    public void SetUp()
    {
        _readRepository = Substitute.For<IOwnerReadRepository>();
        _writeRepository = Substitute.For<IOwnerWriteRepository>();
        _propertyRepository = Substitute.For<IPropertyReadRepository>();
        _unitOfWork = Substitute.For<IUnitOfWork>();

        _handler = new DeleteOwnerCommandHandler(
            _readRepository,
            _writeRepository,
            _propertyRepository,
            _unitOfWork);
    }

    [Test]
    public async Task Handle_WithValidOwner_ShouldDeleteOwner()
    {
        // Arrange
        var ownerId = "owner-1";
        var owner = new Owner(ownerId, "John Doe", "123 Main St", DateTime.Now, "photo.jpg");
        var command = new DeleteOwnerCommand(ownerId);

        _readRepository.GetByIdAsync(ownerId, Arg.Any<CancellationToken>())
            .Returns(owner);
        _propertyRepository.OwnerHasPropertiesAsync(ownerId, Arg.Any<CancellationToken>())
            .Returns(false);

        // Act
        var result = await _handler.Handle(command, CancellationToken.None);

        // Assert
        result.IsSuccess.Should().BeTrue();
        await _writeRepository.Received(1)
            .DeleteAsync(owner, Arg.Any<CancellationToken>());
        await _unitOfWork.Received(1)
            .SaveChangesAsync(Arg.Any<CancellationToken>());
    }

    [Test]
    public async Task Handle_WithNonExistentOwner_ShouldReturnFailure()
    {
        // Arrange
        var command = new DeleteOwnerCommand("owner-999");

        _readRepository.GetByIdAsync("owner-999", Arg.Any<CancellationToken>())
            .Returns((Owner?)null);

        // Act
        var result = await _handler.Handle(command, CancellationToken.None);

        // Assert
        result.IsFailure.Should().BeTrue();
        result.Error.Should().Be("Owner not found");
        await _writeRepository.DidNotReceive()
            .DeleteAsync(Arg.Any<Owner>(), Arg.Any<CancellationToken>());
    }

    [Test]
    public async Task Handle_WithOwnerHavingProperties_ShouldReturnFailure()
    {
        // Arrange
        var ownerId = "owner-1";
        var owner = new Owner(ownerId, "John Doe", "123 Main St", DateTime.Now, "photo.jpg");
        var command = new DeleteOwnerCommand(ownerId);

        _readRepository.GetByIdAsync(ownerId, Arg.Any<CancellationToken>())
            .Returns(owner);
        _propertyRepository.OwnerHasPropertiesAsync(ownerId, Arg.Any<CancellationToken>())
            .Returns(true);

        // Act
        var result = await _handler.Handle(command, CancellationToken.None);

        // Assert
        result.IsFailure.Should().BeTrue();
        result.Error.Should().Be("Cannot delete owner with existing properties");
        await _writeRepository.DidNotReceive()
            .DeleteAsync(Arg.Any<Owner>(), Arg.Any<CancellationToken>());
    }
}
