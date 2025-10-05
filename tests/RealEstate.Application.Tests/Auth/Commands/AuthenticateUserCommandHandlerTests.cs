using FluentAssertions;
using NSubstitute;
using NUnit.Framework;
using RealEstate.Application.Auth.Commands.AuthenticateUser;
using RealEstate.Application.Common.Interfaces.Persistence;
using RealEstate.Application.Common.Interfaces.Services;
using RealEstate.Domain.Entities;

namespace RealEstate.Application.Tests.Auth.Commands;
[TestFixture]
public class AuthenticateUserCommandHandlerTests
{
    private IUserRepository _userRepository = null!;
    private IPasswordHasher _passwordHasher = null!;
    private IUnitOfWork _unitOfWork = null!;
    private AuthenticateUserCommandHandler _handler = null!;

    [SetUp]
    public void SetUp()
    {
        _userRepository = Substitute.For<IUserRepository>();
        _passwordHasher = Substitute.For<IPasswordHasher>();
        _unitOfWork = Substitute.For<IUnitOfWork>();

        _handler = new AuthenticateUserCommandHandler(
            _userRepository,
            _passwordHasher,
            _unitOfWork);
    }

    [Test]
    public async Task Handle_WithValidCredentials_ShouldReturnAuthenticatedUser()
    {
        // Arrange
        var userId = Guid.NewGuid().ToString();
        var command = new AuthenticateUserCommand("john@example.com", "SecurePass123!");
        var user = new User(userId, "johndoe", "john@example.com", "hashedpassword", "John Doe", new List<string> { "Viewer" });

        _userRepository.GetByEmailAsync("john@example.com", Arg.Any<CancellationToken>())
            .Returns(user);
        _passwordHasher.VerifyPassword("SecurePass123!", "hashedpassword")
            .Returns(true);

        // Act
        var result = await _handler.Handle(command, CancellationToken.None);

        // Assert
        result.IsSuccess.Should().BeTrue();
        result.Value.Should().NotBeNull();
        result.Value!.UserId.Should().Be(userId);
        result.Value.Username.Should().Be("johndoe");
        result.Value.Roles.Should().BeEquivalentTo(new List<string> { "Viewer" });
    }

    [Test]
    public async Task Handle_WithNonExistentEmail_ShouldReturnFailure()
    {
        // Arrange
        var command = new AuthenticateUserCommand("nonexistent@example.com", "password");

        _userRepository.GetByEmailAsync("nonexistent@example.com", Arg.Any<CancellationToken>())
            .Returns((User?)null);

        // Act
        var result = await _handler.Handle(command, CancellationToken.None);

        // Assert
        result.IsFailure.Should().BeTrue();
        result.Error.Should().Be("Invalid email or password");
    }

    [Test]
    public async Task Handle_WithInvalidPassword_ShouldReturnFailure()
    {
        // Arrange
        var userId = Guid.NewGuid().ToString();
        var command = new AuthenticateUserCommand("john@example.com", "WrongPassword");
        var user = new User(userId, "johndoe", "john@example.com", "hashedpassword", "John Doe", new List<string> { "Viewer" });

        _userRepository.GetByEmailAsync("john@example.com", Arg.Any<CancellationToken>())
            .Returns(user);
        _passwordHasher.VerifyPassword("WrongPassword", "hashedpassword")
            .Returns(false);

        // Act
        var result = await _handler.Handle(command, CancellationToken.None);

        // Assert
        result.IsFailure.Should().BeTrue();
        result.Error.Should().Be("Invalid email or password");
    }

    [Test]
    public async Task Handle_WithInactiveUser_ShouldReturnFailure()
    {
        // Arrange
        var userId = Guid.NewGuid().ToString();
        var command = new AuthenticateUserCommand("john@example.com", "SecurePass123!");
        var user = new User(userId, "johndoe", "john@example.com", "hashedpassword", "John Doe", new List<string> { "Viewer" });
        user.Deactivate();

        _userRepository.GetByEmailAsync("john@example.com", Arg.Any<CancellationToken>())
            .Returns(user);
        _passwordHasher.VerifyPassword("SecurePass123!", "hashedpassword")
            .Returns(true);

        // Act
        var result = await _handler.Handle(command, CancellationToken.None);

        // Assert
        result.IsFailure.Should().BeTrue();
        result.Error.Should().Be("User account is deactivated");
    }
}
