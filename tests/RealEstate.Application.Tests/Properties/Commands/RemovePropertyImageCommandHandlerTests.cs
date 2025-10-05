using FluentAssertions;
using NSubstitute;
using NUnit.Framework;
using RealEstate.Application.Common.Interfaces.Persistence;
using RealEstate.Application.Common.Interfaces.Services;
using RealEstate.Application.Properties.Commands.RemovePropertyImage;
using RealEstate.Domain.Entities;

namespace RealEstate.Application.Tests.Properties.Commands;

[TestFixture]
public class RemovePropertyImageCommandHandlerTests
{
    private IPropertyReadRepository _propertyReadRepository = null!;
    private IPropertyWriteRepository _propertyWriteRepository = null!;
    private IPropertyImageWriteRepository _imageWriteRepository = null!;
    private IUnitOfWork _unitOfWork = null!;
    private IAuditLogService _auditLogService = null!;
    private ICurrentUserProvider _currentUserProvider = null!;
    private RemovePropertyImageCommandHandler _handler = null!;

    [SetUp]
    public void SetUp()
    {
        _propertyReadRepository = Substitute.For<IPropertyReadRepository>();
        _propertyWriteRepository = Substitute.For<IPropertyWriteRepository>();
        _imageWriteRepository = Substitute.For<IPropertyImageWriteRepository>();
        _unitOfWork = Substitute.For<IUnitOfWork>();
        _auditLogService = Substitute.For<IAuditLogService>();
        _currentUserProvider = Substitute.For<ICurrentUserProvider>();

        _handler = new RemovePropertyImageCommandHandler(
            _propertyReadRepository,
            _propertyWriteRepository,
            _imageWriteRepository,
            _unitOfWork,
            _auditLogService,
            _currentUserProvider);
    }

    [Test]
    public async Task Handle_WithValidCommand_ShouldRemoveImage()
    {
        // Arrange
        var propertyId = "property-1";
        var imageId = "image-1";
        var property = new Property(propertyId, "Villa", "Address", 100000m, "CODE", 2020, "owner-1");
        
        // Add image to property first
        var image = property.AddImage(imageId, "image.jpg", true);
        
        var command = new RemovePropertyImageCommand(propertyId, imageId);

        _propertyReadRepository.GetByIdAsync(propertyId, Arg.Any<CancellationToken>())
            .Returns(property);
        _currentUserProvider.UserId.Returns("user-123");

        // Act
        var result = await _handler.Handle(command, CancellationToken.None);

        // Assert
        result.IsSuccess.Should().BeTrue();
        property.Images.Should().BeEmpty(); // Image should be removed from collection
        await _imageWriteRepository.Received(1)
            .DeleteAsync(Arg.Is<PropertyImage>(img => img.Id == imageId), Arg.Any<CancellationToken>());
        await _propertyWriteRepository.Received(1)
            .UpdateAsync(property, Arg.Any<CancellationToken>());
    }

    [Test]
    public async Task Handle_WithNonExistentProperty_ShouldReturnFailure()
    {
        // Arrange
        var command = new RemovePropertyImageCommand("property-999", "image-1");

        _propertyReadRepository.GetByIdAsync("property-999", Arg.Any<CancellationToken>())
            .Returns((Property?)null);

        // Act
        var result = await _handler.Handle(command, CancellationToken.None);

        // Assert
        result.IsFailure.Should().BeTrue();
        result.Error.Should().Be("Property not found");
    }
}
