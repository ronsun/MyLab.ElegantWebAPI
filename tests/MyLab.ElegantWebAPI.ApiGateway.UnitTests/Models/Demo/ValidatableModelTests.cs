using System.ComponentModel.DataAnnotations;
using MyLab.ElegantWebAPI.ApiGateway.Models.Demo;

namespace MyLab.ElegantWebAPI.ApiGateway.UnitTests.Models.Demo;

public sealed class ValidatableModelTests
{
    [Test]
    public void Validate_ValidModel_HasNoErrors()
    {
        // Arrange
        var model = CreateValidModel();

        // Act
        var results = Validate(model);

        // Assert
        results.Should().BeEmpty();
    }

    [Test]
    public void Validate_OptionalFieldsMissing_HasNoErrors()
    {
        // Arrange
        var model = CreateValidModel();
        model.DiscountPercent = null;

        // Act
        var results = Validate(model);

        // Assert
        results.Should().BeEmpty();
    }

    [Test]
    public void Validate_RequiredFieldMissing_ReturnsRequiredError()
    {
        // Arrange
        var model = CreateValidModel();
        model.Quantity = null;

        // Act
        var results = Validate(model);

        // Assert
        results.SelectMany(result => result.MemberNames).Should().BeEquivalentTo(nameof(ValidatableModel.Quantity));
    }

    [Test]
    public void Validate_InvalidAttributes_ReturnsFieldErrors()
    {
        // Arrange
        var model = CreateValidModel();
        model.Quantity = 101;
        model.DiscountPercent = 101;
        model.PriceAdjustment = 1.234m;

        // Act
        var results = Validate(model);

        // Assert
        results.SelectMany(result => result.MemberNames).Should().BeEquivalentTo(
            nameof(ValidatableModel.Quantity),
            nameof(ValidatableModel.DiscountPercent),
            nameof(ValidatableModel.PriceAdjustment));
    }

    [Test]
    public void Validate_EndDateNotAfterStartDate_ReturnsCrossFieldError()
    {
        // Arrange
        var model = CreateValidModel();
        model.EndDate = model.StartDate;

        // Act
        var results = Validate(model);

        // Assert
        results.SelectMany(result => result.MemberNames).Should().BeEquivalentTo(nameof(ValidatableModel.EndDate));
    }

    [Test]
    public void Validate_InvalidAttributesAndDates_SkipsCrossFieldRule()
    {
        // Arrange
        var model = CreateValidModel();
        model.Quantity = 0;
        model.EndDate = model.StartDate;

        // Act
        var results = Validate(model);

        // Assert
        results.SelectMany(result => result.MemberNames).Should().BeEquivalentTo(nameof(ValidatableModel.Quantity));
    }

    private static ValidatableModel CreateValidModel()
    {
        return new ValidatableModel
        {
            Quantity = 1,
            DiscountPercent = 100,
            PriceAdjustment = -12345.67m,
            StartDate = new DateOnly(2026, 1, 1),
            EndDate = new DateOnly(2026, 1, 31),
        };
    }

    private static List<ValidationResult> Validate(ValidatableModel model)
    {
        var results = new List<ValidationResult>();
        Validator.TryValidateObject(model, new ValidationContext(model), results, validateAllProperties: true);
        return results;
    }
}
