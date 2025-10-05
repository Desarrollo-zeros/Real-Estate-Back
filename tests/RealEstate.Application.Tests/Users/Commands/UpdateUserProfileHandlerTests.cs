using FluentAssertions;
using NSubstitute;
using NUnit.Framework;
using RealEstate.Application.Common.Interfaces.Persistence;
using RealEstate.Application.Users.Commands.UpdateUserProfile;
using RealEstate.Domain.Entities;

namespace RealEstate.Application.Tests.Users.Commands;

[TestFixture]
public class UpdateUserProfileHandlerTests
{
    private IUserRepository _userRepository = null!;
    private IUnitOfWork _unitOfWork = null!;
    private UpdateUserProfileHandler _handler = null!;

    [SetUp]
    public void SetUp()
    {
        _userRepository = Substitute.For<IUserRepository>();
        _unitOfWork = Substitute.For<IUnitOfWork>();

        _handler = new UpdateUserProfileHandler(
            _userRepository,
            _unitOfWork);
    }

    [Test]
    public async Task Handle_WithValidCommand_ShouldUpdateUserProfile()
    {
        // Arrange
        var userId = "user-123";
        var user = new User(userId, "johndoe", "old@example.com", "hash", "Old Name", new List<string> { "Viewer" });
        var command = new UpdateUserProfileCommand(userId, "New Name", "new@example.com");

        _userRepository.GetByIdAsync(userId, Arg.Any<CancellationToken>())
            .Returns(user);
        _userRepository.GetByEmailAsync("new@example.com", Arg.Any<CancellationToken>())
            .Returns((User?)null);

        // Act
        var result = await _handler.Handle(command, CancellationToken.None);

        // Assert
        result.IsSuccess.Should().BeTrue();
        user.Name.Should().Be("New Name");
        user.Email.Should().Be("new@example.com");

        await _userRepository.Received(1)
            .UpdateAsync(user, Arg.Any<CancellationToken>());
        await _unitOfWork.Received(1)
            .SaveChangesAsync(Arg.Any<CancellationToken>());
    }

    [Test]
    public async Task Handle_WithNonExistentUser_ShouldReturnFailure()
    {
        // Arrange
        var command = new UpdateUserProfileCommand("user-999", "Name", "email@example.com");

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
    public async Task Handle_WithEmailTakenByAnotherUser_ShouldReturnFailure()
    {
        // Arrange
        var userId = "user-123";
        var userId2 = "user-456";
        var user = new User(userId, "johndoe", "john@example.com", "hash", "John", new List<string> { "Viewer" });
        var otherUser = new User(userId2, "janedoe", "jane@example.com", "hash", "Jane", new List<string> { "Viewer" });
        var command = new UpdateUserProfileCommand(userId, "John", "jane@example.com");

        _userRepository.GetByIdAsync(userId, Arg.Any<CancellationToken>())
            .Returns(user);
        _userRepository.GetByEmailAsync("jane@example.com", Arg.Any<CancellationToken>())
            .Returns(otherUser); // Email belongs to another user

        // Act
        var result = await _handler.Handle(command, CancellationToken.None);

        // Assert
        result.IsFailure.Should().BeTrue();
        result.Error.Should().Be("Email is already in use");

        await _userRepository.DidNotReceive()
            .UpdateAsync(Arg.Any<User>(), Arg.Any<CancellationToken>());
    }

    [Test]
    public async Task Handle_WithSameEmail_ShouldUpdateSuccessfully()
    {
        // Arrange
        var userId = "user-123";
        var user = new User(userId, "johndoe", "john@example.com", "hash", "Old Name", new List<string> { "Viewer" });
        var command = new UpdateUserProfileCommand(userId, "New Name", "john@example.com"); // Same email

        _userRepository.GetByIdAsync(userId, Arg.Any<CancellationToken>())
            .Returns(user);
        _userRepository.GetByEmailAsync("john@example.com", Arg.Any<CancellationToken>())
            .Returns(user); // Email belongs to the same user

        // Act
        var result = await _handler.Handle(command, CancellationToken.None);

        // Assert
        result.IsSuccess.Should().BeTrue();
        user.Name.Should().Be("New Name");

        await _userRepository.Received(1)
            .UpdateAsync(user, Arg.Any<CancellationToken>());
    }
}
