using AutoMapper;
using FluentAssertions;
using NSubstitute;
using NUnit.Framework;
using RealEstate.Application.Common.Interfaces.Persistence;
using RealEstate.Application.DTOs;
using RealEstate.Application.Properties.Queries.GetPropertyById;
using RealEstate.Domain.Entities;

namespace RealEstate.Application.Tests.Properties.Queries;

[TestFixture]
public class GetPropertyByIdQueryHandlerTests
{
    private IPropertyReadRepository _propertyRepository = null!;
    private IMapper _mapper = null!;
    private GetPropertyByIdQueryHandler _handler = null!;

    [SetUp]
    public void SetUp()
    {
        _propertyRepository = Substitute.For<IPropertyReadRepository>();
        _mapper = Substitute.For<IMapper>();
        _handler = new GetPropertyByIdQueryHandler(_propertyRepository, _mapper);
    }

    public async Task Handle_WithExistingId_ShouldReturnProperty()
    {
        // Arrange
        var propertyId = "property-1";
        var property = new Property(propertyId, "Villa 1", "Address 1", 100000m, "CODE-1", 2020, "owner-1");
        var propertyDto = new PropertyDetailDto { IdProperty = propertyId, Name = "Villa 1", Price = 100000m };
        var query = new GetPropertyByIdQuery(propertyId);

        _propertyRepository.GetByIdAsync(propertyId, Arg.Any<CancellationToken>())
            .Returns(property);
        _mapper.Map<PropertyDetailDto>(property).Returns(propertyDto);

        // Act
        var result = await _handler.Handle(query, CancellationToken.None);

        // Assert
        result.Should().NotBeNull();
        result!.IdProperty.Should().Be(propertyId);
    }

    [Test]
    public async Task Handle_WithNonExistentId_ShouldReturnNull()
    {
        // Arrange
        var query = new GetPropertyByIdQuery("property-999");

        _propertyRepository.GetByIdAsync("property-999", Arg.Any<CancellationToken>())
            .Returns((Property?)null);

        // Act
        var result = await _handler.Handle(query, CancellationToken.None);

        // Assert
        result.Should().BeNull();
    }
}
