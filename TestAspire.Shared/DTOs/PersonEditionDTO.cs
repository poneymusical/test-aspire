using System.ComponentModel.DataAnnotations;
using TestAspire.Shared.Validation;

namespace TestAspire.Shared.DTOs;

public record PersonEditionDTO
{
    public Guid? Id { get; init; }
    
    [Required] 
    [MaxLength(255)] 
    public string Firstname { get; set; } = null!;

    [Required] 
    [MaxLength(255)] 
    public string Lastname { get; set; } = null!;
    
    [Required]
    [PastDate(AllowToday = true)]
    public DateOnly BirthDate { get; set; }
}