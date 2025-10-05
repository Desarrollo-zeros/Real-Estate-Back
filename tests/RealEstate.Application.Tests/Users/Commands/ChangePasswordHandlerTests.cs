using FluentAssertions;
using NSubstitute;
using NUnit.Framework;
using RealEstate.Application.Common.Interfaces.Persistence;
using RealEstate.Application.Common.Interfaces.Services;
using RealEstate.Application.Users.Commands.ChangePassword;
using RealEstate.Domain.Entities;

namespace RealEstate.Application.Tests.Users.Commands;

[TestFixture]
public class ChangePasswordHandlerTests
{
    private IUserRepository _userRepository = null!;
    private IPasswordHasher _passwordHasher = null!;
    private IUnitOfWork _unitOfWork = null!;
    private ChangePasswordHandler _handler = null!;

    [SetUp]
    public void SetUp()
    {
        _userRepository = Substitute.For<IUserRepository>();
        _passwordHasher = Substitute.For<IPasswordHasher>();
        _unitOfWork = Substitute.For<IUnitOfWork>();

        _handler = new ChangePasswordHandler(
            _userRepository,
            _passwordHasher,
            _unitOfWork);
    }

    [Test]
    public async Task Handle_WithValidCurrentPassword_ShouldChangePassword()
    {
        // Arrange
        var userId = "user-123";
        var user = new User(userId, "johndoe", "john@example.com", "oldhash", "John", new List<string> { "Viewer" });
        var command = new ChangePasswordCommand(userId, "OldPassword123", "NewPassword456");

        _userRepository.GetByIdAsync(userId, Arg.Any<CancellationToken>())
            .Returns(user);
        _passwordHasher.VerifyPassword("OldPassword123", "oldhash")
            .Returns(true);
        _passwordHasher.HashPassword("NewPassword456")
            .Returns("newhash");

        // Act
        var result = await _handler.Handle(command, CancellationToken.None);

        // Assert
        result.IsSuccess.Should().BeTrue();
        user.PasswordHash.Should().Be("newhash");

        await _userRepository.Received(1)
            .UpdateAsync(user, Arg.Any<CancellationToken>());
        await _unitOfWork.Received(1)
            .SaveChangesAsync(Arg.Any<CancellationToken>());
    }

    [Test]
    public async Task Handle_WithNonExistentUser_ShouldReturnFailure()
    {
        // Arrange
        var command = new ChangePasswordCommand("user-999", "OldPassword", "NewPassword");

        _userRepository.GetByIdAsync("user-999", Arg.Any<CancellationToken>())
            .Returns((User?)null);

        // Act
        var result = await _handler.Handle(command, CancellationToken.None);

        // Assert
        result.IsFailure.Should().BeTrue();
        result.Error.Should().Be("User not found");

        await _userRepository.DidNotReceive()
            .UpdateAsync(Arg.Any<User>(), Arg.Any<CancellationToken>());
    }

    [Test]
    public async Task Handle_WithIncorrectCurrentPassword_ShouldReturnFailure()
    {
        // Arrange
        var userId = "user-123";
        var user = new User(userId, "johndoe", "john@example.com", "correcthash", "John", new List<string> { "Viewer" });
        var command = new ChangePasswordCommand(userId, "WrongPassword", "NewPassword456");

        _userRepository.GetByIdAsync(userId, Arg.Any<CancellationToken>())
            .Returns(user);
        _passwordHasher.VerifyPassword("WrongPassword", "correcthash")
            .Returns(false);

        // Act
        var result = await _handler.Handle(command, CancellationToken.None);

        // Assert
        result.IsFailure.Should().BeTrue();
        result.Error.Should().Be("Current password is incorrect");

        await _userRepository.DidNotReceive()
            .UpdateAsync(Arg.Any<User>(), Arg.Any<CancellationToken>());
    }

    [Test]
    public async Task Handle_ShouldHashNewPassword()
    {
        // Arrange
        var userId = "user-123";
        var user = new User(userId, "johndoe", "john@example.com", "oldhash", "John", new List<string> { "Viewer" });
        var command = new ChangePasswordCommand(userId, "OldPassword", "NewPassword");

        _userRepository.GetByIdAsync(userId, Arg.Any<CancellationToken>())
            .Returns(user);
        _passwordHasher.VerifyPassword("OldPassword", "oldhash")
            .Returns(true);
        _passwordHasher.HashPassword("NewPassword")
            .Returns("hashed_new_password");

        // Act
        await _handler.Handle(command, CancellationToken.None);

        // Assert
        _passwordHasher.Received(1).HashPassword("NewPassword");
        user.PasswordHash.Should().Be("hashed_new_password");
    }

    [Test]
    public async Task Handle_ShouldNotHashPasswordIfCurrentPasswordIncorrect()
    {
        // Arrange
        var userId = "user-123";
        var user = new User(userId, "johndoe", "john@example.com", "oldhash", "John", new List<string> { "Viewer" });
        var command = new ChangePasswordCommand(userId, "WrongPassword", "NewPassword");

        _userRepository.GetByIdAsync(userId, Arg.Any<CancellationToken>())
            .Returns(user);
        _passwordHasher.VerifyPassword("WrongPassword", "oldhash")
            .Returns(false);

        // Act
        await _handler.Handle(command, CancellationToken.None);

        // Assert
        _passwordHasher.DidNotReceive().HashPassword(Arg.Any<string>());
    }
}
