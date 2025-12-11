using System.ComponentModel.DataAnnotations;

namespace TestAspire.Api.Domain;

public class Person
{
    public Guid Id { get; private set; } = Guid.NewGuid();

    [Required]
    [MaxLength(255)]
    public string Lastname
    {
        get;
        set
        {
            if (string.IsNullOrWhiteSpace(value))
                throw new ArgumentException("Lastname cannot be empty", nameof(value));
            field = value;
        }
    }

    [Required]
    [MaxLength(255)]
    public string Firstname
    {
        get;
        set
        {
            if (string.IsNullOrWhiteSpace(value))
                throw new ArgumentException("Firstname cannot be empty", nameof(value));
            field = value;
        }
    }

    public Person(string firstname, string lastname)
    {
        Firstname = firstname;
        Lastname = lastname;
    }
}