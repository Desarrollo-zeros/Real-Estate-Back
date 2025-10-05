using FluentAssertions;
using NSubstitute;
using NUnit.Framework;
using RealEstate.Application.Common.Interfaces.Persistence;
using RealEstate.Application.Common.Interfaces.Services;
using RealEstate.Application.Properties.Commands.CreateProperty;
using RealEstate.Domain.Entities;

namespace RealEstate.Application.Tests.Properties.Commands;

[TestFixture]
public class CreatePropertyCommandHandlerTests
{
    private IPropertyWriteRepository _propertyWriteRepository = null!;
    private IOwnerRepository _ownerRepository = null!;
    private IUnitOfWork _unitOfWork = null!;
    private IAuditLogService _auditLogService = null!;
    private ICurrentUserProvider _currentUserProvider = null!;
    private CreatePropertyCommandHandler _handler = null!;

    [SetUp]
    public void SetUp()
    {
        _propertyWriteRepository = Substitute.For<IPropertyWriteRepository>();
        _ownerRepository = Substitute.For<IOwnerRepository>();
        _unitOfWork = Substitute.For<IUnitOfWork>();
        _auditLogService = Substitute.For<IAuditLogService>();
        _currentUserProvider = Substitute.For<ICurrentUserProvider>();

        _handler = new CreatePropertyCommandHandler(
            _propertyWriteRepository,
            _ownerRepository,
            _unitOfWork,
            _auditLogService,
            _currentUserProvider);
    }

    [Test]
    public async Task Handle_WithValidCommand_ShouldCreateProperty()
    {
        // Arrange
        var command = new CreatePropertyCommand(
            "Luxury Villa",
            "123 Main St",
            500000m,
            "LUX-001",
            2023,
            "owner-1");

        _ownerRepository.ExistsAsync("owner-1", Arg.Any<CancellationToken>())
            .Returns(true);

        _propertyWriteRepository.AddAsync(Arg.Any<Property>(), Arg.Any<CancellationToken>())
            .Returns(args => args.Arg<Property>());

        // Act
        var result = await _handler.Handle(command, CancellationToken.None);

        // Assert
        result.IsSuccess.Should().BeTrue();
        result.Value.Should().NotBeNullOrEmpty();

        await _propertyWriteRepository.Received(1)
            .AddAsync(Arg.Any<Property>(), Arg.Any<CancellationToken>());
        await _unitOfWork.Received(1)
            .SaveChangesAsync(Arg.Any<CancellationToken>());
        await _auditLogService.Received(1)
            .LogAsync("CREATE", "Property", Arg.Any<string>(), Arg.Any<string?>(), Arg.Any<object?>(), Arg.Any<CancellationToken>());
    }

    [Test]
    public async Task Handle_WithNonExistentOwner_ShouldReturnFailure()
    {
        // Arrange
        var command = new CreatePropertyCommand(
            "Luxury Villa",
            "123 Main St",
            500000m,
            "LUX-001",
            2023,
            "owner-999");

        _ownerRepository.ExistsAsync("owner-999", Arg.Any<CancellationToken>())
            .Returns(false);

        // Act
        var result = await _handler.Handle(command, CancellationToken.None);

        // Assert
        result.IsFailure.Should().BeTrue();
        result.Error.Should().Be("Owner not found");

        await _propertyWriteRepository.DidNotReceive()
            .AddAsync(Arg.Any<Property>(), Arg.Any<CancellationToken>());
    }
}
