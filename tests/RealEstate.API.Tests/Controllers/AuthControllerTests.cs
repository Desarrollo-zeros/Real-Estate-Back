using FluentAssertions;
using MediatR;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Configuration.Memory;
using NSubstitute;
using NUnit.Framework;
using RealEstate.API.Controllers;
using RealEstate.Application.Auth.Commands.AuthenticateUser;
using RealEstate.Application.Auth.Commands.RegisterUser;
using RealEstate.Application.Common.Models;
using static RealEstate.API.Controllers.AuthController;

namespace RealEstate.API.Tests.Controllers;

[TestFixture]
public class AuthControllerTests
{
    private IMediator _mediator = null!;
    private IConfiguration _configuration = null!;
    private AuthController _controller = null!;

    [SetUp]
    public void SetUp()
    {
        _mediator = Substitute.For<IMediator>();
        
        // Create real configuration with in-memory values
        var configurationBuilder = new ConfigurationBuilder();
        configurationBuilder.AddInMemoryCollection(new Dictionary<string, string>
        {
            ["JwtSettings:SecretKey"] = "ThisIsASecretKeyForTestingPurposesOnly123456",
            ["JwtSettings:Issuer"] = "TestIssuer",
            ["JwtSettings:Audience"] = "TestAudience",
            ["JwtSettings:ExpirationMinutes"] = "60",
            ["IsDevelopment"] = "true"
        }!);
        _configuration = configurationBuilder.Build();

        _controller = new AuthController(_mediator, _configuration);
        
        // Setup HttpContext for Response.Cookies
        var httpContext = new DefaultHttpContext();
        _controller.ControllerContext = new ControllerContext
        {
            HttpContext = httpContext
        };
    }

    [Test]
    public async Task Register_WithValidRequest_ShouldReturnCreated()
    {
        // Arrange
        var request = new RegisterUserRequest
        {
            Username = "johndoe",
            Email = "john@example.com",
            Password = "SecurePass123!",
            Name = "John Doe",
            Roles = new List<string> { "Viewer" }
        };

        _mediator.Send(Arg.Any<RegisterUserCommand>(), Arg.Any<CancellationToken>())
            .Returns(Result.Success("user-123"));

        // Act
        var result = await _controller.Register(request);

        // Assert
        result.Should().BeOfType<ObjectResult>();
        var objectResult = result as ObjectResult;
        objectResult!.StatusCode.Should().Be(StatusCodes.Status201Created);
        objectResult.Value.Should().NotBeNull();
    }

    [Test]
    public async Task Register_WithExistingUsername_ShouldReturnBadRequest()
    {
        // Arrange
        var request = new RegisterUserRequest
        {
            Username = "johndoe",
            Email = "john@example.com",
            Password = "SecurePass123!",
            Name = "John Doe",
            Roles = new List<string> { "Viewer" }
        };

        _mediator.Send(Arg.Any<RegisterUserCommand>(), Arg.Any<CancellationToken>())
            .Returns(Result.Failure<string>("Username already exists"));

        // Act
        var result = await _controller.Register(request);

        // Assert
        result.Should().BeOfType<BadRequestObjectResult>();
        var badRequestResult = result as BadRequestObjectResult;
        badRequestResult!.StatusCode.Should().Be(StatusCodes.Status400BadRequest);
    }

    [Test]
    public async Task Login_WithValidCredentials_ShouldReturnOkWithToken()
    {
        // Arrange
        var request = new LoginRequest
        {
            Email = "john@example.com",
            Password = "SecurePass123!"
        };

        var authResult = new AuthenticateUserResult(
            "user-123",
            "johndoe",
            "john@example.com",
            "John Doe",
            new List<string> { "Viewer" });

        _mediator.Send(Arg.Any<AuthenticateUserCommand>(), Arg.Any<CancellationToken>())
            .Returns(Result.Success(authResult));

        // Act
        var result = await _controller.Login(request);

        // Assert
        result.Should().BeOfType<OkObjectResult>();
        var okResult = result as OkObjectResult;
        okResult!.Value.Should().NotBeNull();
    }

    [Test]
    public async Task Login_WithInvalidCredentials_ShouldReturnUnauthorized()
    {
        // Arrange
        var request = new LoginRequest
        {
            Email = "john@example.com",
            Password = "WrongPassword"
        };

        _mediator.Send(Arg.Any<AuthenticateUserCommand>(), Arg.Any<CancellationToken>())
            .Returns(Result.Failure<AuthenticateUserResult>("Invalid email or password"));

        // Act
        var result = await _controller.Login(request);

        // Assert
        result.Should().BeOfType<UnauthorizedObjectResult>();
        var unauthorizedResult = result as UnauthorizedObjectResult;
        unauthorizedResult!.StatusCode.Should().Be(StatusCodes.Status401Unauthorized);
    }

    [Test]
    public async Task Login_WithNullAuthResult_ShouldReturnUnauthorized()
    {
        // Arrange
        var request = new LoginRequest
        {
            Email = "john@example.com",
            Password = "SecurePass123!"
        };

        _mediator.Send(Arg.Any<AuthenticateUserCommand>(), Arg.Any<CancellationToken>())
            .Returns(Result.Success<AuthenticateUserResult>(null!));

        // Act
        var result = await _controller.Login(request);

        // Assert
        result.Should().BeOfType<UnauthorizedObjectResult>();
        var unauthorizedResult = result as UnauthorizedObjectResult;
        unauthorizedResult!.StatusCode.Should().Be(StatusCodes.Status401Unauthorized);
    }

    [Test]
    public void GenerateGuestToken_ShouldReturnOkWithToken()
    {
        // Act
        var result = _controller.GenerateGuestToken();

        // Assert
        result.Should().BeOfType<OkObjectResult>();
        var okResult = result as OkObjectResult;
        okResult!.Value.Should().NotBeNull();

        // Verify the anonymous value returned has token and expiresAt
        var value = okResult.Value!.GetType().GetProperty("token")!.GetValue(okResult.Value);
        value.Should().NotBeNull();
        value.Should().BeOfType<string>();
    }
}
