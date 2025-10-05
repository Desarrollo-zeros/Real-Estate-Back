using FluentAssertions;
using NUnit.Framework;
using RealEstate.Domain.Entities;

namespace RealEstate.Domain.Tests.Entities;

[TestFixture]
public class OwnerTests
{
    [Test]
    public void Constructor_WithValidData_ShouldCreateOwner()
    {
        // Arrange
        var id = Guid.NewGuid().ToString();
        var name = "John Doe";
        var address = "123 Main St";
        var birthday = new DateTime(1990, 1, 1);
        var photo = "photo.jpg";

        // Act
        var owner = new Owner(id, name, address, birthday, photo);

        // Assert
        owner.Should().NotBeNull();
        owner.Id.Should().Be(id);
        owner.Name.Should().Be(name);
        owner.Address.Should().Be(address);
        owner.Photo.Should().Be(photo);
        owner.Birthday.Should().Be(birthday);
    }

    [Test]
    public void Constructor_WithNullName_ShouldThrowArgumentNullException()
    {
        // Arrange
        var id = Guid.NewGuid().ToString();
        string name = null!;
        var address = "123 Main St";
        var birthday = new DateTime(1990, 1, 1);
        var photo = "photo.jpg";

        // Act
        Action act = () => new Owner(id, name, address, birthday, photo);

        // Assert
        act.Should().Throw<ArgumentNullException>()
            .WithParameterName("name");
    }

    [Test]
    public void Constructor_WithNullAddress_ShouldThrowArgumentNullException()
    {
        // Arrange
        var id = Guid.NewGuid().ToString();
        var name = "John Doe";
        string address = null!;
        var birthday = new DateTime(1990, 1, 1);
        var photo = "photo.jpg";

        // Act
        Action act = () => new Owner(id, name, address, birthday, photo);

        // Assert
        act.Should().Throw<ArgumentNullException>()
            .WithParameterName("address");
    }

    [Test]
    public void UpdateDetails_WithValidData_ShouldUpdateOwner()
    {
        // Arrange
        var id = Guid.NewGuid().ToString();
        var owner = new Owner(id, "John Doe", "123 Main St", new DateTime(1990, 1, 1), "photo.jpg");
        var newName = "Jane Doe";
        var newAddress = "456 Oak Ave";
        var newPhoto = "new-photo.jpg";
        var newBirthday = new DateTime(1992, 5, 15);

        // Act
        owner.UpdateDetails(newName, newAddress, newBirthday, newPhoto);

        // Assert
        owner.Name.Should().Be(newName);
        owner.Address.Should().Be(newAddress);
        owner.Photo.Should().Be(newPhoto);
        owner.Birthday.Should().Be(newBirthday);
    }

    [Test]
    public void UpdateDetails_WithNullName_ShouldThrowArgumentNullException()
    {
        // Arrange
        var id = Guid.NewGuid().ToString();
        var owner = new Owner(id, "John Doe", "123 Main St", new DateTime(1990, 1, 1), "photo.jpg");

        // Act
        Action act = () => owner.UpdateDetails(null!, "456 Oak Ave", new DateTime(1992, 5, 15), "new-photo.jpg");

        // Assert
        act.Should().Throw<ArgumentNullException>()
            .WithParameterName("name");
    }

    [Test]
    public void UpdateDetails_WithNullAddress_ShouldThrowArgumentNullException()
    {
        // Arrange
        var id = Guid.NewGuid().ToString();
        var owner = new Owner(id, "John Doe", "123 Main St", new DateTime(1990, 1, 1), "photo.jpg");

        // Act
        Action act = () => owner.UpdateDetails("Jane Doe", null!, new DateTime(1992, 5, 15), "new-photo.jpg");

        // Assert
        act.Should().Throw<ArgumentNullException>()
            .WithParameterName("address");
    }

    [Test]
    public void Birthday_WithFutureDate_ShouldBeAllowed()
    {
        // Arrange & Act
        var id = Guid.NewGuid().ToString();
        var futureDate = DateTime.Now.AddYears(1);
        var owner = new Owner(id, "John Doe", "123 Main St", futureDate, "photo.jpg");

        // Assert
        owner.Birthday.Should().Be(futureDate);
    }
}
