using TestAspire.Shared.Validation;

namespace TestAspire.Shared.DTOs;

public record EditPersonDTO : AddPersonDTO
{
    [NotEmpty]
    public Guid Id { get; set; }
}