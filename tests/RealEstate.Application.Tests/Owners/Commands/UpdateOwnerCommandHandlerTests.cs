using FluentAssertions;
using MediatR;
using NSubstitute;
using NUnit.Framework;
using RealEstate.Application.Common.Interfaces.Persistence;
using RealEstate.Application.Common.Interfaces.Services;
using RealEstate.Application.Owners.Commands;
using RealEstate.Domain.Entities;

namespace RealEstate.Application.Tests.Owners.Commands;

[TestFixture]
public class UpdateOwnerCommandHandlerTests
{
    private IOwnerReadRepository _readRepository = null!;
    private IOwnerWriteRepository _writeRepository = null!;
    private IUnitOfWork _unitOfWork = null!;
    private IFileStorageService _fileStorageService = null!;
    private UpdateOwnerCommandHandler _handler = null!;

    [SetUp]
    public void SetUp()
    {
        _readRepository = Substitute.For<IOwnerReadRepository>();
        _writeRepository = Substitute.For<IOwnerWriteRepository>();
        _unitOfWork = Substitute.For<IUnitOfWork>();
        _fileStorageService = Substitute.For<IFileStorageService>();

        // Mock file storage to return a URL
        _fileStorageService.SaveFileAsync(Arg.Any<string>(), Arg.Any<string>(), Arg.Any<CancellationToken>())
            .Returns(args => Task.FromResult($"/uploads/owners/{Guid.NewGuid()}.jpg"));

        _handler = new UpdateOwnerCommandHandler(
            _readRepository,
            _writeRepository,
            _unitOfWork,
            _fileStorageService);
    }

    [Test]
    public async Task Handle_WithValidCommand_ShouldUpdateOwner()
    {
        // Arrange
        var ownerId = "owner-1";
        var oldPhotoUrl = "/uploads/owners/old-photo.jpg";
        var newPhotoUrl = "/uploads/owners/new-photo-123.jpg";
        var owner = new Owner(ownerId, "Old Name", "Old Address", new DateTime(1990, 1, 1), oldPhotoUrl);
        
        // Simulate base64 image data
        var base64Photo = "data:image/jpeg;base64,/9j/4AAQSkZJRgABAQAAAQABAAD/2wBD...";
        var command = new UpdateOwnerCommand(
            ownerId,
            "New Name",
            "New Address",
            new DateTime(1995, 5, 15),
            base64Photo);

        _readRepository.GetByIdAsync(ownerId, Arg.Any<CancellationToken>())
            .Returns(owner);
        
        // Configure mock to return specific URL for this test
        _fileStorageService.SaveFileAsync(base64Photo, "owners", Arg.Any<CancellationToken>())
            .Returns(newPhotoUrl);

        // Act
        var result = await _handler.Handle(command, CancellationToken.None);

        // Assert
        result.IsSuccess.Should().BeTrue();
        owner.Name.Should().Be("New Name");
        owner.Address.Should().Be("New Address");
        owner.Photo.Should().Be(newPhotoUrl);
        owner.Photo.Should().NotBe(oldPhotoUrl);

        // Verify file storage service was called
        await _fileStorageService.Received(1)
            .SaveFileAsync(base64Photo, "owners", Arg.Any<CancellationToken>());
        
        // Verify old photo was deleted
        await _fileStorageService.Received(1)
            .DeleteFileAsync(oldPhotoUrl, Arg.Any<CancellationToken>());

        await _writeRepository.Received(1)
            .UpdateAsync(owner, Arg.Any<CancellationToken>());
        await _unitOfWork.Received(1)
            .SaveChangesAsync(Arg.Any<CancellationToken>());
    }

    [Test]
    public async Task Handle_WithoutUpdatingPhoto_ShouldKeepExistingPhoto()
    {
        // Arrange
        var ownerId = "owner-1";
        var existingPhotoUrl = "/uploads/owners/existing-photo.jpg";
        var owner = new Owner(ownerId, "Old Name", "Old Address", new DateTime(1990, 1, 1), existingPhotoUrl);
        
        // Send same photo URL (no base64 data)
        var command = new UpdateOwnerCommand(
            ownerId,
            "New Name",
            "New Address",
            new DateTime(1995, 5, 15),
            existingPhotoUrl);

        _readRepository.GetByIdAsync(ownerId, Arg.Any<CancellationToken>())
            .Returns(owner);

        // Act
        var result = await _handler.Handle(command, CancellationToken.None);

        // Assert
        result.IsSuccess.Should().BeTrue();
        owner.Name.Should().Be("New Name");
        owner.Photo.Should().Be(existingPhotoUrl); // Photo unchanged

        // Verify file storage service was NOT called since photo didn't change
        await _fileStorageService.DidNotReceive()
            .SaveFileAsync(Arg.Any<string>(), Arg.Any<string>(), Arg.Any<CancellationToken>());
        await _fileStorageService.DidNotReceive()
            .DeleteFileAsync(Arg.Any<string>(), Arg.Any<CancellationToken>());

        await _writeRepository.Received(1)
            .UpdateAsync(owner, Arg.Any<CancellationToken>());
    }

    [Test]
    public async Task Handle_WithNullPhoto_ShouldKeepExistingPhoto()
    {
        // Arrange
        var ownerId = "owner-1";
        var existingPhotoUrl = "/uploads/owners/existing-photo.jpg";
        var owner = new Owner(ownerId, "Old Name", "Old Address", new DateTime(1990, 1, 1), existingPhotoUrl);
        
        var command = new UpdateOwnerCommand(
            ownerId,
            "New Name",
            "New Address",
            new DateTime(1995, 5, 15),
            null); // No photo update

        _readRepository.GetByIdAsync(ownerId, Arg.Any<CancellationToken>())
            .Returns(owner);

        // Act
        var result = await _handler.Handle(command, CancellationToken.None);

        // Assert
        result.IsSuccess.Should().BeTrue();
        owner.Photo.Should().Be(existingPhotoUrl); // Photo unchanged

        await _fileStorageService.DidNotReceive()
            .SaveFileAsync(Arg.Any<string>(), Arg.Any<string>(), Arg.Any<CancellationToken>());
    }

    [Test]
    public async Task Handle_WithNonExistentOwner_ShouldReturnFailure()
    {
        // Arrange
        var command = new UpdateOwnerCommand(
            "owner-999",
            "Name",
            "Address",
            DateTime.Now,
            "photo.jpg");

        _readRepository.GetByIdAsync("owner-999", Arg.Any<CancellationToken>())
            .Returns((Owner?)null);

        // Act
        var result = await _handler.Handle(command, CancellationToken.None);

        // Assert
        result.IsFailure.Should().BeTrue();
        result.Error.Should().Be("Owner not found");
        await _writeRepository.DidNotReceive()
            .UpdateAsync(Arg.Any<Owner>(), Arg.Any<CancellationToken>());
    }
}
