using System.ComponentModel.DataAnnotations;

namespace TestAspire.Api.Domain;

public class Department
{
    public Guid Id { get; private set; } = Guid.NewGuid();

    [MaxLength(255)]
    public string Name
    {
        get;
        set
        {
            if (string.IsNullOrWhiteSpace(value))
                throw new ArgumentException("Name cannot be empty", nameof(value));
            field = value;
        }
    }

    public Department(string name)
    {
        Name = name;
    }

    public override bool Equals(object? obj) => obj is Department department && Id == department.Id;

    public override int GetHashCode() => Id.GetHashCode();

    public static bool operator ==(Department? left, Department? right) => left?.Equals(right) ?? right is null;

    public static bool operator !=(Department? left, Department? right) => !(left == right);
}