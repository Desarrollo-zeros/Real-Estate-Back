using FluentAssertions;
using FluentValidation.TestHelper;
using NUnit.Framework;
using RealEstate.Application.Properties.Commands.CreateProperty;

namespace RealEstate.Application.Tests.Properties.Commands;

[TestFixture]
public class CreatePropertyCommandValidatorTests
{
    private CreatePropertyCommandValidator _validator = null!;

    [SetUp]
    public void SetUp()
    {
        _validator = new CreatePropertyCommandValidator();
    }

    [Test]
    public void Validate_WithValidCommand_ShouldNotHaveErrors()
    {
        // Arrange
        var command = new CreatePropertyCommand(
            "Luxury Villa",
            "123 Main St",
            500000m,
            "LUX-001",
            2023,
            "owner-1");

        // Act
        var result = _validator.TestValidate(command);

        // Assert
        result.ShouldNotHaveAnyValidationErrors();
    }

    [Test]
    public void Validate_WithEmptyName_ShouldHaveError()
    {
        // Arrange
        var command = new CreatePropertyCommand(
            "",
            "123 Main St",
            500000m,
            "LUX-001",
            2023,
            "owner-1");

        // Act
        var result = _validator.TestValidate(command);

        // Assert
        result.ShouldHaveValidationErrorFor(x => x.Name);
    }

    [Test]
    public void Validate_WithNegativePrice_ShouldHaveError()
    {
        // Arrange
        var command = new CreatePropertyCommand(
            "Luxury Villa",
            "123 Main St",
            -100m,
            "LUX-001",
            2023,
            "owner-1");

        // Act
        var result = _validator.TestValidate(command);

        // Assert
        result.ShouldHaveValidationErrorFor(x => x.Price);
    }

    [Test]
    public void Validate_WithInvalidYear_ShouldHaveError()
    {
        // Arrange
        var command = new CreatePropertyCommand(
            "Luxury Villa",
            "123 Main St",
            500000m,
            "LUX-001",
            1700,
            "owner-1");

        // Act
        var result = _validator.TestValidate(command);

        // Assert
        result.ShouldHaveValidationErrorFor(x => x.Year);
    }
}
