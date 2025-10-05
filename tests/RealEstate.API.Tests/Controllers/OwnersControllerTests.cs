using FluentAssertions;
using MediatR;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using NSubstitute;
using NUnit.Framework;
using RealEstate.API.Controllers;
using RealEstate.Application.Common.Models;
using RealEstate.Application.DTOs;
using RealEstate.Application.Owners.Commands;
using RealEstate.Application.Owners.Queries;
using RealEstate.Application.Owners.Queries.GetOwnerById;

namespace RealEstate.API.Tests.Controllers;

[TestFixture]
public class OwnersControllerTests
{
    private IMediator _mediator = null!;
    private OwnersController _controller = null!;

    [SetUp]
    public void SetUp()
    {
        _mediator = Substitute.For<IMediator>();
        _controller = new OwnersController(_mediator);
        
        var httpContext = new DefaultHttpContext();
        _controller.ControllerContext = new ControllerContext
        {
            HttpContext = httpContext
        };
    }

    [Test]
    public async Task GetOwners_ShouldReturnOk()
    {
        // Arrange
        var owners = new List<OwnerDto>
        {
            new OwnerDto { IdOwner = "1", Name = "John Doe" }
        };
        var pagedResult = new PagedResult<OwnerDto>(owners, 1, 10, 1);

        _mediator.Send(Arg.Any<GetOwnersQuery>(), Arg.Any<CancellationToken>())
            .Returns(pagedResult);

        // Act
        var result = await _controller.GetOwners();

        // Assert
        result.Should().BeOfType<OkObjectResult>();
    }

    [Test]
    public async Task GetOwnerById_WithValidId_ShouldReturnOk()
    {
        // Arrange
        var ownerDto = new OwnerDto { IdOwner = "1", Name = "John Doe" };

        _mediator.Send(Arg.Any<GetOwnerByIdQuery>(), Arg.Any<CancellationToken>())
            .Returns(ownerDto);

        // Act
        var result = await _controller.GetOwnerById("1");

        // Assert
        result.Should().BeOfType<OkObjectResult>();
    }

    [Test]
    public async Task GetOwnerById_WithNonExistentId_ShouldReturnNotFound()
    {
        // Arrange
        _mediator.Send(Arg.Any<GetOwnerByIdQuery>(), Arg.Any<CancellationToken>())
            .Returns((OwnerDto?)null);

        // Act
        var result = await _controller.GetOwnerById("999");

        // Assert
        result.Should().BeOfType<NotFoundObjectResult>();
    }

    [Test]
    public async Task CreateOwner_WithValidCommand_ShouldReturnCreated()
    {
        // Arrange
        var command = new CreateOwnerCommand("John Doe", "123 Main St", DateTime.Now, "photo.jpg");

        _mediator.Send(command, Arg.Any<CancellationToken>())
            .Returns(Result.Success("owner-123"));

        // Act
        var result = await _controller.CreateOwner(command);

        // Assert
        result.Should().BeOfType<ObjectResult>();
        var objectResult = result as ObjectResult;
        objectResult!.StatusCode.Should().Be(StatusCodes.Status201Created);
    }

    [Test]
    public async Task UpdateOwner_WithValidCommand_ShouldReturnOk()
    {
        // Arrange
        var command = new UpdateOwnerCommand("1", "Updated Name", "Updated Address", DateTime.Now, "photo.jpg");

        _mediator.Send(command, Arg.Any<CancellationToken>())
            .Returns(Result<Unit>.Success(Unit.Value));

        // Act
        var result = await _controller.UpdateOwner("1", command);

        // Assert
        result.Should().BeOfType<OkObjectResult>();
    }

    [Test]
    public async Task DeleteOwner_WithValidId_ShouldReturnOk()
    {
        // Arrange
        _mediator.Send(Arg.Any<DeleteOwnerCommand>(), Arg.Any<CancellationToken>())
            .Returns(Result<Unit>.Success(Unit.Value));

        // Act
        var result = await _controller.DeleteOwner("1");

        // Assert
        result.Should().BeOfType<OkObjectResult>();
    }
}
