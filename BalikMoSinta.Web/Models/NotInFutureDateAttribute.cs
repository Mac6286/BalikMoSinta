using System.ComponentModel.DataAnnotations;

namespace BalikMoSinta.Web.Models;

/// <summary>
/// Validates that a date value is not in the future.
/// </summary>
public class NotInFutureDateAttribute : ValidationAttribute
{
    protected override ValidationResult? IsValid(object? value, ValidationContext validationContext)
    {
        if (value is DateTime date && date.Date > DateTime.Today)
        {
            return new ValidationResult(ErrorMessage ?? "Date cannot be in the future.");
        }

        return ValidationResult.Success;
    }
}
