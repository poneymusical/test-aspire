using System.Collections.ObjectModel;
using System.ComponentModel.DataAnnotations;

namespace TestAspire.Api.Domain;

public class Person
{
    public Guid Id { get; private set; } = Guid.NewGuid();
    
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
    
    public DateOnly BirthDate { 
        get;
        set
        {
            if (value >= DateOnly.FromDateTime(DateTime.Today))
                throw new ArgumentException("Birthdate cannot be in the future", nameof(value));
            field = value;
        } 
    }

    private Collection<Membership> _memberships = [];
    public IReadOnlyCollection<Membership> Memberships => _memberships.AsReadOnly();
    
    public Person(string firstname, string lastname, DateOnly birthDate)
    {
        Firstname = firstname;
        Lastname = lastname;
        BirthDate = birthDate;
    }
    
    public int ComputeAge()
    {
        var today = DateOnly.FromDateTime(DateTime.Today);
        var age = today.Year - BirthDate.Year;
        if (BirthDate.AddYears(age) > today)
            age--;
        return age;
    }

    public void JoinDepartment(Department department)
    {
        if (_memberships.Any(m => m.Department == department && m.IsActive))
            throw new InvalidOperationException("Person is already member of this department");

        var newMembership = new Membership(this, department);
        _memberships.Add(newMembership);
    }
    
    public void LeaveDepartment(Department department)
    {
        var membership = _memberships.SingleOrDefault(m => m.Department == department && m.IsActive);
        if (membership is null)
            throw new InvalidOperationException("Person is not member of this department");
        membership.Leave();
    }

    public override bool Equals(object? obj) => obj is Person person && Id == person.Id;

    public override int GetHashCode() => Id.GetHashCode();

    public static bool operator ==(Person? left, Person? right) => left?.Equals(right) ?? right is null;

    public static bool operator !=(Person? left, Person? right) => !(left == right);
}