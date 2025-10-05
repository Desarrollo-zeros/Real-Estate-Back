using AutoMapper;
using FluentAssertions;
using NSubstitute;
using NUnit.Framework;
using RealEstate.Application.Common.Interfaces.Persistence;
using RealEstate.Application.Common.Models;
using RealEstate.Application.DTOs;
using RealEstate.Application.Properties.Queries.GetProperties;
using RealEstate.Domain.Entities;

namespace RealEstate.Application.Tests.Properties.Queries;

[TestFixture]
public class GetPropertiesQueryHandlerTests
{
    private IPropertyReadRepository _propertyRepository = null!;
    private GetPropertiesQueryHandler _handler = null!;
    private IMapper _mapper = null!;

    [SetUp]
    public void SetUp()
    {
        _propertyRepository = Substitute.For<IPropertyReadRepository>();
        _mapper = Substitute.For<IMapper>();
        _handler = new GetPropertiesQueryHandler(_propertyRepository, _mapper);
    }

    [Test]
    public async Task Handle_WithValidQuery_ShouldReturnPagedProperties()
    {
        // Arrange
        var properties = new List<Property>
        {
            new Property("1", "Villa 1", "Address 1", 100000m, "CODE-1", 2020, "owner-1"),
            new Property("2", "Villa 2", "Address 2", 200000m, "CODE-2", 2021, "owner-2")
        };

        var pagedResult = new PagedResult<Property>(properties, 1, 10, 2);
        
        var dtos = new List<PropertyListDto>
        {
            new PropertyListDto { Id = "1", Name = "Villa 1", Address = "Address 1", Price = 100000m },
            new PropertyListDto { Id = "2", Name = "Villa 2", Address = "Address 2", Price = 200000m }
        };

        _propertyRepository.GetPropertiesAsync(
            null, null, null, null, 1, 10, "Name", false, Arg.Any<CancellationToken>())
            .Returns(pagedResult);
        
        _mapper.Map<IReadOnlyList<PropertyListDto>>(properties)
            .Returns(dtos);

        var query = new GetPropertiesQuery(null, null, null, null, 1, 10, "Name", false);

        // Act
        var result = await _handler.Handle(query, CancellationToken.None);

        // Assert
        result.Should().NotBeNull();
        result.Items.Should().HaveCount(2);
        result.TotalCount.Should().Be(2);
        result.Page.Should().Be(1);
        result.PageSize.Should().Be(10);
    }

    [Test]
    public async Task Handle_WithEmptyResult_ShouldReturnEmptyPage()
    {
        // Arrange
        var pagedResult = new PagedResult<Property>(new List<Property>(), 1, 10, 0);
        var emptyDtos = new List<PropertyListDto>();

        _propertyRepository.GetPropertiesAsync(
            null, null, null, null, 1, 10, "Name", false, Arg.Any<CancellationToken>())
            .Returns(pagedResult);
        
        _mapper.Map<IReadOnlyList<PropertyListDto>>(Arg.Any<IReadOnlyList<Property>>())
            .Returns(emptyDtos);

        var query = new GetPropertiesQuery(null, null, null, null, 1, 10, "Name", false);

        // Act
        var result = await _handler.Handle(query, CancellationToken.None);

        // Assert
        result.Should().NotBeNull();
        result.Items.Should().BeEmpty();
        result.TotalCount.Should().Be(0);
    }

    [Test]
    public async Task Handle_WithFilters_ShouldPassFiltersToRepository()
    {
        // Arrange
        var properties = new List<Property>
        {
            new Property("1", "Luxury Villa", "Downtown", 500000m, "CODE-1", 2021, "owner-1")
        };

        var pagedResult = new PagedResult<Property>(properties, 1, 10, 1);
        var dtos = new List<PropertyListDto>
        {
            new PropertyListDto { Id = "1", Name = "Luxury Villa", Address = "Downtown", Price = 500000m }
        };

        _propertyRepository.GetPropertiesAsync(
            "Luxury", "Downtown", 400000m, 600000m, 1, 10, "Price", true, Arg.Any<CancellationToken>())
            .Returns(pagedResult);
        
        _mapper.Map<IReadOnlyList<PropertyListDto>>(properties)
            .Returns(dtos);

        var query = new GetPropertiesQuery("Luxury", "Downtown", 400000m, 600000m, 1, 10, "Price", true);

        // Act
        var result = await _handler.Handle(query, CancellationToken.None);

        // Assert
        result.Items.Should().HaveCount(1);
        result.Items.First().Name.Should().Be("Luxury Villa");
    }
}
