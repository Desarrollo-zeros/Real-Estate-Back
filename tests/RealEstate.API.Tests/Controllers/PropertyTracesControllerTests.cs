using FluentAssertions;
using MediatR;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using NSubstitute;
using NUnit.Framework;
using RealEstate.API.Controllers;
using RealEstate.Application.Common.Models;
using RealEstate.Application.DTOs;
using RealEstate.Application.PropertyTraces.Commands.CreatePropertyTrace;
using RealEstate.Application.PropertyTraces.Commands.DeletePropertyTrace;
using RealEstate.Application.PropertyTraces.Commands.UpdatePropertyTrace;
using RealEstate.Application.PropertyTraces.Queries.GetPropertyTraceById;
using RealEstate.Application.PropertyTraces.Queries.GetPropertyTraces;

namespace RealEstate.API.Tests.Controllers;

[TestFixture]
public class PropertyTracesControllerTests
{
    private IMediator _mediator = null!;
    private PropertyTracesController _controller = null!;

    [SetUp]
    public void SetUp()
    {
        _mediator = Substitute.For<IMediator>();
        _controller = new PropertyTracesController(_mediator);
        
        var httpContext = new DefaultHttpContext();
        _controller.ControllerContext = new ControllerContext
        {
            HttpContext = httpContext
        };
    }

    [Test]
    public async Task GetPropertyTraces_ShouldReturnOk()
    {
        // Arrange
        var traces = new List<PropertyTraceDto>
        {
            new PropertyTraceDto { Id = "1", Name = "Sale 1", Value = 100000m }
        };
        IReadOnlyList<PropertyTraceDto> tracesList = traces;

        _mediator.Send(Arg.Any<GetPropertyTracesQuery>(), Arg.Any<CancellationToken>())
            .Returns(tracesList);

        // Act
        var result = await _controller.GetPropertyTraces("property-1");

        // Assert
        result.Should().BeOfType<OkObjectResult>();
    }

    [Test]
    public async Task GetPropertyTraceById_WithValidId_ShouldReturnOk()
    {
        // Arrange
        var traceDto = new PropertyTraceDto { Id = "1", Name = "Sale", Value = 100000m };

        _mediator.Send(Arg.Any<GetPropertyTraceByIdQuery>(), Arg.Any<CancellationToken>())
            .Returns(traceDto);

        // Act
        var result = await _controller.GetPropertyTraceById("property-1", "1");

        // Assert
        result.Should().BeOfType<OkObjectResult>();
    }

    [Test]
    public async Task GetPropertyTraceById_WithNonExistentId_ShouldReturnNotFound()
    {
        // Arrange
        _mediator.Send(Arg.Any<GetPropertyTraceByIdQuery>(), Arg.Any<CancellationToken>())
            .Returns((PropertyTraceDto?)null);

        // Act
        var result = await _controller.GetPropertyTraceById("property-1", "999");

        // Assert
        result.Should().BeOfType<NotFoundObjectResult>();
    }

    [Test]
    public async Task CreatePropertyTrace_WithValidCommand_ShouldReturnCreated()
    {
        // Arrange
        var request = new CreatePropertyTraceRequest(DateTime.Now, "Sale", 100000m, 2000m);

        _mediator.Send(Arg.Any<CreatePropertyTraceCommand>(), Arg.Any<CancellationToken>())
            .Returns(Result.Success("trace-123"));

        // Act
        var result = await _controller.CreatePropertyTrace("property-1", request);

        // Assert
        result.Should().BeOfType<ObjectResult>();
        var objectResult = result as ObjectResult;
        objectResult!.StatusCode.Should().Be(StatusCodes.Status201Created);
    }

    [Test]
    public async Task UpdatePropertyTrace_WithValidCommand_ShouldReturnOk()
    {
        // Arrange
        var request = new UpdatePropertyTraceRequest(DateTime.Now, "Updated Sale", 150000m, 3000m);

        _mediator.Send(Arg.Any<UpdatePropertyTraceCommand>(), Arg.Any<CancellationToken>())
            .Returns(Result.Success(Unit.Value));

        // Act
        var result = await _controller.UpdatePropertyTrace("property-1", "1", request);

        // Assert
        result.Should().BeOfType<OkObjectResult>();
    }

    [Test]
    public async Task DeletePropertyTrace_WithValidId_ShouldReturnOk()
    {
        // Arrange
        _mediator.Send(Arg.Any<DeletePropertyTraceCommand>(), Arg.Any<CancellationToken>())
            .Returns(Result.Success(Unit.Value));

        // Act
        var result = await _controller.DeletePropertyTrace("property-1", "1");

        // Assert
        result.Should().BeOfType<OkObjectResult>();
    }
}
