using AutoMapper;
using FluentAssertions;
using NSubstitute;
using NUnit.Framework;
using RealEstate.Application.Common.Interfaces.Persistence;
using RealEstate.Application.DTOs;
using RealEstate.Application.Owners.Queries.GetOwnerById;
using RealEstate.Domain.Entities;

namespace RealEstate.Application.Tests.Owners.Queries;

[TestFixture]
public class GetOwnerByIdQueryHandlerTests
{
    private IOwnerReadRepository _ownerRepository = null!;
    private IMapper _mapper = null!;
    private GetOwnerByIdQueryHandler _handler = null!;

    [SetUp]
    public void SetUp()
    {
        _ownerRepository = Substitute.For<IOwnerReadRepository>();
        _mapper = Substitute.For<IMapper>();
        _handler = new GetOwnerByIdQueryHandler(_ownerRepository, _mapper);
    }

    [Test]
    public async Task Handle_WithExistingId_ShouldReturnOwner()
    {
        // Arrange
        var ownerId = "owner-1";
        var owner = new Owner(ownerId, "John Doe", "123 Main St", DateTime.Now, "photo.jpg");
        var ownerDto = new OwnerDto { IdOwner = ownerId, Name = "John Doe", Address = "123 Main St" };
        var query = new GetOwnerByIdQuery(ownerId);

        _ownerRepository.GetByIdAsync(ownerId, Arg.Any<CancellationToken>())
            .Returns(owner);
        _mapper.Map<OwnerDto>(owner).Returns(ownerDto);

        // Act
        var result = await _handler.Handle(query, CancellationToken.None);

        // Assert
        result.Should().NotBeNull();
        result!.IdOwner.Should().Be(ownerId);
    }

    [Test]
    public async Task Handle_WithNonExistentId_ShouldReturnNull()
    {
        // Arrange
        var query = new GetOwnerByIdQuery("owner-999");

        _ownerRepository.GetByIdAsync("owner-999", Arg.Any<CancellationToken>())
            .Returns((Owner?)null);

        // Act
        var result = await _handler.Handle(query, CancellationToken.None);

        // Assert
        result.Should().BeNull();
    }
}
