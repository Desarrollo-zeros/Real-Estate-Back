using FluentAssertions;
using NUnit.Framework;
using RealEstate.Domain.Entities;

namespace RealEstate.Domain.Tests.Entities;

[TestFixture]
public class UserTests
{
    [Test]
    public void Constructor_WithValidData_ShouldCreateUser()
    {
        // Arrange
        var username = "johndoe";
        var email = "john@example.com";
        var passwordHash = "hashedpassword123";
        var name = "John Doe";
        var roles = new List<string> { "Viewer", "Editor" };
        var id = Guid.NewGuid().ToString();

        // Act
        var user = new User(id, username, email, passwordHash, name, roles);

        // Assert
        user.Should().NotBeNull();
        user.Username.Should().Be(username);
        user.Email.Should().Be(email);
        user.PasswordHash.Should().Be(passwordHash);
        user.Name.Should().Be(name);
        user.Roles.Should().BeEquivalentTo(roles);
        user.Id.Should().NotBeNullOrEmpty();
        user.IsActive.Should().BeTrue();
    }

    [Test]
    public void Constructor_WithNullUsername_ShouldThrowArgumentNullException()
    {
        var id = Guid.NewGuid().ToString();
        // Act
        Action act = () => new User(id, null!, "email@test.com", "hash", "Name", new List<string> { "Viewer" });

        // Assert
        act.Should().Throw<ArgumentNullException>()
            .WithParameterName("username");
    }

    [Test]
    public void Constructor_WithNullEmail_ShouldThrowArgumentNullException()
    {
        var id = Guid.NewGuid().ToString();
        // Act
        Action act = () => new User(id, "username", null!, "hash", "Name", new List<string> { "Viewer" });

        // Assert
        act.Should().Throw<ArgumentNullException>()
            .WithParameterName("email");
    }

    [Test]
    public void Constructor_WithNullPasswordHash_ShouldThrowArgumentNullException()
    {
        var id = Guid.NewGuid().ToString();
        // Act
        Action act = () => new User(id, "username", "email@test.com", null!, "Name", new List<string> { "Viewer" });

        // Assert
        act.Should().Throw<ArgumentNullException>()
            .WithParameterName("passwordHash");
    }

    [Test]
    public void UpdateProfile_WithValidData_ShouldUpdateUserProfile()
    {
        // Arrange
        var id = Guid.NewGuid().ToString();
        var user = new User(id, "johndoe", "john@example.com", "hash", "John Doe", new List<string> { "Viewer" });
        var newName = "John Smith";
        var newEmail = "john.smith@example.com";

        // Act
        user.UpdateProfile(newName, newEmail);

        // Assert
        user.Name.Should().Be(newName);
        user.Email.Should().Be(newEmail);
    }

    [Test]
    public void UpdateProfile_WithNullName_ShouldThrowArgumentNullException()
    {
        var id = Guid.NewGuid().ToString();
        // Arrange
        var user = new User(id, "johndoe", "john@example.com", "hash", "John Doe", new List<string> { "Viewer" });

        // Act
        Action act = () => user.UpdateProfile(null!, "new@email.com");

        // Assert
        act.Should().Throw<ArgumentNullException>();
    }

    [Test]
    public void UpdatePassword_WithValidPasswordHash_ShouldUpdatePassword()
    {
        var id = Guid.NewGuid().ToString();
        // Arrange
        var user = new User(id, "johndoe", "john@example.com", "oldhash", "John Doe", new List<string> { "Viewer" });
        var newPasswordHash = "newhash123";

        // Act
        user.UpdatePassword(newPasswordHash);

        // Assert
        user.PasswordHash.Should().Be(newPasswordHash);
    }

    [Test]
    public void UpdatePassword_WithNullPasswordHash_ShouldThrowArgumentNullException()
    {
        var id = Guid.NewGuid().ToString();
        // Arrange
        var user = new User(id, "johndoe", "john@example.com", "hash", "John Doe", new List<string> { "Viewer" });

        // Act
        Action act = () => user.UpdatePassword(null!);

        // Assert
        act.Should().Throw<ArgumentNullException>();
    }

    [Test]
    public void Deactivate_ShouldSetIsActiveToFalse()
    {
        var id = Guid.NewGuid().ToString();
        // Arrange
        var user = new User(id, "johndoe", "john@example.com", "hash", "John Doe", new List<string> { "Viewer" });

        // Act
        user.Deactivate();

        // Assert
        user.IsActive.Should().BeFalse();
    }

    [Test]
    public void Activate_ShouldSetIsActiveToTrue()
    {
        var id = Guid.NewGuid().ToString();
        // Arrange
        var user = new User(id, "johndoe", "john@example.com", "hash", "John Doe", new List<string> { "Viewer" });
        user.Deactivate();

        // Act
        user.Activate();

        // Assert
        user.IsActive.Should().BeTrue();
    }

    
   
}
