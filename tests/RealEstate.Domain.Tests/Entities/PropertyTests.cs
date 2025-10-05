using FluentAssertions;
using NUnit.Framework;
using RealEstate.Domain.Entities;

namespace RealEstate.Domain.Tests.Entities;

[TestFixture]
public class PropertyTests
{
    [Test]
    public void Constructor_WithValidData_ShouldCreateProperty()
    {
        // Arrange
        var id = "prop-1";
        var name = "Luxury Villa";
        var address = "123 Main St";
        var price = 500000m;
        var codeInternal = "LUX-001";
        var year = 2023;
        var Id = "owner-1";

        // Act
        var property = new Property(id, name, address, price, codeInternal, year, Id);

        // Assert
        property.Id.Should().Be(id);
        property.Name.Should().Be(name);
        property.Address.Should().Be(address);
        property.Price.Should().Be(price);
        property.CodeInternal.Should().Be(codeInternal);
        property.Year.Should().Be(year);
        property.IdOwner.Should().Be(Id);
    }

    [Test]
    public void Constructor_WithNegativePrice_ShouldThrowArgumentException()
    {
        // Arrange
        var price = -100m;

        // Act
        Action act = () => new Property("1", "Name", "Address", price, "CODE", 2023, "owner-1");

        // Assert
        act.Should().Throw<ArgumentException>()
            .WithMessage("*Price cannot be negative*");
    }

    [Test]
    public void Constructor_WithInvalidYear_ShouldThrowArgumentException()
    {
        // Arrange
        var year = 1700;

        // Act
        Action act = () => new Property("1", "Name", "Address", 100000m, "CODE", year, "owner-1");

        // Assert
        act.Should().Throw<ArgumentException>()
            .WithMessage("*Invalid year*");
    }

    [Test]
    public void AddImage_WithEnabledTrue_ShouldDisableOtherImages()
    {
        // Arrange
        var property = new Property("1", "Name", "Address", 100000m, "CODE", 2023, "owner-1");
        property.AddImage("img-1", "image1.jpg", true);

        // Act
        property.AddImage("img-2", "image2.jpg", true);

        // Assert
        property.Images.Should().HaveCount(2);
        property.Images.Count(i => i.Enabled).Should().Be(1);
        property.Images.First(i => i.Id == "img-2").Enabled.Should().BeTrue();
        property.Images.First(i => i.Id == "img-1").Enabled.Should().BeFalse();
    }

    [Test]
    public void UpdatePrice_WithValidPrice_ShouldUpdatePrice()
    {
        // Arrange
        var property = new Property("1", "Name", "Address", 100000m, "CODE", 2023, "owner-1");
        var newPrice = 150000m;

        // Act
        property.UpdatePrice(newPrice);

        // Assert
        property.Price.Should().Be(newPrice);
        property.UpdatedAt.Should().NotBeNull();
    }

    [Test]
    public void UpdatePrice_WithNegativePrice_ShouldThrowArgumentException()
    {
        // Arrange
        var property = new Property("1", "Name", "Address", 100000m, "CODE", 2023, "owner-1");

        // Act
        Action act = () => property.UpdatePrice(-1000m);

        // Assert
        act.Should().Throw<ArgumentException>()
            .WithMessage("*Price cannot be negative*");
    }

    [Test]
    public void RemoveImage_WithExistingImage_ShouldRemoveImage()
    {
        // Arrange
        var property = new Property("1", "Name", "Address", 100000m, "CODE", 2023, "owner-1");
        property.AddImage("img-1", "image1.jpg", false);

        // Act
        property.RemoveImage("img-1");

        // Assert
        property.Images.Should().BeEmpty();
    }

    [Test]
    public void GetEnabledImage_WithEnabledImage_ShouldReturnImage()
    {
        // Arrange
        var property = new Property("1", "Name", "Address", 100000m, "CODE", 2023, "owner-1");
        property.AddImage("img-1", "image1.jpg", true);
        property.AddImage("img-2", "image2.jpg", false);

        // Act
        var enabledImage = property.GetEnabledImage();

        // Assert
        enabledImage.Should().NotBeNull();
        enabledImage!.Id.Should().Be("img-1");
    }
}
