using FluentAssertions;
using MediatR;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using NSubstitute;
using NUnit.Framework;
using RealEstate.API.Controllers;
using RealEstate.Application.Common.Models;
using RealEstate.Application.DTOs;
using RealEstate.Application.Properties.Commands.CreateProperty;
using RealEstate.Application.Properties.Commands.DeleteProperty;
using RealEstate.Application.Properties.Commands.UpdateProperty;
using RealEstate.Application.Properties.Queries.GetProperties;
using RealEstate.Application.Properties.Queries.GetPropertyById;

namespace RealEstate.API.Tests.Controllers;

[TestFixture]
public class PropertiesControllerTests
{
    private IMediator _mediator = null!;
    private PropertiesController _controller = null!;

    [SetUp]
    public void SetUp()
    {
        _mediator = Substitute.For<IMediator>();
        _controller = new PropertiesController(_mediator);
        
        var httpContext = new DefaultHttpContext();
        _controller.ControllerContext = new ControllerContext
        {
            HttpContext = httpContext
        };
    }

    [Test]
    public async Task GetProperties_ShouldReturnOk()
    {
        // Arrange
        var properties = new List<PropertyListDto>
        {
            new PropertyListDto { Id = "1", Name = "Villa 1", Address = "Address 1", Price = 100000m }
        };
        var pagedResult = new PagedResult<PropertyListDto>(properties, 1, 10, 1);

        _mediator.Send(Arg.Any<GetPropertiesQuery>(), Arg.Any<CancellationToken>())
            .Returns(pagedResult);

        // Act
        var result = await _controller.GetProperties(null, null, null, null, 1, 10, "Name", false);

        // Assert
        result.Should().BeOfType<OkObjectResult>();
    }

    [Test]
    public async Task GetPropertyById_WithValidId_ShouldReturnOk()
    {
        // Arrange
        var propertyDto = new PropertyDetailDto { IdProperty = "1", Name = "Villa", Price = 100000m };

        _mediator.Send(Arg.Any<GetPropertyByIdQuery>(), Arg.Any<CancellationToken>())
            .Returns(propertyDto);

        // Act
        var result = await _controller.GetPropertyById("1");

        // Assert
        result.Should().BeOfType<OkObjectResult>();
    }

    [Test]
    public async Task GetPropertyById_WithNonExistentId_ShouldReturnNotFound()
    {
        // Arrange
        _mediator.Send(Arg.Any<GetPropertyByIdQuery>(), Arg.Any<CancellationToken>())
            .Returns((PropertyDetailDto?)null);

        // Act
        var result = await _controller.GetPropertyById("999");

        // Assert
        result.Should().BeOfType<NotFoundObjectResult>();
    }

    [Test]
    public async Task CreateProperty_WithValidCommand_ShouldReturnCreated()
    {
        // Arrange
        var command = new CreatePropertyCommand("New Villa", "New Address", 200000m, "CODE-123", 2024, "owner-1");

        _mediator.Send(command, Arg.Any<CancellationToken>())
            .Returns(Result.Success("property-123"));

        // Act
        var result = await _controller.CreateProperty(command);

        // Assert
        result.Should().BeOfType<ObjectResult>();
        var objectResult = result as ObjectResult;
        objectResult!.StatusCode.Should().Be(StatusCodes.Status201Created);
    }

    [Test]
    public async Task UpdateProperty_WithValidCommand_ShouldReturnOk()
    {
        // Arrange
        var command = new UpdatePropertyCommand("1", "Updated Villa", "Updated Address", 250000m, 2024);

        _mediator.Send(command, Arg.Any<CancellationToken>())
            .Returns(Result.Success());

        // Act
        var result = await _controller.UpdateProperty("1", command);

        // Assert
        result.Should().BeOfType<OkObjectResult>();
    }

    [Test]
    public async Task DeleteProperty_WithValidId_ShouldReturnOk()
    {
        // Arrange
        _mediator.Send(Arg.Any<DeletePropertyCommand>(), Arg.Any<CancellationToken>())
            .Returns(Result.Success());

        // Act
        var result = await _controller.DeleteProperty("1");

        // Assert
        result.Should().BeOfType<OkObjectResult>();
    }
}
