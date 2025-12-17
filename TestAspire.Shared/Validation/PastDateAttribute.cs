using System.ComponentModel.DataAnnotations;

namespace TestAspire.Shared.Validation;

public class PastDateAttribute : ValidationAttribute
{
    public bool AllowToday { get; init; } = false;
    
    protected override ValidationResult? IsValid(object? value, ValidationContext validationContext)
    {
        var today = DateOnly.FromDateTime(DateTime.Today);
        if (value is DateOnly date 
            && ((AllowToday && date <= today) || (!AllowToday && date < today)))
            return ValidationResult.Success;
            
        var memberName = validationContext.MemberName ?? "Field";
        return new ValidationResult(ErrorMessage 
                                    ?? $"The field {memberName} must less than {(AllowToday? " or equal to " : "")}today");
    }
}