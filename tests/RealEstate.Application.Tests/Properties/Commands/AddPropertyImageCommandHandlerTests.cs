using FluentAssertions;
using NSubstitute;
using NUnit.Framework;
using RealEstate.Application.Common.Interfaces.Persistence;
using RealEstate.Application.Common.Interfaces.Services;
using RealEstate.Application.Properties.Commands.AddPropertyImage;
using RealEstate.Domain.Entities;

namespace RealEstate.Application.Tests.Properties.Commands;

[TestFixture]
public class AddPropertyImageCommandHandlerTests
{
    private IPropertyReadRepository _propertyReadRepository = null!;
    private IPropertyWriteRepository _propertyWriteRepository = null!;
    private IPropertyImageWriteRepository _imageRepository = null!;
    private IUnitOfWork _unitOfWork = null!;
    private IAuditLogService _auditLogService = null!;
    private ICurrentUserProvider _currentUserProvider = null!;
    private IFileStorageService _fileStorageService = null!;
    private AddPropertyImageCommandHandler _handler = null!;

    [SetUp]
    public void SetUp()
    {
        _propertyReadRepository = Substitute.For<IPropertyReadRepository>();
        _propertyWriteRepository = Substitute.For<IPropertyWriteRepository>();
        _imageRepository = Substitute.For<IPropertyImageWriteRepository>();
        _unitOfWork = Substitute.For<IUnitOfWork>();
        _auditLogService = Substitute.For<IAuditLogService>();
        _currentUserProvider = Substitute.For<ICurrentUserProvider>();
        _fileStorageService = Substitute.For<IFileStorageService>();

        // Mock file storage to return a URL
        _fileStorageService.SaveFileAsync(Arg.Any<string>(), Arg.Any<string>(), Arg.Any<CancellationToken>())
            .Returns(args => Task.FromResult($"/uploads/properties/{Guid.NewGuid()}.jpg"));

        _handler = new AddPropertyImageCommandHandler(
            _propertyReadRepository,
            _propertyWriteRepository,
            _imageRepository,
            _unitOfWork,
            _auditLogService,
            _currentUserProvider,
            _fileStorageService);
    }

    [Test]
    public async Task Handle_WithValidCommand_ShouldAddImage()
    {
        // Arrange
        var propertyId = "property-1";
        var property = new Property(propertyId, "Villa", "Address", 100000m, "CODE", 2020, "owner-1");
        var command = new AddPropertyImageCommand(propertyId, "image.jpg", true);

        _propertyReadRepository.GetByIdAsync(propertyId, Arg.Any<CancellationToken>())
            .Returns(property);
        _currentUserProvider.UserId.Returns("user-123");

        // Act
        var result = await _handler.Handle(command, CancellationToken.None);

        // Assert
        result.IsSuccess.Should().BeTrue();
        result.Value.Should().NotBeNullOrEmpty();
        await _imageRepository.Received(1)
            .AddAsync(Arg.Any<PropertyImage>(), Arg.Any<CancellationToken>());
    }

    [Test]
    public async Task Handle_WithNonExistentProperty_ShouldReturnFailure()
    {
        // Arrange
        var command = new AddPropertyImageCommand("property-999", "image.jpg", true);

        _propertyReadRepository.GetByIdAsync("property-999", Arg.Any<CancellationToken>())
            .Returns((Property?)null);

        // Act
        var result = await _handler.Handle(command, CancellationToken.None);

        // Assert
        result.IsFailure.Should().BeTrue();
        result.Error.Should().Be("Property not found");
    }
}
