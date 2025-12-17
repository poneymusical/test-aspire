using System.ComponentModel.DataAnnotations;

namespace TestAspire.Shared.Validation;

[AttributeUsage(AttributeTargets.Property | AttributeTargets.Parameter)]
public class NotEmptyAttribute : ValidationAttribute
{
    protected override ValidationResult? IsValid(object? value, ValidationContext validationContext)
    {
        if (value is Guid guid && guid != Guid.Empty)
            return ValidationResult.Success;

        var memberName = validationContext.MemberName ?? "Field";
        return new ValidationResult(ErrorMessage ?? $"The field {memberName} cannot be equal to Guid.Empty");
    }
}