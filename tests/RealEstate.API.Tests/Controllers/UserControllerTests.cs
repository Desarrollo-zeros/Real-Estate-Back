using FluentAssertions;
using MediatR;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using NSubstitute;
using NUnit.Framework;
using RealEstate.API.Controllers;
using RealEstate.Application.Common.Models;
using RealEstate.Application.Users.Commands.ChangePassword;
using RealEstate.Application.Users.Commands.UpdateUserProfile;
using System.Security.Claims;

namespace RealEstate.API.Tests.Controllers;

[TestFixture]
public class UserControllerTests
{
    private IMediator _mediator = null!;
    private UserController _controller = null!;

    [SetUp]
    public void SetUp()
    {
        _mediator = Substitute.For<IMediator>();
        _controller = new UserController(_mediator);
        
        var claims = new List<Claim>
        {
            new Claim(ClaimTypes.NameIdentifier, "user-1")
        };
        var identity = new ClaimsIdentity(claims, "Test");
        var claimsPrincipal = new ClaimsPrincipal(identity);
        
        var httpContext = new DefaultHttpContext
        {
            User = claimsPrincipal
        };
        _controller.ControllerContext = new ControllerContext
        {
            HttpContext = httpContext
        };
    }

    [Test]
    public async Task UpdateProfile_WithValidCommand_ShouldReturnOk()
    {
        // Arrange
        var request = new UpdateProfileRequest("Updated Name", "updated@email.com");

        _mediator.Send(Arg.Any<UpdateUserProfileCommand>(), Arg.Any<CancellationToken>())
            .Returns(Result.Success(Unit.Value));

        // Act
        var result = await _controller.UpdateProfile(request, CancellationToken.None);

        // Assert
        result.Should().BeOfType<OkObjectResult>();
    }

    [Test]
    public async Task UpdateProfile_WithoutAuthentication_ShouldReturnUnauthorized()
    {
        // Arrange
        var request = new UpdateProfileRequest("Name", "email@test.com");
        var httpContext = new DefaultHttpContext(); // No user claims
        _controller.ControllerContext = new ControllerContext
        {
            HttpContext = httpContext
        };

        // Act
        var result = await _controller.UpdateProfile(request, CancellationToken.None);

        // Assert
        result.Should().BeOfType<UnauthorizedObjectResult>();
    }

    [Test]
    public async Task ChangePassword_WithValidCommand_ShouldReturnOk()
    {
        // Arrange
        var request = new ChangePasswordRequest("OldPassword", "NewPassword");

        _mediator.Send(Arg.Any<ChangePasswordCommand>(), Arg.Any<CancellationToken>())
            .Returns(Result.Success(Unit.Value));

        // Act
        var result = await _controller.ChangePassword(request, CancellationToken.None);

        // Assert
        result.Should().BeOfType<OkObjectResult>();
    }

    [Test]
    public async Task ChangePassword_WithoutAuthentication_ShouldReturnUnauthorized()
    {
        // Arrange
        var request = new ChangePasswordRequest("Old", "New");
        var httpContext = new DefaultHttpContext(); // No user claims
        _controller.ControllerContext = new ControllerContext
        {
            HttpContext = httpContext
        };

        // Act
        var result = await _controller.ChangePassword(request, CancellationToken.None);

        // Assert
        result.Should().BeOfType<UnauthorizedObjectResult>();
    }
}
