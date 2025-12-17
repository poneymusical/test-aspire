namespace TestAspire.Shared.DTOs;

public record DepartmentDTO
{
    public required Guid Id { get; init; }
    public required string Name { get; init; }
}