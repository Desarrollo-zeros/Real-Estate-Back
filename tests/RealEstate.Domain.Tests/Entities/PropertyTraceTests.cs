using FluentAssertions;
using NUnit.Framework;
using RealEstate.Domain.Entities;

namespace RealEstate.Domain.Tests.Entities;

[TestFixture]
public class PropertyTraceTests
{
    [Test]
    public void Constructor_WithValidData_ShouldCreatePropertyTrace()
    {
        // Arrange
        var dateSale = new DateTime(2024, 1, 15);
        var name = "Sale to John Doe";
        var value = 250000m;
        var tax = 5000m;
        var id = Guid.NewGuid().ToString();
        var propertyId = Guid.NewGuid().ToString();

        // Act
        var trace = new PropertyTrace(id, propertyId, dateSale, name, value, tax);

        // Assert
        trace.Should().NotBeNull();
        trace.DateSale.Should().Be(dateSale);
        trace.Name.Should().Be(name);
        trace.Value.Should().Be(value);
        trace.Tax.Should().Be(tax);
        trace.Id.Should().NotBeNullOrEmpty();
    }

    [Test]
    public void Constructor_WithNullName_ShouldThrowArgumentNullException()
    {
        var id = Guid.NewGuid().ToString();
        var propertyId = Guid.NewGuid().ToString();
        // Act
        Action act = () => new PropertyTrace(id, propertyId, DateTime.Now, null!, 100000m, 2000m);

        // Assert
        act.Should().Throw<ArgumentNullException>()
            .WithParameterName("name");
    }

    [Test]
    public void Constructor_WithNegativeValue_ShouldThrowArgumentException()
    {
        var id = Guid.NewGuid().ToString();
        var propertyId = Guid.NewGuid().ToString();
        // Act
        Action act = () => new PropertyTrace(id, propertyId, DateTime.Now, "Sale", -100m, 2000m);

        // Assert
        act.Should().Throw<ArgumentException>()
            .WithMessage("*Value cannot be negative*");
    }

    [Test]
    public void Constructor_WithNegativeTax_ShouldThrowArgumentException()
    {
        var id = Guid.NewGuid().ToString();
        var propertyId = Guid.NewGuid().ToString();
        // Act
        Action act = () => new PropertyTrace(id, propertyId, DateTime.Now, "Sale", 100000m, -500m);

        // Assert
        act.Should().Throw<ArgumentException>()
            .WithMessage("*Tax cannot be negative*");
    }

    [Test]
    public void UpdateDetails_WithValidData_ShouldUpdatePropertyTrace()
    {
        var id = Guid.NewGuid().ToString();
        var propertyId = Guid.NewGuid().ToString();
        // Arrange
        var trace = new PropertyTrace(id, propertyId,  new DateTime(2024, 1, 15), "Original Sale", 200000m, 4000m);
        var newDate = new DateTime(2024, 6, 20);
        var newName = "Updated Sale";
        var newValue = 300000m;
        var newTax = 6000m;

        // Act
        trace.UpdateDetails(newDate, newName, newValue, newTax);

        // Assert
        trace.DateSale.Should().Be(newDate);
        trace.Name.Should().Be(newName);
        trace.Value.Should().Be(newValue);
        trace.Id.Should().Be(id);

        trace.Tax.Should().Be(newTax);
    }

    [Test]
    public void UpdateDetails_WithNullName_ShouldThrowArgumentNullException()
    {
        var id = Guid.NewGuid().ToString();
        var propertyId = Guid.NewGuid().ToString();
        // Arrange
        var trace = new PropertyTrace(id, propertyId, DateTime.Now, "Original", 100000m, 2000m);

        // Act
        Action act = () => trace.UpdateDetails(DateTime.Now, null!, 150000m, 3000m);

        // Assert
        act.Should().Throw<ArgumentNullException>();
    }

    [Test]
    public void UpdateDetails_WithNegativeValue_ShouldThrowArgumentException()
    {
        var id = Guid.NewGuid().ToString();
        var propertyId = Guid.NewGuid().ToString();
        // Arrange
        var trace = new PropertyTrace(id, propertyId, DateTime.Now, "Original", 100000m, 2000m);

        // Act
        Action act = () => trace.UpdateDetails(DateTime.Now, "Updated", -50000m, 3000m);

        // Assert
        act.Should().Throw<ArgumentException>()
            .WithMessage("*Value cannot be negative*");
    }

    [Test]
    public void Constructor_WithZeroValues_ShouldBeAllowed()
    {
        var id = Guid.NewGuid().ToString();
        var propertyId = Guid.NewGuid().ToString();
        // Act
        var trace = new PropertyTrace(id, propertyId, DateTime.Now, "Free Transfer", 0m, 0m);

        // Assert
        trace.Value.Should().Be(0m);
        trace.Tax.Should().Be(0m);
    }
}
