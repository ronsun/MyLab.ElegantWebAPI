using MoreNet.Foundation.DataAnnotations;
using System.ComponentModel.DataAnnotations;

namespace MyLab.ElegantWebAPI.ApiGateway.Models.Demo;

/// <summary>
/// Demo request validated by attributes for single fields and by <see cref="IValidatableObject"/> for cross-field rules.
/// </summary>
public sealed class ValidatableModel : IValidatableObject
{
    /// <summary>
    /// Required number of items, 1 to 100.
    /// Nullable so that an omitted value fails <see cref="RequiredAttribute"/>.
    /// </summary>
    [Required]
    [Range(1, 100)]
    public int? Quantity { get; set; }

    /// <summary>
    /// Optional discount percentage, 0 to 100.
    /// Without <see cref="RequiredAttribute"/>, an omitted value is null and <see cref="RangeAttribute"/> is skipped.
    /// </summary>
    [Range(0, 100)]
    public int? DiscountPercent { get; set; }

    /// <summary>
    /// Price adjustment with at most 5 integer digits and 2 decimal places, such as -12345.67.
    /// Positive, negative and zero are all valid, so only the digits are limited; an omitted value binds as 0.
    /// </summary>
    [Digits(5, 2)]
    public decimal PriceAdjustment { get; set; }

    /// <summary>
    /// First day of the period.
    /// </summary>
    public DateOnly StartDate { get; set; }

    /// <summary>
    /// Last day of the period; must be after <see cref="StartDate"/>.
    /// </summary>
    public DateOnly EndDate { get; set; }

    /// <summary>
    /// Validates rules that involve more than one property.
    /// </summary>
    public IEnumerable<ValidationResult> Validate(ValidationContext validationContext)
    {
        if (EndDate <= StartDate)
        {
            yield return new ValidationResult($"{nameof(EndDate)} must be after {nameof(StartDate)}.", [nameof(EndDate)]);
        }
    }
}
