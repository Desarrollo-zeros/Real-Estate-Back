using FluentAssertions;
using NSubstitute;
using NUnit.Framework;
using RealEstate.Application.Auth.Commands.RegisterUser;
using RealEstate.Application.Common.Interfaces.Persistence;
using RealEstate.Application.Common.Interfaces.Services;
using RealEstate.Domain.Entities;

namespace RealEstate.Application.Tests.Auth.Commands;

[TestFixture]
public class RegisterUserCommandHandlerTests
{
    private IUserRepository _userRepository = null!;
    private IPasswordHasher _passwordHasher = null!;
    private IUnitOfWork _unitOfWork = null!;
    private IAuditLogService _auditLogService = null!;
    private RegisterUserCommandHandler _handler = null!;

    [SetUp]
    public void SetUp()
    {
        _userRepository = Substitute.For<IUserRepository>();
        _passwordHasher = Substitute.For<IPasswordHasher>();
        _unitOfWork = Substitute.For<IUnitOfWork>();
        _auditLogService = Substitute.For<IAuditLogService>();

        _handler = new RegisterUserCommandHandler(
            _userRepository,
            _passwordHasher,
            _unitOfWork,
            _auditLogService);
    }

    [Test]
    public async Task Handle_WithValidCommand_ShouldRegisterUser()
    {
        // Arrange
        var command = new RegisterUserCommand(
            "johndoe",
            "john@example.com",
            "SecurePass123!",
            "John Doe",
            new List<string> { "Viewer" });

        _userRepository.ExistsByEmailAsync("john@example.com", Arg.Any<CancellationToken>())
            .Returns(false);
        _userRepository.ExistsByUsernameAsync("johndoe", Arg.Any<CancellationToken>())
            .Returns(false);
        _passwordHasher.HashPassword("SecurePass123!")
            .Returns("hashedpassword");

        // Act
        var result = await _handler.Handle(command, CancellationToken.None);

        // Assert
        result.IsSuccess.Should().BeTrue();
        result.Value.Should().NotBeNullOrEmpty();

        await _userRepository.Received(1)
            .AddAsync(Arg.Is<User>(u => u.Username == "johndoe" && u.Email == "john@example.com"), Arg.Any<CancellationToken>());
        await _unitOfWork.Received(1)
            .SaveChangesAsync(Arg.Any<CancellationToken>());
    }

    [Test]
    public async Task Handle_WithExistingUsername_ShouldReturnFailure()
    {
        // Arrange
        var command = new RegisterUserCommand(
            "johndoe",
            "john@example.com",
            "SecurePass123!",
            "John Doe",
            new List<string> { "Viewer" });

        _userRepository.ExistsByEmailAsync("john@example.com", Arg.Any<CancellationToken>())
            .Returns(false);
        _userRepository.ExistsByUsernameAsync("johndoe", Arg.Any<CancellationToken>())
            .Returns(true);

        // Act
        var result = await _handler.Handle(command, CancellationToken.None);

        // Assert
        result.IsFailure.Should().BeTrue();
        result.Error.Should().Be("Username already taken");

        await _userRepository.DidNotReceive()
            .AddAsync(Arg.Any<User>(), Arg.Any<CancellationToken>());
    }

    [Test]
    public async Task Handle_WithExistingEmail_ShouldReturnFailure()
    {
        // Arrange
        var command = new RegisterUserCommand(
            "johndoe",
            "john@example.com",
            "SecurePass123!",
            "John Doe",
            new List<string> { "Viewer" });

        _userRepository.ExistsByEmailAsync("john@example.com", Arg.Any<CancellationToken>())
            .Returns(true);

        // Act
        var result = await _handler.Handle(command, CancellationToken.None);

        // Assert
        result.IsFailure.Should().BeTrue();
        result.Error.Should().Be("Email already registered");

        await _userRepository.DidNotReceive()
            .AddAsync(Arg.Any<User>(), Arg.Any<CancellationToken>());
    }

    [Test]
    public async Task Handle_WithValidCommand_ShouldHashPassword()
    {
        // Arrange
        var command = new RegisterUserCommand(
            "johndoe",
            "john@example.com",
            "PlainPassword123",
            "John Doe",
            new List<string> { "Viewer" });

        _userRepository.ExistsByUsernameAsync(Arg.Any<string>(), Arg.Any<CancellationToken>())
            .Returns(false);
        _userRepository.ExistsByEmailAsync(Arg.Any<string>(), Arg.Any<CancellationToken>())
            .Returns(false);
        _passwordHasher.HashPassword("PlainPassword123")
            .Returns("hashed_password_value");

        // Act
        await _handler.Handle(command, CancellationToken.None);

        // Assert
        _passwordHasher.Received(1).HashPassword("PlainPassword123");
        await _userRepository.Received(1)
            .AddAsync(Arg.Is<User>(u => u.PasswordHash == "hashed_password_value"), Arg.Any<CancellationToken>());
    }
}
