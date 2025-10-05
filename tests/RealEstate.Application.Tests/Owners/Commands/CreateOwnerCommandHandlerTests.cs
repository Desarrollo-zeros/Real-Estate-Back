using FluentAssertions;
using NSubstitute;
using NUnit.Framework;
using RealEstate.Application.Common.Interfaces.Persistence;
using RealEstate.Application.Common.Interfaces.Services;
using RealEstate.Application.Owners.Commands;
using RealEstate.Domain.Entities;

namespace RealEstate.Application.Tests.Owners.Commands;

[TestFixture]
public class CreateOwnerCommandHandlerTests
{
    private IOwnerWriteRepository _ownerRepository = null!;
    private IUnitOfWork _unitOfWork = null!;
    private IFileStorageService _fileStorageService = null!;
    private CreateOwnerCommandHandler _handler = null!;

    [SetUp]
    public void SetUp()
    {
        _ownerRepository = Substitute.For<IOwnerWriteRepository>();
        _unitOfWork = Substitute.For<IUnitOfWork>();
        _fileStorageService = Substitute.For<IFileStorageService>();

        // Mock file storage to return a URL
        _fileStorageService.SaveFileAsync(Arg.Any<string>(), Arg.Any<string>(), Arg.Any<CancellationToken>())
            .Returns(args => Task.FromResult($"/uploads/owners/{Guid.NewGuid()}.jpg"));

        _handler = new CreateOwnerCommandHandler(
            _ownerRepository,
            _unitOfWork,
            _fileStorageService);
    }

    [Test]
    public async Task Handle_WithValidCommand_ShouldCreateOwner()
    {
        // Arrange
        var command = new CreateOwnerCommand(
            "John Doe",
            "123 Main St",
            new DateTime(1990, 5, 15),
            "photo.jpg");

        _ownerRepository.AddAsync(Arg.Any<Owner>(), Arg.Any<CancellationToken>())
            .Returns(args => args.Arg<Owner>());

        // Act
        var result = await _handler.Handle(command, CancellationToken.None);

        // Assert
        result.Value.Should().NotBeNullOrEmpty();

        await _ownerRepository.Received(1)
            .AddAsync(Arg.Is<Owner>(o =>
                o.Name == "John Doe" &&
                o.Address == "123 Main St"), Arg.Any<CancellationToken>());
        await _unitOfWork.Received(1)
            .SaveChangesAsync(Arg.Any<CancellationToken>());
    }

    [Test]
    public async Task Handle_ShouldGenerateUniqueId()
    {
        // Arrange
        var command = new CreateOwnerCommand(
            "John Doe",
            "123 Main St",
            new DateTime(1990, 5, 15),
            "photo.jpg");

        Owner? capturedOwner = null;
        _ownerRepository.AddAsync(Arg.Any<Owner>(), Arg.Any<CancellationToken>())
            .Returns(args =>
            {
                capturedOwner = args.Arg<Owner>();
                return capturedOwner;
            });

        // Act
        await _handler.Handle(command, CancellationToken.None);

        // Assert
        capturedOwner.Should().NotBeNull();
        capturedOwner!.Id.Should().NotBeNullOrEmpty();
        Guid.TryParse(capturedOwner.Id, out _).Should().BeTrue();
    }

    [Test]
    public async Task Handle_WithPhotoNull_ShouldCreateOwner()
    {
        // Arrange
        var command = new CreateOwnerCommand(
            "Jane Doe",
            "456 Oak Ave",
            new DateTime(1995, 3, 20),
            null);

        _ownerRepository.AddAsync(Arg.Any<Owner>(), Arg.Any<CancellationToken>())
            .Returns(args => args.Arg<Owner>());

        // Act
        var result = await _handler.Handle(command, CancellationToken.None);

        // Assert
        result.IsSuccess.Should().BeTrue();
        result.Value.Should().NotBeNullOrEmpty();
    }
}
