namespace TestAspire.DTOs;

public record PersonListItemDTO(Guid Id, string Firstname, string Lastname, DateOnly BirthDate)
{
    public Guid Id { get; init; } = Id;
    public string Firstname { get; init; } = Firstname;
    public string Lastname { get; init; } = Lastname;
    public DateOnly BirthDate { get; init; } = BirthDate;
    public int Age { get; } = ComputeAge(BirthDate);

    private static int ComputeAge(DateOnly birthDate)
    {
        var today = DateOnly.FromDateTime(DateTime.Today);
        var age = today.Year - birthDate.Year;
        if (birthDate.AddYears(age) > today)
            age--;
        return age;
    }
}