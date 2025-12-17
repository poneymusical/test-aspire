namespace TestAspire.Shared.DTOs;

public record PersonListItemDTO
{
    public required Guid Id { get; init; }
    public required string Firstname { get; init; }
    public required string Lastname { get; init; }
    public required DateOnly BirthDate { get; init; }
    public required int Age { get; init; }
    public required List<DepartmentDTO> ActiveMemberships { get; init; } = [];
}