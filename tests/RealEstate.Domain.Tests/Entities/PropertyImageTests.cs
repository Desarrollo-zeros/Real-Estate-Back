using FluentAssertions;
using NUnit.Framework;
using RealEstate.Domain.Entities;

namespace RealEstate.Domain.Tests.Entities;

[TestFixture]
public class PropertyImageTests
{
    [Test]
    public void Constructor_WithValidData_ShouldCreatePropertyImage()
    {
        // Arrange
        var id = "img-1";
        var file = "image.jpg";
        var propertyId = Guid.NewGuid().ToString();
        var enabled = true;

        // Act
        var image = new PropertyImage(id, propertyId, file, enabled);

        // Assert
        image.Should().NotBeNull();
        image.Id.Should().Be(id);
        image.File.Should().Be(file);
        image.IdProperty.Should().Be(propertyId);
        image.Enabled.Should().BeTrue();
    }

    [Test]
    public void Constructor_WithNullId_ShouldThrowArgumentNullException()
    {
        // Act
        Action act = () => new PropertyImage(null!, null, "image.jpg", true);

        // Assert
        act.Should().Throw<ArgumentNullException>()
            .WithParameterName("idProperty");
    }

    [Test]
    public void Constructor_WithEmptyFile_ShouldThrowArgumentException()
    {
        // Act
        Action act = () => new PropertyImage(null, null, null, true);

        // Assert
        act.Should().Throw<ArgumentNullException>();
    }

    [Test]
    public void Enable_ShouldSetEnabledToTrue()
    {
        // Arrange
        var image = new PropertyImage("img-1", Guid.NewGuid().ToString(),"image.jpg", false);

        // Act
        image.Enable();

        // Assert
        image.Enabled.Should().BeTrue();
    }

    [Test]
    public void Disable_ShouldSetEnabledToFalse()
    {
        // Arrange
        var image = new PropertyImage("img-1", Guid.NewGuid().ToString(), "image.jpg", true);

        // Act
        image.Disable();

        // Assert
        image.Enabled.Should().BeFalse();
    }

    [Test]
    public void UpdateFile_WithValidFile_ShouldUpdateFile()
    {
        // Arrange
        var image = new PropertyImage("img-1", Guid.NewGuid().ToString(), "image.jpg", true);
        var newFile = "new-image.png";

        // Act
        image.UpdateFile(newFile);

        // Assert
        image.File.Should().Be(newFile);
    }

    [Test]
    public void UpdateFile_WithNullFile_ShouldThrowArgumentNullException()
    {
        // Arrange
        var image = new PropertyImage("img-1", Guid.NewGuid().ToString(), "image.jpg", true);

        // Act
        Action act = () => image.UpdateFile(null!);

        // Assert
        act.Should().Throw<ArgumentNullException>();
    }
}
